namespace contasapg.Models;

/// <summary>
/// Modelo que representa um Cartão de Crédito no sistema.
/// Armazena informações básicas do cartão, como nome, dias de fechamento e vencimento,
/// além de uma cor para identificação visual.
/// </summary>
public class Cartao
{
    /// <summary>Identificador único do cartão.</summary>
    public int Id { get; set; }
    /// <summary>Nome de exibição do cartão (Ex: Nubank, Itaú).</summary>
    public string Nome { get; set; } = string.Empty;
    /// <summary>Dia do mês em que a fatura do cartão é fechada.</summary>
    public int DiaFechamento { get; set; }
    /// <summary>Dia do mês em que a fatura do cartão vence.</summary>
    public int DiaVencimento { get; set; }
    /// <summary>Cor associada ao cartão para exibição nos painéis visuais (formato Hexadecimal).</summary>
    public string CorHex { get; set; } = "#1e293b";
}
