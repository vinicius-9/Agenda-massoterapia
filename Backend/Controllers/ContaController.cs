using System.Security.Claims;
using BemEstarAgenda.DTOs;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Services;
using BemEstarAgenda.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BemEstarAgenda.Controllers;

public class ContaController(ContaService conta) : BaseController
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Agendamentos");

        return View(new LoginViewModel());
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        try
        {
            var perfil = await conta.Autenticar(new LoginRequest(modelo.Email, modelo.Senha));
            await Entrar(perfil);
            return RedirectToAction("Index", "Agendamentos");
        }
        catch (RegraNegocioException ex)
        {
            modelo.Erro = ex.Message;
            return View(modelo);
        }
    }

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Cadastro() =>
        View(new CadastroViewModel { Especialidades = await conta.ListarEspecialidades() });

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> Cadastro(CadastroViewModel modelo)
    {
        try
        {
            var perfil = await conta.Cadastrar(
                new CadastroRequest(modelo.Nome, modelo.Email, modelo.Senha, modelo.EspecialidadesIds));
            await Entrar(perfil);
            return RedirectToAction("Index", "Agendamentos");
        }
        catch (RegraNegocioException ex)
        {
            modelo.Erro = ex.Message;
            modelo.Especialidades = await conta.ListarEspecialidades();
            return View(modelo);
        }
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Recuperar(string? email = null) =>
        View(new RecuperarViewModel { Email = email });

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> EnviarCodigo(RecuperarViewModel modelo)
    {
        try
        {
            await conta.SolicitarRecuperacao(new SolicitarCodigoRequest(modelo.Email));
            ModelState.Clear();
            modelo.Codigo = null;
            modelo.NovaSenha = null;
            modelo.CodigoEnviado = true;
            modelo.Aviso = "Se o e-mail estiver cadastrado, enviamos um código de 6 dígitos (válido por 15 minutos). Se você pediu há poucos instantes, use o último código recebido.";
            return View(nameof(Recuperar), modelo);
        }
        catch (RegraNegocioException ex)
        {
            modelo.Erro = ex.Message;
            return View(nameof(Recuperar), modelo);
        }
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> ConfirmarRecuperacao(RecuperarViewModel modelo)
    {
        try
        {
            await conta.RedefinirSenha(new RecuperarRequest(modelo.Email, modelo.Codigo, modelo.NovaSenha));
            TempData["Aviso"] = "Senha redefinida. Faça login com a nova senha.";
            return RedirectToAction(nameof(Login));
        }
        catch (RegraNegocioException ex)
        {
            modelo.CodigoEnviado = true;
            modelo.Erro = ex.Message;
            return View(nameof(Recuperar), modelo);
        }
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, Authorize]
    public async Task<IActionResult> Perfil()
    {
        var perfil = await conta.ObterPerfil(TerapeutaId);
        return View(await MontarPerfil(perfil.Nome, perfil.Email, perfil.EspecialidadesIds, null));
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Perfil(PerfilViewModel modelo)
    {
        try
        {
            var perfil = await conta.AtualizarPerfil(TerapeutaId, new PerfilRequest(modelo.Nome, modelo.EspecialidadesIds, modelo.SenhaAtual, modelo.NovaSenha));
            await Entrar(perfil);
            TempData["Ok"] = "Perfil atualizado.";
            return RedirectToAction(nameof(Perfil));
        }
        catch (RegraNegocioException ex)
        {
            var atual = await conta.ObterPerfil(TerapeutaId);
            return View(await MontarPerfil(modelo.Nome, atual.Email, modelo.EspecialidadesIds, ex.Message));
        }
    }

    async Task<PerfilViewModel> MontarPerfil(string? nome, string email, List<int> marcadas, string? erro) => new()
    {
        Nome = nome,
        Email = email,
        EspecialidadesIds = marcadas,
        Especialidades = await conta.ListarEspecialidades(),
        Erro = erro
    };

    async Task Entrar(PerfilResponse perfil)
    {
        var identidade = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, perfil.Id.ToString()),
                new Claim(ClaimTypes.Name, perfil.Nome)
            },
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade));
    }
}