using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace BemEstarAgenda.Controllers;

public abstract class BaseController : Controller
{
    protected int TerapeutaId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
