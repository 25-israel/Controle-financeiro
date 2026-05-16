using Microsoft.AspNetCore.Mvc;
using contasapg.Data;
using System.Linq;
using System;

using Microsoft.AspNetCore.Authorization;

namespace contasapg.Controllers;

/// <summary>
/// Controlador responsável pela página inicial (Dashboard) do sistema financeiro.
/// Apresenta o resumo geral: total de receitas, despesas, saldo do mês e limites de gastos dos cartões.
/// </summary>
[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    /// <summary>Injeta o contexto do banco de dados na inicialização do controlador.</summary>
    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Ação principal que renderiza o Dashboard.
    /// Calcula totais de Receitas (do mês anterior), Despesas (do mês atual) e Gastos no Cartão.
    /// Utiliza Cookies para lembrar o último mês/ano acessado.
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

        // As receitas de um mês pagam as contas do mês seguinte. 
        // Portanto, para o Saldo de "mesFiltro", usamos as Receitas de "mesFiltro - 1".
        int mesReceita = mesFiltro - 1;
        int anoReceita = anoFiltro;
        if (mesReceita == 0)
        {
            mesReceita = 12;
            anoReceita--;
        }

        ViewBag.TotalReceitas = _context.Receitas
            .Where(x => x.Data.Month == mesReceita && x.Data.Year == anoReceita)
            .Sum(x => (decimal?)x.Valor) ?? 0;

        ViewBag.TotalDespesas = _context.Despesas
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .Sum(x => (decimal?)x.Valor) ?? 0;

        ViewBag.TotalCartoes = _context.GastosNoCartao
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .Sum(x => (decimal?)x.Valor) ?? 0;

        ViewBag.TotalCombustivel = _context.GastosNoCartao
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .Where(x => x.Descricao.Contains("Combustivel") || x.Descricao.Contains("Posto"))
            .Sum(x => (decimal?)x.Valor) ?? 0;

        ViewBag.TotalMercado = _context.GastosNoCartao
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .Where(x => x.Descricao.Contains("Mercado") || x.Descricao.Contains("Supermercado"))
            .Sum(x => (decimal?)x.Valor) ?? 0;
        
        ViewBag.TotalDespesas += ViewBag.TotalCartoes;
        ViewBag.Saldo = (decimal)ViewBag.TotalReceitas - (decimal)ViewBag.TotalDespesas;

        ViewBag.MesAtual = mesFiltro;
        ViewBag.AnoAtual = anoFiltro;

        return View();
    }

    /// <summary>
    /// Ação administrativa que limpa os registros do banco de dados de Receitas, Despesas e Cartões.
    /// </summary>
    [HttpPost]
    public IActionResult LimparBanco()
    {
        _context.Receitas.RemoveRange(_context.Receitas);
        _context.Despesas.RemoveRange(_context.Despesas);
        _context.GastosNoCartao.RemoveRange(_context.GastosNoCartao);
        _context.SaveChanges();
        
        return RedirectToAction("Index");
    }
}
