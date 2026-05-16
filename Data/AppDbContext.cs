using Microsoft.EntityFrameworkCore;
using contasapg.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace contasapg.Data;

/// <summary>
/// Contexto do banco de dados principal da aplicação, utilizando Entity Framework Core.
/// Herda de IdentityDbContext para prover funcionalidades de autenticação (usuários, roles).
/// </summary>
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    /// <summary>Construtor padrão que recebe as opções de configuração do contexto.</summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Tabela que armazena os registros de Receitas.</summary>
    public DbSet<Receita> Receitas { get; set; }
    /// <summary>Tabela que armazena os registros de Despesas.</summary>
    public DbSet<Despesa> Despesas { get; set; }
    /// <summary>Tabela que armazena os registros de Gastos nos Cartões de Crédito.</summary>
    public DbSet<CartaoGasto> GastosNoCartao { get; set; }
    /// <summary>Tabela que armazena a configuração dos Cartões de Crédito.</summary>
    public DbSet<Cartao> Cartoes { get; set; }
}
