using Microsoft.AspNetCore.Mvc;
using TurnosPeluqueria_EJ06.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace TurnosPeluqueria_EJ06.Controllers;

public class TurnosController : Controller
{
    public IActionResult Index()
    {
        BD miBase = new BD();
        ViewBag.turnos = miBase.ObtenerTurnos();
        return View();
    }

    [HttpGet]
    public IActionResult Nuevo()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Nuevo(Turno turno)
    {
        // Estado inicial fijo
        BD miBase = new BD();
        if (string.IsNullOrWhiteSpace(turno.Estado))
            turno.Estado = "Pendiente";

        miBase.AgregarTurno(turno);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Atender(int id)
    {
        BD miBase = new BD();
        miBase.CambiarEstado(id, "Atendido");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Cancelar(int id)
    {
        BD miBase = new BD();
        miBase.CambiarEstado(id, "Cancelado");
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Actualizar(int id, DateTime FechaHora)
    {
        BD miBase = new BD();
        miBase.CambiarFecha(id, FechaHora);
        return RedirectToAction("Index");
    }
}