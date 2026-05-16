using Microsoft.AspNetCore.Mvc;
using contasapg.Models;
using contasapg.Data;
using System.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System;

using Microsoft.AspNetCore.Authorization;

namespace contasapg.Controllers;

/// <summary>
/// Controlador responsável pelo gerenciamento de Gastos nos Cartões de Crédito.
/// Gerencia os gastos, parcelamentos, faturas mensais e configurações dos cartões.
/// </summary>
[Authorize]
public class CartoesController : Controller
{
    private readonly AppDbContext _context;

    /// <summary>Injeta o contexto do banco de dados.</summary>
    public CartoesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista os gastos e parcelas lançados para a fatura do mês atual.
    /// Carrega também a lista de cartões cadastrados.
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

        var gastos = _context.GastosNoCartao
            .Where(x => x.Data.Month == mesFiltro && x.Data.Year == anoFiltro)
            .OrderBy(x => x.Data)
            .ToList();

        var meusCartoes = _context.Cartoes.ToList();
        ViewBag.MeusCartoes = meusCartoes;

        ViewBag.MesAtual = mesFiltro;
        ViewBag.AnoAtual = anoFiltro;

        return View(gastos);
    }

    /// <summary>
    /// Lança um novo gasto no cartão, calculando em qual mês cairá a fatura 
    /// (com base na data de fechamento do cartão configurado).
    /// Também envia alerta por e-mail caso os limites de "Combustível" sejam atingidos.
    /// </summary>
    [HttpPost]
    public IActionResult Adicionar(string nomeCartao, string descricao, string valorTotalTexto, DateTime data, int parcelas, bool recorrente)
    {
        // Converte o texto para decimal aceitando ponto ou vírgula
        decimal valor = 0;
        if (!string.IsNullOrEmpty(valorTotalTexto))
        {
            string valorLimpo = valorTotalTexto.Replace(",", ".");
            decimal.TryParse(valorLimpo, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        if (!string.IsNullOrEmpty(nomeCartao) && valor > 0)
        {
            DateTime dataBase = data == default ? DateTime.Now : data;
            
            // Verifica se o cartão tem configuração de fechamento
            var configCartao = _context.Cartoes.FirstOrDefault(c => c.Nome.ToLower() == nomeCartao.ToLower());
            if (configCartao != null)
            {
                // Calcula a data da fatura baseada no dia da compra e fechamento
                DateTime dataFechamentoMesAtual = new DateTime(dataBase.Year, dataBase.Month, Math.Min(configCartao.DiaFechamento, DateTime.DaysInMonth(dataBase.Year, dataBase.Month)));
                
                DateTime dataFechamentoReal = dataBase.Day <= configCartao.DiaFechamento 
                                                ? dataFechamentoMesAtual 
                                                : dataFechamentoMesAtual.AddMonths(1);
                
                // O vencimento ocorre no mesmo mês se o dia de vencimento for maior que o dia de fechamento
                // caso contrário (ex: fechamento 25, vencimento 05), o vencimento vai para o mês seguinte
                DateTime vencimentoMesBase = new DateTime(dataFechamentoReal.Year, dataFechamentoReal.Month, Math.Min(configCartao.DiaVencimento, DateTime.DaysInMonth(dataFechamentoReal.Year, dataFechamentoReal.Month)));
                
                DateTime vencimento = configCartao.DiaVencimento > configCartao.DiaFechamento 
                                        ? vencimentoMesBase 
                                        : vencimentoMesBase.AddMonths(1);
                
                // Usamos o vencimento como data base para a fatura (assim ela aparece no mês em que deve ser paga)
                dataBase = vencimento;
            }
            
            // Lógica de parcelas vs recorrência
            int totalParcelas = recorrente ? 24 : (parcelas > 0 ? parcelas : 1);
            decimal valorDaParcela = recorrente ? valor : (valor / totalParcelas);
            Guid grupoId = Guid.NewGuid();

            // Criamos um registro para cada parcela/mês
            for (int i = 0; i < totalParcelas; i++)
            {
                var novoGasto = new CartaoGasto {
                    NomeCartao = nomeCartao,
                    Descricao = descricao,
                    Valor = valorDaParcela,
                    Data = dataBase.AddMonths(i),
                    ParcelaAtual = recorrente ? 1 : i + 1, // Se for recorrente, não tem "1/24", é fixo
                    TotalParcelas = totalParcelas,
                    IsRecorrente = recorrente,
                    CompraId = grupoId
                };
                _context.GastosNoCartao.Add(novoGasto);
            }

            _context.SaveChanges();



            return RedirectToAction("Index", new { mes = dataBase.Month, ano = dataBase.Year });
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Exclui um gasto específico ou toda a série de parcelas associada à compra original.
    /// </summary>
    [HttpPost]
    public IActionResult Excluir(int id, bool excluirTudo = false)
    {
        var item = _context.GastosNoCartao.Find(id);
        if (item != null)
        {
            int m = item.Data.Month;
            int a = item.Data.Year;
            
            if (excluirTudo)
            {
                var relacionados = _context.GastosNoCartao.Where(x => x.CompraId == item.CompraId).ToList();
                _context.GastosNoCartao.RemoveRange(relacionados);
            }
            else
            {
                _context.GastosNoCartao.Remove(item);
            }

            _context.SaveChanges();
            return RedirectToAction("Index", new { mes = m, ano = a });
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Antecipa o pagamento de uma parcela futura, trazendo a data de vencimento dela para o mês atual.
    /// </summary>
    [HttpPost]
    public IActionResult AdiantarParcela(Guid compraId, int proximaParcela, int mesAtual, int anoAtual)
    {
        // Busca a próxima parcela dessa compra que ainda está no futuro
        var parcelaFutura = _context.GastosNoCartao
            .Where(x => x.CompraId == compraId && x.ParcelaAtual == proximaParcela)
            .FirstOrDefault();

        if (parcelaFutura != null)
        {
            // Traz a parcela para o mês que o usuário está visualizando
            parcelaFutura.Data = new DateTime(anoAtual, mesAtual, DateTime.Now.Day);
            _context.SaveChanges();
        }

        return RedirectToAction("Index", new { mes = mesAtual, ano = anoAtual });
    }

    /// <summary>
    /// Alterna o status (Pago / Não Pago) de um gasto no cartão.
    /// </summary>
    [HttpPost]
    public IActionResult AlternarPago(int id)
    {
        var item = _context.GastosNoCartao.Find(id);
        if (item != null)
        {
            item.Pago = !item.Pago;
            _context.SaveChanges();
            return RedirectToAction("Index", new { mes = item.Data.Month, ano = item.Data.Year });
        }
        return RedirectToAction("Index");
    }

    /// <summary>
    /// Salva ou atualiza os dados de configuração de um Cartão de Crédito 
    /// (como nome, dia de fechamento, dia de vencimento e cor).
    /// </summary>
    [HttpPost]
    public IActionResult SalvarCartao(int id, string nome, int diaFechamento, int diaVencimento, string corHex)
    {
        if (!string.IsNullOrEmpty(nome))
        {
            if (id > 0)
            {
                var cartao = _context.Cartoes.Find(id);
                if (cartao != null)
                {
                    cartao.Nome = nome;
                    cartao.DiaFechamento = diaFechamento;
                    cartao.DiaVencimento = diaVencimento;
                    cartao.CorHex = corHex ?? "#1e293b";
                }
            }
            else
            {
                _context.Cartoes.Add(new Cartao
                {
                    Nome = nome,
                    DiaFechamento = diaFechamento,
                    DiaVencimento = diaVencimento,
                    CorHex = corHex ?? "#1e293b"
                });
            }
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}
