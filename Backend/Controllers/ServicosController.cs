using BemEstarAgenda.DTOs;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Services;
using BemEstarAgenda.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BemEstarAgenda.Controllers;

[Authorize]
public class ServicosController(ServicoService servicos) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await Montar(TempData["Erro"] as string));

    [HttpPost]
    public async Task<IActionResult> Criar(ServicoRequest requisicao)
    {
        try
        {
            await servicos.Criar(TerapeutaId, requisicao);
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    async Task<ServicosViewModel> Montar(string? erro) => new()
    {
        Opcoes = await servicos.ListarOpcoes(TerapeutaId),
        Itens = await servicos.Listar(TerapeutaId),
        Erro = erro
    };
}
