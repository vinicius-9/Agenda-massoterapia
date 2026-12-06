using System.Globalization;
using BemEstarAgenda.Data;
using BemEstarAgenda.Entities;
using BemEstarAgenda.Repositories;
using BemEstarAgenda.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

//
var ptBr = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = ptBr;
CultureInfo.DefaultThreadCurrentUICulture = ptBr;
//

var arquivoEnv = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(arquivoEnv))
{
    foreach (var linha in File.ReadAllLines(arquivoEnv))
    {
        var l = linha.Trim();
        if (l == "" || l.StartsWith('#') || !l.Contains('=')) continue;
        var i = l.IndexOf('=');
        var chave = l[..i].Trim();
        var valor = l[(i + 1)..].Trim().Trim('"');
        if (Environment.GetEnvironmentVariable(chave) is null)
            Environment.SetEnvironmentVariable(chave, valor);
    }
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
var conexao = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION")
    ?? builder.Configuration.GetConnectionString("Padrao");
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(conexao));

builder.Services.AddSingleton(new EmailConfig(
    Environment.GetEnvironmentVariable("SMTP_HOST") ?? "smtp-relay.brevo.com",
    int.TryParse(Environment.GetEnvironmentVariable("SMTP_PORT"), out var portaSmtp) ? portaSmtp : 587,
    Environment.GetEnvironmentVariable("SMTP_USER"),
    Environment.GetEnvironmentVariable("SMTP_PASSWORD"),
    Environment.GetEnvironmentVariable("SMTP_FROM")));
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<IPasswordHasher<Terapeuta>, PasswordHasher<Terapeuta>>();

builder.Services.AddScoped<TerapeutaRepository>();
builder.Services.AddScoped<EspecialidadeRepository>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ServicoRepository>();
builder.Services.AddScoped<AgendamentoRepository>();

builder.Services.AddScoped<ContaService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<ServicoService>();
builder.Services.AddScoped<AgendamentoService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = "agenda.auth";
        o.Cookie.SameSite = SameSiteMode.Strict;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.LoginPath = "/Conta/Login";
        o.AccessDeniedPath = "/Conta/Login";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ptBr),
    SupportedCultures = [ptBr],
    SupportedUICultures = [ptBr],
    RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()]
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Conta}/{action=Login}/{id?}");

app.Run();