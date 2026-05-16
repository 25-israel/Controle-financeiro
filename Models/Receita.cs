namespace contasapg.Models;

/// <summary>
/// Modelo que representa uma receita ou entrada de dinheiro no sistema (contas a receber).
/// </summary>
public class Receita
{
    /// <summary>Identificador único da receita.</summary>
    public int Id { get; set; }
    /// <summary>Nome ou origem da receita (Ex: Salário, Rendimentos).</summary>
    public string Nome { get; set; } = string.Empty;
    /// <summary>Valor monetário esperado da receita.</summary>
    public decimal Valor { get; set; }
    /// <summary>Data em que a receita é esperada ou foi recebida.</summary>
    public DateTime Data { get; set; } = DateTime.Now;
    /// <summary>Indica se esta é uma receita que se repete em períodos futuros.</summary>
    public bool IsRecorrente { get; set; }
    /// <summary>Identificador para agrupar receitas recorrentes geradas em lote.</summary>
    public Guid? GrupoId { get; set; }
    /// <summary>Indica se o valor já foi efetivamente recebido na conta.</summary>
    public bool Recebido { get; set; }
}
