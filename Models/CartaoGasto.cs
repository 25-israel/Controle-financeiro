namespace contasapg.Models;

/// <summary>
/// Modelo que representa um gasto individual ou parcela de compra realizada em um cartão de crédito.
/// </summary>
public class CartaoGasto
{
    /// <summary>Identificador único do gasto.</summary>
    public int Id { get; set; }
    /// <summary>Nome do cartão onde o gasto foi efetuado (Ex: Nubank, Inter...).</summary>
    public string NomeCartao { get; set; } = string.Empty; // Ex: Nubank, Inter...
    /// <summary>Descrição da compra ou serviço pago (Ex: Netflix, Mercado...).</summary>
    public string Descricao { get; set; } = string.Empty; // Ex: Netflix, Mercado...
    /// <summary>Valor monetário do gasto.</summary>
    public decimal Valor { get; set; }
    /// <summary>Data em que a compra foi realizada.</summary>
    public DateTime Data { get; set; } = DateTime.Now;
    
    // Novos campos para parcelamento
    /// <summary>Número da parcela atual, no caso de compras parceladas.</summary>
    public int ParcelaAtual { get; set; } = 1;
    /// <summary>Número total de parcelas da compra.</summary>
    public int TotalParcelas { get; set; } = 1;
    /// <summary>Identificador comum para agrupar as várias parcelas de uma mesma compra.</summary>
    public Guid CompraId { get; set; } = Guid.NewGuid(); // Para agrupar parcelas da mesma compra
    /// <summary>Indica se este é um gasto recorrente (assinatura) que se repete mensalmente.</summary>
    public bool IsRecorrente { get; set; }
    /// <summary>Indica se o gasto já foi devidamente pago na fatura correspondente.</summary>
    public bool Pago { get; set; }
}
