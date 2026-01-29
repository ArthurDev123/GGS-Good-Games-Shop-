// Controllers/PagoController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GGS.ViewModels;
using GGS.Assemblers;
using ApplicationCore.Domain.Services;
using ApplicationCore.Domain.CP;
using ApplicationCore.Domain.DTOs;

namespace GGS.Controllers
{
    [Authorize]
    public class PagoController : Controller
    {
    }
}