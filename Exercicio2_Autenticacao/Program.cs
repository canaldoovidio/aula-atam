/*
 * =============================================================================
 * EXERCÍCIO 2: TRADE-OFF SEGURANÇA vs DESEMPENHO
 * =============================================================================
 * 
 * CENÁRIO: API de um banco digital que processa transações.
 * 
 * DECISÃO ARQUITETURAL: Como validar a autenticação a cada request?
 * 
 * CENÁRIO A (Validação Completa): Verifica JWT + consulta banco a cada request
 *   → Máxima segurança (token revogado = acesso negado imediatamente)
 *   → Mais lento (custo de validação a cada chamada)
 * 
 * CENÁRIO B (Cache de Sessão): Valida JWT completo 1x, depois usa cache
 *   → Muito mais rápido
 *   → Janela de vulnerabilidade (token revogado ainda funciona até expirar cache)
 * 
 * CENÁRIO C (Apenas JWT local): Valida apenas assinatura do JWT, sem consulta
 *   → Mais rápido ainda
 *   → Não consegue revogar tokens antes da expiração natural
 * 
 * =============================================================================
 */

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine(" EXERCÍCIO 2: AUTENTICAÇÃO - SEGURANÇA vs DESEMPENHO");
Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine();

// Infraestrutura
var tokenStore = new TokenStore();
var authServiceCompleto = new AuthServiceValidacaoCompleta(tokenStore);
var authServiceCache = new AuthServiceComCache(tokenStore, cacheTtlSeconds: 10);
var authServiceLocal = new AuthServiceApenasLocal();

// Cria um token válido para o usuário
var userId = "user-12345";
var token = tokenStore.CreateToken(userId);

Console.WriteLine($"Token criado para usuário: {userId}");
Console.WriteLine($"Token (simulado): {token[..20]}...");
Console.WriteLine();

// ============================================================================
// PARTE 1: Comparação de Desempenho
// ============================================================================
Console.WriteLine("▶ PARTE 1: COMPARAÇÃO DE DESEMPENHO");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

const int numeroRequests = 20;
Console.WriteLine($"Simulando {numeroRequests} requests autenticados...\n");

// Teste Validação Completa
var sw = Stopwatch.StartNew();
for (int i = 0; i < numeroRequests; i++)
{
    authServiceCompleto.ValidateToken(token);
}
sw.Stop();
var tempoCompleto = sw.ElapsedMilliseconds;

// Teste Com Cache
sw.Restart();
for (int i = 0; i < numeroRequests; i++)
{
    authServiceCache.ValidateToken(token);
}
sw.Stop();
var tempoCache = sw.ElapsedMilliseconds;

// Teste Apenas Local
sw.Restart();
for (int i = 0; i < numeroRequests; i++)
{
    authServiceLocal.ValidateToken(token);
}
sw.Stop();
var tempoLocal = sw.ElapsedMilliseconds;

Console.WriteLine($"{"Estratégia",-30} {"Tempo Total",-15} {"Média/request",-15}");
Console.WriteLine("-".PadRight(60, '-'));
Console.WriteLine($"{"Validação Completa (banco)",-30} {tempoCompleto + "ms",-15} {(double)tempoCompleto / numeroRequests:F1}ms");
Console.WriteLine($"{"Com Cache de Sessão",-30} {tempoCache + "ms",-15} {(double)tempoCache / numeroRequests:F1}ms");
Console.WriteLine($"{"Apenas JWT Local",-30} {tempoLocal + "ms",-15} {(double)tempoLocal / numeroRequests:F1}ms");
Console.WriteLine();

// ============================================================================
// PARTE 2: Teste de Revogação de Token
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 2: TESTE DE REVOGAÇÃO (Segurança)");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

// Limpa cache para teste limpo
authServiceCache.ClearCache();

Console.WriteLine("1. Validando token ANTES da revogação:");
Console.WriteLine();
Console.WriteLine($"   Validação Completa: {(authServiceCompleto.ValidateToken(token) ? "✓ VÁLIDO" : "✗ INVÁLIDO")}");
Console.WriteLine($"   Com Cache:          {(authServiceCache.ValidateToken(token) ? "✓ VÁLIDO" : "✗ INVÁLIDO")}");
Console.WriteLine($"   Apenas Local:       {(authServiceLocal.ValidateToken(token) ? "✓ VÁLIDO" : "✗ INVÁLIDO")}");
Console.WriteLine();

// EVENTO: Usuário reportou celular roubado - revogar token imediatamente!
Console.WriteLine("2. [ALERTA DE SEGURANÇA] Usuário reportou celular roubado!");
Console.WriteLine("   → Administrador REVOGA o token imediatamente...");
tokenStore.RevokeToken(token);
Console.WriteLine("   → Token revogado no banco de dados.");
Console.WriteLine();

Console.WriteLine("3. Atacante tenta usar o token roubado:");
Console.WriteLine();

var resultadoCompleto = authServiceCompleto.ValidateToken(token);
var resultadoCache = authServiceCache.ValidateToken(token);
var resultadoLocal = authServiceLocal.ValidateToken(token);

Console.WriteLine($"   Validação Completa: {(resultadoCompleto ? "✓ VÁLIDO ⚠️" : "✗ BLOQUEADO ✓")}");
Console.WriteLine($"   Com Cache:          {(resultadoCache ? "✓ VÁLIDO ⚠️ (cache ainda válido!)" : "✗ BLOQUEADO ✓")}");
Console.WriteLine($"   Apenas Local:       {(resultadoLocal ? "✓ VÁLIDO ⚠️ (não sabe da revogação!)" : "✗ BLOQUEADO ✓")}");
Console.WriteLine();

if (resultadoCache || resultadoLocal)
{
    Console.WriteLine("⚠️  JANELA DE VULNERABILIDADE DETECTADA!");
    Console.WriteLine("   O atacante ainda consegue acessar o sistema com o token roubado!");
}

// ============================================================================
// PARTE 3: Aguardar expiração do cache
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 3: APÓS EXPIRAÇÃO DO CACHE");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

Console.WriteLine("Aguardando expiração do cache (10 segundos)...");
for (int i = 10; i > 0; i--)
{
    Console.Write($"\r   {i} segundos restantes...  ");
    Thread.Sleep(1000);
}
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("Atacante tenta novamente após expiração do cache:");
Console.WriteLine();
Console.WriteLine($"   Validação Completa: {(authServiceCompleto.ValidateToken(token) ? "✓ VÁLIDO" : "✗ BLOQUEADO ✓")}");
Console.WriteLine($"   Com Cache:          {(authServiceCache.ValidateToken(token) ? "✓ VÁLIDO" : "✗ BLOQUEADO ✓")} (cache expirou, consultou banco)");
Console.WriteLine($"   Apenas Local:       {(authServiceLocal.ValidateToken(token) ? "✓ VÁLIDO ⚠️" : "✗ BLOQUEADO")} (nunca saberá da revogação!)");
Console.WriteLine();

// ============================================================================
// REFLEXÃO
// ============================================================================
Console.WriteLine();
Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine(" REFLEXÃO");
Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine();
Console.WriteLine(" PERGUNTAS PARA DISCUSSÃO:");
Console.WriteLine();
Console.WriteLine(" 1. Para um app bancário, qual estratégia você escolheria? Por quê?");
Console.WriteLine();
Console.WriteLine(" 2. E para um app de streaming de música (Spotify)? Precisa da mesma");
Console.WriteLine("    segurança que um banco?");
Console.WriteLine();
Console.WriteLine(" 3. Quanto tempo de 'janela de vulnerabilidade' é aceitável para cada");
Console.WriteLine("    tipo de aplicação?");
Console.WriteLine();
Console.WriteLine(" 4. Como você poderia ter o melhor dos dois mundos?");
Console.WriteLine("    (Dica: revogação seletiva, níveis de operação, etc.)");
Console.WriteLine();
Console.WriteLine("=".PadRight(70, '='));

// ============================================================================
// CLASSES DE SUPORTE
// ============================================================================

/// <summary>
/// Simula um banco de dados de tokens (como Redis ou tabela de sessões)
/// </summary>
public class TokenStore
{
    private readonly ConcurrentDictionary<string, TokenInfo> _tokens = new();

    public string CreateToken(string userId)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        _tokens[token] = new TokenInfo(userId, DateTime.Now.AddHours(1), false);
        return token;
    }

    public bool IsTokenValid(string token)
    {
        // Simula latência de consulta ao banco/Redis
        Thread.Sleep(Random.Shared.Next(30, 60));

        if (_tokens.TryGetValue(token, out var info))
        {
            return !info.IsRevoked && info.ExpiresAt > DateTime.Now;
        }
        return false;
    }

    public void RevokeToken(string token)
    {
        if (_tokens.TryGetValue(token, out var info))
        {
            _tokens[token] = info with { IsRevoked = true };
        }
    }

    private record TokenInfo(string UserId, DateTime ExpiresAt, bool IsRevoked);
}

/// <summary>
/// CENÁRIO A: Validação completa a cada request (máxima segurança)
/// </summary>
public class AuthServiceValidacaoCompleta
{
    private readonly TokenStore _tokenStore;

    public AuthServiceValidacaoCompleta(TokenStore tokenStore) => _tokenStore = tokenStore;

    public bool ValidateToken(string token)
    {
        // Sempre consulta o banco
        return _tokenStore.IsTokenValid(token);
    }
}

/// <summary>
/// CENÁRIO B: Cache de sessão validada (equilíbrio)
/// </summary>
public class AuthServiceComCache
{
    private readonly TokenStore _tokenStore;
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();
    private readonly int _cacheTtlSeconds;

    public AuthServiceComCache(TokenStore tokenStore, int cacheTtlSeconds)
    {
        _tokenStore = tokenStore;
        _cacheTtlSeconds = cacheTtlSeconds;
    }

    public bool ValidateToken(string token)
    {
        // Verifica cache primeiro
        if (_cache.TryGetValue(token, out var entry) && !entry.IsExpired)
        {
            return entry.IsValid;
        }

        // Cache miss - consulta o banco
        var isValid = _tokenStore.IsTokenValid(token);
        _cache[token] = new CacheEntry(isValid, DateTime.Now.AddSeconds(_cacheTtlSeconds));
        return isValid;
    }

    public void ClearCache() => _cache.Clear();

    private record CacheEntry(bool IsValid, DateTime ExpiresAt)
    {
        public bool IsExpired => DateTime.Now > ExpiresAt;
    }
}

/// <summary>
/// CENÁRIO C: Apenas validação local do JWT (máximo desempenho)
/// </summary>
public class AuthServiceApenasLocal
{
    public bool ValidateToken(string token)
    {
        // Simula apenas validação da assinatura (muito rápido)
        // Em produção: verificaria assinatura criptográfica e expiração do JWT
        Thread.Sleep(1); // Simula processamento mínimo

        // Não consulta banco - não sabe se foi revogado
        return !string.IsNullOrEmpty(token) && token.Length > 10;
    }
}
