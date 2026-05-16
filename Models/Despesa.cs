namespace contasapg.Models;

/// <summary>
/// Modelo que representa uma despesa ou saída de dinheiro do sistema (contas a pagar).
/// </summary>
public class Despesa
{
    /// <summary>Identificador único da despesa.</summary>
    public int Id { get; set; }
    /// <summary>Descrição ou nome da despesa (Ex: Aluguel, Conta de Luz).</summary>
    public string Descricao { get; set; } = string.Empty;
    /// <summary>Valor monetário a ser pago.</summary>
    public decimal Valor { get; set; }
    /// <summary>Data de vencimento ou data em que a despesa deve ser paga.</summary>
    public DateTime Data { get; set; } = DateTime.Now;
    /// <summary>Indica se esta é uma despesa que se repete ao longo dos meses.</summary>
    public bool IsRecorrente { get; set; }
    /// <summary>Identificador para agrupar despesas recorrentes que foram geradas em lote.</summary>
    public Guid? GrupoId { get; set; }
    /// <summary>Indica se a despesa já foi efetivamente paga.</summary>
    public bool Pago { get; set; }
}
