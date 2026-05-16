using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using contasapg.Data;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// FORÇAR CULTURA BRASILEIRA (Marreta)
// Bloco responsável por definir a cultura padrão da aplicação para "pt-BR".
// Isso garante que moedas, datas e números sejam formatados corretamente (ex: uso de vírgula para decimais).
var cultureInfo = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

// Configurar Localização Brasileira (Middleware)
// Configura o middleware de localização para aceitar apenas "pt-BR" nas requisições.
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(cultureInfo);
    options.SupportedCultures = new[] { cultureInfo };
    options.SupportedUICultures = new[] { cultureInfo };
});

// Configurar Banco de Dados SQLite
// Bloco responsável por injetar o contexto do Entity Framework Core utilizando o SQLite como banco de dados local.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=financas.db"));

// Configurar Identity (Segurança)
// Bloco que configura a autenticação e autorização do sistema.
// Relaxa as exigências de senha (apenas 4 caracteres) para facilitar o uso interno.
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
}).AddEntityFrameworkStores<AppDbContext>();

// Add services to the container.
// Bloco de registro de serviços. Injeta controladores, páginas Razor (usadas pelo Identity) e serviços customizados (como o EmailService).
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); 

var app = builder.Build();

// Ativar Localização
// Habilita o middleware de localização definido anteriormente.
var locOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (locOptions != null) app.UseRequestLocalization(locOptions.Value);
else app.UseRequestLocalization("pt-BR");

// Configure the HTTP request pipeline.
// Bloco que configura o pipeline de requisições. Define a página de erro para produção e ativa o HTTPS HSTS.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Bloco que redireciona requisições HTTP para HTTPS e habilita o roteamento.
app.UseHttpsRedirection();
app.UseRouting();

// Bloco que habilita a segurança: verifica quem é o usuário (Autenticação) e o que ele pode acessar (Autorização).
app.UseAuthentication();
app.UseAuthorization();

// Bloco que mapeia os assets estáticos (arquivos no wwwroot, como css, js e imagens).
app.MapStaticAssets();

// Bloco que define a rota padrão da aplicação (controlador Home, ação Index).
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Mapeia as rotas das páginas Razor (necessário para a tela de login/registro do Identity).
app.MapRazorPages();

// Inicia a aplicação.
app.Run();
