using Microsoft.AspNetCore.Mvc;
using contasapg.Models;
using contasapg.Data;
using System.Linq;

using Microsoft.AspNetCore.Authorization;
using System.Globalization;

namespace contasapg.Controllers;

/// <summary>
/// Controlador responsável pelo gerenciamento de Receitas (Contas a Receber).
/// Permite listar, adicionar e excluir receitas, bem como gerenciar se já foram recebidas.
/// </summary>
[Authorize]
public class ReceitasController : Controller
{
    private readonly AppDbContext _context;

    /// <summary>Injeta o contexto do banco de dados na inicialização do controlador.</summary>
    public ReceitasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista as receitas do mês anterior ao mês selecionado.
    /// Isso atende à regra de negócio de que as receitas de um mês pagam as contas do mês seguinte.
    /// </summary>
    public IActionResult Index(int? mes, int? ano)
    {
        // PERSISTÊNCIA: Tenta ler dos cookies se não vier na URL
        if (mes.HasValue) Response.Cookies.Append("Filtro_Mes", mes.Value.ToString());
        else if (Request.Cookies.ContainsKey("Filtro_Mes")) mes = int.Parse(Request.Cookies["Filtro_Mes"]!);

        if (ano.HasValue) Response.Cookies.Append("Filtro_Ano", ano.Value.ToString());
        else if (Request.Cookies.ContainsKey("Filtro_Ano")) ano = int.Parse(Request.Cookies["Filtro_Ano"]!);

        // Se não vier mês/ano, pega o de hoje
        int mesFiltro = mes ?? DateTime.Now.Month;
        int anoFiltro = ano ?? DateTime.Now.Year;

        // Desloca 1 mês para trás para as Receitas
        int mesReceita = mesFiltro - 1;
        int anoReceita = anoFiltro;
        if (mesReceita == 0)
        {
            mesReceita = 12;
            anoReceita--;
        }

        var receitas = _context.Receitas
            .Where(x => x.Data.Month == mesReceita && x.Data.Year == anoReceita)
            .ToList();

        ViewBag.MesAtual = mesFiltro;
        ViewBag.AnoAtual = anoFiltro;

        ViewBag.MesReferenciaReceita = mesReceita;
        ViewBag.AnoReferenciaReceita = anoReceita;

        return View(receitas);
    }

    /// <summary>
    /// Adiciona uma nova receita.
    /// Se for marcada como recorrente, gera registros para os próximos 24 meses (projetando 2 anos de recebimentos).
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

            // Se for recorrente, criamos para os próximos 24 meses (2 anos de salário projetado)
            int repeticoes = recorrente ? 24 : 1;
            Guid grupoId = Guid.NewGuid();

            for (int i = 0; i < repeticoes; i++)
            {
                var novaReceita = new Receita {
                    Nome = nome.ToUpper(),
                    Valor = valor,
                    Data = dataBase.AddMonths(i),
                    IsRecorrente = recorrente,
                    GrupoId = recorrente ? grupoId : null
                };
                _context.Receitas.Add(novaReceita);
            }

            _context.SaveChanges();
            
            // Redireciona de volta para a visualização original (mesFiltro), ou seja, o mês SEGUINTE ao da receita que acabou de adicionar
            int mesRetorno = dataBase.Month + 1;
            int anoRetorno = dataBase.Year;
            if (mesRetorno == 13)
            {
                mesRetorno = 1;
                anoRetorno++;
            }
            return RedirectToAction("Index", new { mes = mesRetorno, ano = anoRetorno });
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Exclui uma receita específica.
    /// Pode excluir também todo o grupo de receitas recorrentes caso excluirTudo seja verdadeiro.
    /// </summary>
    [HttpPost]
    public IActionResult Excluir(int id, bool excluirTudo = false)
    {
        var itemParaRemover = _context.Receitas.Find(id);
        if (itemParaRemover != null)
        {
            int m = itemParaRemover.Data.Month;
            int a = itemParaRemover.Data.Year;

            if (excluirTudo && itemParaRemover.GrupoId.HasValue)
            {
                var relacionados = _context.Receitas.Where(x => x.GrupoId == itemParaRemover.GrupoId).ToList();
                _context.Receitas.RemoveRange(relacionados);
            }
            else
            {
                _context.Receitas.Remove(itemParaRemover);
            }

            _context.SaveChanges();
            
            int mesRetorno = m + 1;
            int anoRetorno = a;
            if (mesRetorno == 13)
            {
                mesRetorno = 1;
                anoRetorno++;
            }
            return RedirectToAction("Index", new { mes = mesRetorno, ano = anoRetorno });
        }
        return RedirectToAction("Index");
    }
    
    /// <summary>
    /// Alterna o status (Recebido / Pendente) de uma receita.
    /// </summary>
    [HttpPost]
    public IActionResult AlternarRecebido(int id)
    {
        var item = _context.Receitas.Find(id);
        if (item != null)
        {
            item.Recebido = !item.Recebido;
            _context.SaveChanges();

            int mesRetorno = item.Data.Month + 1;
            int anoRetorno = item.Data.Year;
            if (mesRetorno == 13)
            {
                mesRetorno = 1;
                anoRetorno++;
            }
            return RedirectToAction("Index", new { mes = mesRetorno, ano = anoRetorno });
        }
        return RedirectToAction("Index");
    }
}
