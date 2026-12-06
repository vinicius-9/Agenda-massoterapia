using BemEstarAgenda.DTOs;
using BemEstarAgenda.Exceptions;
using BemEstarAgenda.Services;
using BemEstarAgenda.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BemEstarAgenda.Controllers;

[Authorize]
public class ClientesController(ClienteService clientes) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> Index(string? busca) =>
        View(new ClientesViewModel { Busca = busca, Itens = await clientes.Listar(TerapeutaId, busca) });

    [HttpPost]
    public async Task<IActionResult> Criar(ClienteRequest requisicao)
    {
        try
        {
            await clientes.Criar(TerapeutaId, requisicao);
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            return View(nameof(Index), new ClientesViewModel
            {
                Itens = await clientes.Listar(TerapeutaId, null),
                Nome = requisicao.Nome,
                Telefone = requisicao.Telefone,
                Observacoes = requisicao.Observacoes,
                Erro = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            await clientes.Excluir(TerapeutaId, id);
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            return View(nameof(Index), new ClientesViewModel
            {
                Itens = await clientes.Listar(TerapeutaId, null),
                Erro = ex.Message
            });
        }
    }
}