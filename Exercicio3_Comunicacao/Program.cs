/*
 * =============================================================================
 * EXERCÍCIO 3: TRADE-OFF SIMPLICIDADE vs RESILIÊNCIA
 * =============================================================================
 * 
 * CENÁRIO: Sistema de e-commerce processando um pedido.
 * Fluxo: Pedido → Estoque → Pagamento → Notificação
 * 
 * DECISÃO ARQUITETURAL: Como os serviços se comunicam?
 * 
 * CENÁRIO A (Síncrono): Chamadas REST em cadeia
 *   → Simples de implementar e debugar
 *   → Se um serviço cair, toda a cadeia falha
 * 
 * CENÁRIO B (Assíncrono): Mensageria com filas
 *   → Resiliente (pedido não é perdido se um serviço cair)
 *   → Mais complexo, eventual consistency, debug mais difícil
 * 
 * =============================================================================
 */

using System.Collections.Concurrent;
using System.Threading.Channels;

Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine(" EXERCÍCIO 3: COMUNICAÇÃO - SIMPLICIDADE vs RESILIÊNCIA");
Console.WriteLine("=".PadRight(70, '='));
Console.WriteLine();

// ============================================================================
// PARTE 1: Cenário Feliz (tudo funcionando)
// ============================================================================
Console.WriteLine("▶ PARTE 1: CENÁRIO FELIZ (todos os serviços online)");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

// Serviços funcionando normalmente
var estoqueOk = new EstoqueService(disponivel: true, online: true);
var pagamentoOk = new PagamentoService(online: true);
var notificacaoOk = new NotificacaoService(online: true);

var sistemaSincrono = new PedidoServiceSincrono(estoqueOk, pagamentoOk, notificacaoOk);
var sistemaAssincrono = new PedidoServiceAssincrono(estoqueOk, pagamentoOk, notificacaoOk);

var pedido1 = new Pedido("PED-001", "Cliente João", "Notebook Gamer", 4599.99m);

Console.WriteLine($"Processando: {pedido1}");
Console.WriteLine();

Console.WriteLine("SÍNCRONO:");
var resultadoSync = sistemaSincrono.ProcessarPedido(pedido1);
Console.WriteLine($"Resultado: {resultadoSync}");
Console.WriteLine();

Console.WriteLine("ASSÍNCRONO:");
var resultadoAsync = await sistemaAssincrono.ProcessarPedidoAsync(pedido1);
Console.WriteLine($"Resultado: {resultadoAsync}");
Console.WriteLine();

// ============================================================================
// PARTE 2: Serviço de Notificação Offline
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 2: SERVIÇO DE NOTIFICAÇÃO CAIU!");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

// Notificação offline
var notificacaoOffline = new NotificacaoService(online: false);
var sistemaSincronoFalha = new PedidoServiceSincrono(estoqueOk, pagamentoOk, notificacaoOffline);
var sistemaAssincronoFalha = new PedidoServiceAssincrono(estoqueOk, pagamentoOk, notificacaoOffline);

var pedido2 = new Pedido("PED-002", "Cliente Maria", "Mouse Wireless", 159.90m);

Console.WriteLine($"Processando: {pedido2}");
Console.WriteLine("⚠️  Serviço de Notificação está OFFLINE!");
Console.WriteLine();

Console.WriteLine("SÍNCRONO:");
var resultadoSync2 = sistemaSincronoFalha.ProcessarPedido(pedido2);
Console.WriteLine($"Resultado: {resultadoSync2}");
Console.WriteLine();

Console.WriteLine("ASSÍNCRONO:");
var resultadoAsync2 = await sistemaAssincronoFalha.ProcessarPedidoAsync(pedido2);
Console.WriteLine($"Resultado: {resultadoAsync2}");
Console.WriteLine();

// ============================================================================
// PARTE 3: Serviço de Pagamento Offline (mais crítico!)
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 3: SERVIÇO DE PAGAMENTO CAIU!");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

// Pagamento offline
var pagamentoOffline = new PagamentoService(online: false);
var sistemaSincronoPagFalha = new PedidoServiceSincrono(estoqueOk, pagamentoOffline, notificacaoOk);
var sistemaAssincronoPagFalha = new PedidoServiceAssincrono(estoqueOk, pagamentoOffline, notificacaoOk);

var pedido3 = new Pedido("PED-003", "Cliente Carlos", "Teclado Mecânico", 449.00m);

Console.WriteLine($"Processando: {pedido3}");
Console.WriteLine("⚠️  Serviço de Pagamento está OFFLINE!");
Console.WriteLine();

Console.WriteLine("SÍNCRONO:");
var resultadoSync3 = sistemaSincronoPagFalha.ProcessarPedido(pedido3);
Console.WriteLine($"Resultado: {resultadoSync3}");
Console.WriteLine();

Console.WriteLine("ASSÍNCRONO:");
var resultadoAsync3 = await sistemaAssincronoPagFalha.ProcessarPedidoAsync(pedido3);
Console.WriteLine($"Resultado: {resultadoAsync3}");
Console.WriteLine();

// ============================================================================
// PARTE 4: Visualização da Fila (resiliência)
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 4: VERIFICANDO A FILA DE MENSAGENS");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

var filaStatus = sistemaAssincronoFalha.GetFilaStatus();
Console.WriteLine(filaStatus);
Console.WriteLine();
Console.WriteLine("💡 No modelo assíncrono, as mensagens ficam na fila esperando");
Console.WriteLine("   o serviço voltar. No síncrono, o pedido seria perdido ou");
Console.WriteLine("   o cliente receberia um erro.");

// ============================================================================
// PARTE 5: Comparação de Complexidade
// ============================================================================
Console.WriteLine();
Console.WriteLine("▶ PARTE 5: COMPARAÇÃO DE COMPLEXIDADE");
Console.WriteLine("-".PadRight(70, '-'));
Console.WriteLine();

Console.WriteLine("CÓDIGO SÍNCRONO (simples, linear):");
Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
Console.WriteLine("│  var estoque = estoqueService.Reservar(pedido);             │");
Console.WriteLine("│  var pagamento = pagamentoService.Processar(pedido);        │");
Console.WriteLine("│  var notificacao = notificacaoService.Enviar(pedido);       │");
Console.WriteLine("│  return new Resultado(estoque, pagamento, notificacao);     │");
Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
Console.WriteLine();
Console.WriteLine("CÓDIGO ASSÍNCRONO (complexo, mas resiliente):");
Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
Console.WriteLine("│  await filaEstoque.EnviarAsync(pedido);                     │");
Console.WriteLine("│  // Worker separado processa quando puder                   │");
Console.WriteLine("│  // Precisa de: retry, dead-letter queue, idempotência,     │");
Console.WriteLine("│  // compensação (saga), monitoramento de filas...           │");
Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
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
Console.WriteLine(" 1. Se o serviço de PAGAMENTO cair no modelo síncrono, o que acontece");
Console.WriteLine("    com a reserva de estoque que já foi feita?");
Console.WriteLine();
Console.WriteLine(" 2. Como você explicaria para um desenvolvedor júnior debugar um");
Console.WriteLine("    problema no fluxo assíncrono vs síncrono?");
Console.WriteLine();
Console.WriteLine(" 3. Para uma startup com 3 desenvolvedores, qual modelo faz mais");
Console.WriteLine("    sentido? E para uma empresa com 50 desenvolvedores?");
Console.WriteLine();
Console.WriteLine(" 4. Existe um meio-termo? (Dica: Circuit Breaker, Retry com fallback)");
Console.WriteLine();
Console.WriteLine("=".PadRight(70, '='));

// ============================================================================
// CLASSES DE SUPORTE
// ============================================================================

public record Pedido(string Id, string Cliente, string Produto, decimal Valor);

public record ResultadoProcessamento(
    string PedidoId,
    bool Sucesso,
    string Mensagem,
    List<string> Etapas);

/// <summary>
/// Serviço de Estoque
/// </summary>
public class EstoqueService
{
    private readonly bool _disponivel;
    private readonly bool _online;

    public EstoqueService(bool disponivel, bool online)
    {
        _disponivel = disponivel;
        _online = online;
    }

    public (bool sucesso, string mensagem) ReservarEstoque(Pedido pedido)
    {
        Thread.Sleep(50); // Simula latência

        if (!_online)
            throw new Exception("Serviço de Estoque indisponível");

        if (!_disponivel)
            return (false, "Produto sem estoque");

        return (true, $"Estoque reservado para {pedido.Produto}");
    }
}

/// <summary>
/// Serviço de Pagamento
/// </summary>
public class PagamentoService
{
    private readonly bool _online;

    public PagamentoService(bool online) => _online = online;

    public (bool sucesso, string mensagem) ProcessarPagamento(Pedido pedido)
    {
        Thread.Sleep(100); // Simula latência (gateway de pagamento é mais lento)

        if (!_online)
            throw new Exception("Serviço de Pagamento indisponível");

        return (true, $"Pagamento de R$ {pedido.Valor:F2} aprovado");
    }
}

/// <summary>
/// Serviço de Notificação
/// </summary>
public class NotificacaoService
{
    private readonly bool _online;

    public NotificacaoService(bool online) => _online = online;

    public (bool sucesso, string mensagem) EnviarNotificacao(Pedido pedido)
    {
        Thread.Sleep(30); // Simula latência

        if (!_online)
            throw new Exception("Serviço de Notificação indisponível");

        return (true, $"Email enviado para {pedido.Cliente}");
    }
}

/// <summary>
/// CENÁRIO A: Processamento Síncrono (chamadas em cadeia)
/// </summary>
public class PedidoServiceSincrono
{
    private readonly EstoqueService _estoque;
    private readonly PagamentoService _pagamento;
    private readonly NotificacaoService _notificacao;

    public PedidoServiceSincrono(
        EstoqueService estoque,
        PagamentoService pagamento,
        NotificacaoService notificacao)
    {
        _estoque = estoque;
        _pagamento = pagamento;
        _notificacao = notificacao;
    }

    public ResultadoProcessamento ProcessarPedido(Pedido pedido)
    {
        var etapas = new List<string>();

        try
        {
            // Etapa 1: Reservar estoque
            Console.WriteLine("   → Reservando estoque...");
            var (estoqueOk, estoqueMsg) = _estoque.ReservarEstoque(pedido);
            etapas.Add($"✓ Estoque: {estoqueMsg}");

            if (!estoqueOk)
                return new ResultadoProcessamento(pedido.Id, false, estoqueMsg, etapas);

            // Etapa 2: Processar pagamento
            Console.WriteLine("   → Processando pagamento...");
            var (pagamentoOk, pagamentoMsg) = _pagamento.ProcessarPagamento(pedido);
            etapas.Add($"✓ Pagamento: {pagamentoMsg}");

            if (!pagamentoOk)
                return new ResultadoProcessamento(pedido.Id, false, pagamentoMsg, etapas);

            // Etapa 3: Enviar notificação
            Console.WriteLine("   → Enviando notificação...");
            var (notificacaoOk, notificacaoMsg) = _notificacao.EnviarNotificacao(pedido);
            etapas.Add($"✓ Notificação: {notificacaoMsg}");

            return new ResultadoProcessamento(pedido.Id, true, "Pedido processado com sucesso!", etapas);
        }
        catch (Exception ex)
        {
            etapas.Add($"✗ ERRO: {ex.Message}");
            Console.WriteLine($"   ✗ FALHA: {ex.Message}");
            return new ResultadoProcessamento(pedido.Id, false, $"Falha: {ex.Message}", etapas);
        }
    }
}

/// <summary>
/// CENÁRIO B: Processamento Assíncrono (com filas)
/// </summary>
public class PedidoServiceAssincrono
{
    private readonly EstoqueService _estoque;
    private readonly PagamentoService _pagamento;
    private readonly NotificacaoService _notificacao;

    // Simula filas de mensagens
    private readonly ConcurrentQueue<(string fila, Pedido pedido, string status)> _filaPendente = new();
    private readonly List<string> _processados = new();

    public PedidoServiceAssincrono(
        EstoqueService estoque,
        PagamentoService pagamento,
        NotificacaoService notificacao)
    {
        _estoque = estoque;
        _pagamento = pagamento;
        _notificacao = notificacao;
    }

    public async Task<ResultadoProcessamento> ProcessarPedidoAsync(Pedido pedido)
    {
        var etapas = new List<string>();

        // Etapa 1: Enfileira para estoque
        Console.WriteLine("   → Enviando para fila de estoque...");
        await Task.Delay(10); // Simula envio para fila
        etapas.Add("✓ Mensagem enviada para fila: estoque");

        try
        {
            var (estoqueOk, estoqueMsg) = _estoque.ReservarEstoque(pedido);
            etapas.Add($"✓ Estoque processado: {estoqueMsg}");
            _processados.Add($"Estoque: {pedido.Id}");
        }
        catch (Exception ex)
        {
            _filaPendente.Enqueue(("estoque", pedido, "aguardando_retry"));
            etapas.Add($"⏳ Estoque: mensagem na fila (retry quando serviço voltar)");
        }

        // Etapa 2: Enfileira para pagamento
        Console.WriteLine("   → Enviando para fila de pagamento...");
        await Task.Delay(10);
        etapas.Add("✓ Mensagem enviada para fila: pagamento");

        try
        {
            var (pagamentoOk, pagamentoMsg) = _pagamento.ProcessarPagamento(pedido);
            etapas.Add($"✓ Pagamento processado: {pagamentoMsg}");
            _processados.Add($"Pagamento: {pedido.Id}");
        }
        catch (Exception ex)
        {
            _filaPendente.Enqueue(("pagamento", pedido, "aguardando_retry"));
            etapas.Add($"⏳ Pagamento: mensagem na fila (retry quando serviço voltar)");
            Console.WriteLine($"   ⏳ Pagamento enfileirado para retry posterior");
        }

        // Etapa 3: Enfileira para notificação
        Console.WriteLine("   → Enviando para fila de notificação...");
        await Task.Delay(10);
        etapas.Add("✓ Mensagem enviada para fila: notificação");

        try
        {
            var (notificacaoOk, notificacaoMsg) = _notificacao.EnviarNotificacao(pedido);
            etapas.Add($"✓ Notificação processada: {notificacaoMsg}");
            _processados.Add($"Notificação: {pedido.Id}");
        }
        catch (Exception ex)
        {
            _filaPendente.Enqueue(("notificacao", pedido, "aguardando_retry"));
            etapas.Add($"⏳ Notificação: mensagem na fila (retry quando serviço voltar)");
            Console.WriteLine($"   ⏳ Notificação enfileirada para retry posterior");
        }

        var temPendentes = !_filaPendente.IsEmpty;
        var mensagem = temPendentes
            ? "Pedido aceito! Algumas etapas serão processadas quando serviços voltarem."
            : "Pedido processado com sucesso!";

        return new ResultadoProcessamento(pedido.Id, true, mensagem, etapas);
    }

    public string GetFilaStatus()
    {
        if (_filaPendente.IsEmpty)
            return "Fila vazia - todas as mensagens processadas.";

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Mensagens pendentes na fila:");
        foreach (var item in _filaPendente)
        {
            sb.AppendLine($"   📨 [{item.fila}] Pedido {item.pedido.Id} - Status: {item.status}");
        }
        return sb.ToString();
    }
}
