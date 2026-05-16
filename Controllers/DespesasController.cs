using Microsoft.AspNetCore.Mvc;
using contasapg.Models;
using contasapg.Data;
using System.Linq;
using System.Globalization;

using Microsoft.AspNetCore.Authorization;

namespace contasapg.Controllers;

/// <summary>
/// Controlador responsável pelo gerenciamento de Despesas (Contas a Pagar).
/// Permite listar, adicionar e excluir despesas, bem como alterar o status de "Pago".
/// </summary>
[Authorize]
public class DespesasController : Controller
{
    private readonly AppDbContext _context;

    /// <summary>Injeta o contexto do banco de dados na inicialização do controlador.</summary>
    public DespesasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista as despesas de um determinado mês e ano. 
    /// Adiciona também uma despesa virtual representando a soma da fatura dos cartões daquele mês.
    /// </summary>
    public IActionResult Index(int? mes, int? ano)
    {
        // PERSISTÊNCIA: Tenta ler dos cookies se não vier na URL
        if (mes.HasValue) Response.Cookies.Append("Filtro_Mes", mes.Value.ToString());
        else if (Request.Cookies.ContainsKey("Filtro_Mes")) mes = int.Parse(Request.Cookies["Filtro_Mes"]!);

        if (ano.HasValue) Response.Cookies.Append("Filtro_Ano", ano.Value.ToString());
        else if (Request.Cookies.ContainsKey("Filtro_Ano")) ano = int.Parse(Request.Cookies["Filtro_Ano"]!);

        int mesFiltro = mes ?? DateTime.Now.Month;
        int anoFiltro = ano ?? DateTime.Now.Year;

        // Calculamos o total dos cartões vindo do banco FILTRADO pelo mês
        decimal totalCartoes = _context.GastosNoCartao
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .Sum(x => (decimal?)x.Valor) ?? 0;

        // Buscamos as despesas do banco FILTRADAS
        var despesas = _context.Despesas
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .ToList();

        if (totalCartoes > 0)
        {
            despesas.Add(new Despesa { 
                Descricao = "FATURA CARTÕES", 
                Valor = totalCartoes, 
                Data = new DateTime(anoFiltro, mesFiltro, 1) 
            });
        }

        ViewBag.MesAtual = mesFiltro;
        ViewBag.AnoAtual = anoFiltro;

        return View(despesas);
    }

    /// <summary>
    /// Adiciona uma nova despesa ao banco de dados. 
    /// Caso seja marcada como recorrente, gera registros para os próximos 24 meses associados pelo mesmo GrupoId.
    /// </summary>
    [HttpPost]
    public IActionResult Adicionar(string nome, string valorTexto, DateTime data, bool recorrente)
    {
        // Converte o texto para decimal aceitando ponto ou vírgula
        decimal valor = 0;
        if (!string.IsNullOrEmpty(valorTexto))
        {
            string valorLimpo = valorTexto.Replace(",", ".");
            decimal.TryParse(valorLimpo, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        if (!string.IsNullOrEmpty(nome) && valor > 0)
        {
            DateTime dataBase = data == default ? DateTime.Now : data;
            
            // Se for recorrente, criamos para os próximos 24 meses
            int repeticoes = recorrente ? 24 : 1;
            Guid grupoId = Guid.NewGuid();

            for (int i = 0; i < repeticoes; i++)
            {
                var novaDespesa = new Despesa {
                    Descricao = nome.ToUpper(),
                    Valor = valor,
                    Data = dataBase.AddMonths(i),
                    IsRecorrente = recorrente,
                    GrupoId = recorrente ? grupoId : null
                };
                _context.Despesas.Add(novaDespesa);
            }

            _context.SaveChanges();
            return RedirectToAction("Index", new { mes = dataBase.Month, ano = dataBase.Year });
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Exclui uma despesa específica. 
    /// Se a opção "excluirTudo" for verdadeira, exclui também todas as futuras ocorrências desse grupo recorrente.
    /// </summary>
    [HttpPost]
    public IActionResult Excluir(int id, bool excluirTudo = false)
    {
        var item = _context.Despesas.Find(id);
        if (item != null)
        {
            int m = item.Data.Month;
            int a = item.Data.Year;

            if (excluirTudo && item.GrupoId.HasValue)
            {
                var relacionados = _context.Despesas.Where(x => x.GrupoId == item.GrupoId).ToList();
                _context.Despesas.RemoveRange(relacionados);
            }
            else
            {
                _context.Despesas.Remove(item);
            }

            _context.SaveChanges();
            return RedirectToAction("Index", new { mes = m, ano = a });
        }
        return RedirectToAction("Index");
    }
    
    /// <summary>
    /// Alterna o status de pagamento (Pago / Não Pago) de uma despesa.
    /// </summary>
    [HttpPost]
    public IActionResult AlternarPago(int id)
    {
        var item = _context.Despesas.Find(id);
        if (item != null)
        {
            item.Pago = !item.Pago;
            _context.SaveChanges();
            return RedirectToAction("Index", new { mes = item.Data.Month, ano = item.Data.Year });
        }
        return RedirectToAction("Index");
    }
}
