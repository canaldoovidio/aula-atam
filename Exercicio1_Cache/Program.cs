/*
 * =============================================================================
 * EXERCÍCIO 1: TRADE-OFF DESEMPENHO vs CONSISTÊNCIA
 * =============================================================================
 * 
 * CENÁRIO: Sistema de catálogo de produtos de um e-commerce.
 * 
 * DECISÃO ARQUITETURAL: Usar cache para consultas de produtos?
 * 
 * CENÁRIO A (Sem Cache): Sempre consulta o "banco de dados"
 *   → Dados sempre atualizados (CONSISTÊNCIA)
 *   → Mais lento (latência do banco)
 * 
 * CENÁRIO B (Com Cache): Guarda em memória por 5 segundos
 *   → Muito mais rápido (DESEMPENHO)
 *   → Pode mostrar dados desatualizados (stale data)
 * 
 * =============================================================================
 */

using System.Collections.Concurrent;
using System.Diagnostics;

Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine(" EXERCÍCIO 1: CACHE - DESEMPENHO vs CONSISTÊNCIA");
Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine();

// Simula o "banco de dados"
var database = new SimulatedDatabase();

// Serviços com diferentes estratégias
var serviceSemCache = new ProductServiceSemCache(database);
var serviceComCache = new ProductServiceComCache(database, ttlSeconds: 5);

// ============================================================================
// PARTE 1: Comparação de Desempenho
// ============================================================================
Console.WriteLine("▶ PARTE 1: COMPARAÇÃO DE DESEMPENHO");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

const int numeroChamadas = 10;
var productId = "PROD-001";

Console.WriteLine($"Buscando produto '{productId}' {numeroChamadas} vezes...\n");

// Teste SEM cache
var sw = Stopwatch.StartNew();
for (int i = 0; i < numeroChamadas; i++)
{
    _ = serviceSemCache.GetProduct(productId);
}
sw.Stop();
var tempoSemCache = sw.ElapsedMilliseconds;

// Teste COM cache
sw.Restart();
for (int i = 0; i < numeroChamadas; i++)
{
    _ = serviceComCache.GetProduct(productId);
}
sw.Stop();
var tempoComCache = sw.ElapsedMilliseconds;

Console.WriteLine($"{"Estratégia",-25} {"Tempo Total",-15} {"Média/chamada",-15}");
Console.WriteLine("-".PadRight(55, '-'));
Console.WriteLine($"{"SEM Cache",-25} {tempoSemCache + "ms",-15} {tempoSemCache / numeroChamadas + "ms",-15}");
Console.WriteLine($"{"COM Cache",-25} {tempoComCache + "ms",-15} {tempoComCache / numeroChamadas + "ms",-15}");
Console.WriteLine();
Console.WriteLine($"⚡ Cache foi {(double)tempoSemCache / Math.Max(1, tempoComCache):F1}x mais rápido!");
Console.WriteLine();

// ============================================================================
// PARTE 2: Problema de Consistência (Stale Data)
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 2: PROBLEMA DE CONSISTÊNCIA (STALE DATA)");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

// Limpa o cache para começar do zero
serviceComCache.ClearCache();

// Busca inicial
Console.WriteLine("1. Busca inicial do produto:");
var produto = serviceComCache.GetProduct(productId);
Console.WriteLine($"   Preço atual: R$ {produto?.Price:F2}");
Console.WriteLine();

// Simula uma atualização no "banco de dados" (outro sistema atualizou)
Console.WriteLine("2. [EVENTO] Administrador alterou o preço no banco de dados...");
database.UpdatePrice(productId, 1999.99m);
var produtoNoBanco = database.GetProductDirect(productId);
Console.WriteLine($"   Preço NO BANCO: R$ {produtoNoBanco?.Price:F2}");
Console.WriteLine();

// Busca novamente - vai retornar o cache desatualizado!
Console.WriteLine("3. Cliente busca o produto novamente:");
Console.WriteLine();

Console.WriteLine("   SEM Cache (sempre atualizado):");
var produtoSemCache = serviceSemCache.GetProduct(productId);
Console.WriteLine($"   → Preço exibido: R$ {produtoSemCache?.Price:F2} ✓");
Console.WriteLine();

Console.WriteLine("   COM Cache (pode estar desatualizado):");
var produtoComCache = serviceComCache.GetProduct(productId);
Console.WriteLine($"   → Preço exibido: R$ {produtoComCache?.Price:F2} ← STALE DATA!");
Console.WriteLine();

Console.WriteLine("⚠️  O cliente vê um preço diferente do real!");
Console.WriteLine();

// Aguarda expiração do cache
Console.WriteLine("4. Aguardando expiração do cache (5 segundos)...");
for (int i = 5; i > 0; i--)
{
    Console.Write($"\r   {i} segundos restantes...  ");
    Thread.Sleep(1000);
}
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("5. Após expiração, cliente busca novamente:");
var produtoAtualizado = serviceComCache.GetProduct(productId);
Console.WriteLine($"   → Preço exibido: R$ {produtoAtualizado?.Price:F2} ✓ (cache atualizado)");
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
Console.WriteLine(" 1. Em um e-commerce, qual é o risco de mostrar preço desatualizado?");
Console.WriteLine();
Console.WriteLine(" 2. E se fosse um sistema de estoque? (mostrar 'disponível' quando esgotou)");
Console.WriteLine();
Console.WriteLine(" 3. E se fosse um portal de notícias? O stale data seria tão crítico?");
Console.WriteLine();
Console.WriteLine(" 4. Que TTL (tempo de cache) você usaria para cada cenário acima?");
Console.WriteLine();
Console.WriteLine("=".PadRight(70, '='));

// ============================================================================
// CLASSES DE SUPORTE
// ============================================================================

public record Product(string Id, string Name, decimal Price, DateTime LastUpdated);

/// <summary>
/// Simula um banco de dados com latência de rede
/// </summary>
public class SimulatedDatabase
{
    private readonly Dictionary<string, Product> _products = new()
    {
        ["PROD-001"] = new Product("PROD-001", "Notebook Gamer", 4599.99m, DateTime.Now),
        ["PROD-002"] = new Product("PROD-002", "Mouse Wireless", 159.90m, DateTime.Now),
        ["PROD-003"] = new Product("PROD-003", "Teclado Mecânico", 449.00m, DateTime.Now)
    };

    public Product? GetProduct(string id)
    {
        // Simula latência de rede/banco (50-100ms)
        Thread.Sleep(Random.Shared.Next(50, 100));
        return _products.GetValueOrDefault(id);
    }

    public Product? GetProductDirect(string id) => _products.GetValueOrDefault(id);

    public void UpdatePrice(string id, decimal newPrice)
    {
        if (_products.TryGetValue(id, out var product))
        {
            _products[id] = product with { Price = newPrice, LastUpdated = DateTime.Now };
        }
    }
}

/// <summary>
/// CENÁRIO A: Sempre consulta o banco (consistência máxima)
/// </summary>
public class ProductServiceSemCache
{
    private readonly SimulatedDatabase _database;

    public ProductServiceSemCache(SimulatedDatabase database) => _database = database;

    public Product? GetProduct(string id) => _database.GetProduct(id);
}

/// <summary>
/// CENÁRIO B: Usa cache com TTL (desempenho otimizado)
/// </summary>
public class ProductServiceComCache
{
    private readonly SimulatedDatabase _database;
    private readonly ConcurrentDictionary<string, CacheEntry> _cache = new();
    private readonly int _ttlSeconds;

    public ProductServiceComCache(SimulatedDatabase database, int ttlSeconds)
    {
        _database = database;
        _ttlSeconds = ttlSeconds;
    }

    public Product? GetProduct(string id)
    {
        // Verifica se está no cache e não expirou
        if (_cache.TryGetValue(id, out var entry) && !entry.IsExpired)
        {
            return entry.Product;
        }

        // Cache miss ou expirado - busca do banco
        var product = _database.GetProduct(id);
        if (product != null)
        {
            _cache[id] = new CacheEntry(product, DateTime.Now.AddSeconds(_ttlSeconds));
        }

        return product;
    }

    public void ClearCache() => _cache.Clear();

    private record CacheEntry(Product Product, DateTime ExpiresAt)
    {
        public bool IsExpired => DateTime.Now > ExpiresAt;
    }
}
