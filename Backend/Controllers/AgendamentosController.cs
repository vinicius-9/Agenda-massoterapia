using BemEstarAgenda.DTOs;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Services;
using BemEstarAgenda.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BemEstarAgenda.Controllers;

[Authorize]
public class AgendamentosController(
    AgendamentoService agendamentos,
    ClienteService clientes,
    ServicoService servicos) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(string modo = "dia", DateTime? data = null)
    {
        var dia = (data ?? DateTime.Today).Date;

        return View(new AgendamentosViewModel
        {
            Modo = modo,
            Data = dia,
            Itens = await agendamentos.Listar(TerapeutaId, modo, dia),
            Clientes = await clientes.Listar(TerapeutaId, null),
            Servicos = await servicos.Listar(TerapeutaId),
            Erro = TempData["Erro"] as string
        });
    }

    [HttpPost]
    public async Task<IActionResult> Criar(AgendamentoRequest requisicao)
    {
        try
        {
            await agendamentos.Criar(TerapeutaId, requisicao);
            return RedirectToAction(nameof(Index), new { data = requisicao.DataHora!.Value.ToString("yyyy-MM-dd") });
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    public async Task<IActionResult> AlterarStatus(int id, string? status, string modo = "dia", DateTime? data = null)
    {
        try
        {
            await agendamentos.AlterarStatus(TerapeutaId, id, new StatusRequest(status));
        }
        catch (RegraNegocioException ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index), new { modo, data = (data ?? DateTime.Today).ToString("yyyy-MM-dd") });
    }
}
