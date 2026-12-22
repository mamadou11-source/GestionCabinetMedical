using GestionCabinetMedical.BLL.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace GestionCabinetMedical.Web.Controllers
{
    [Authorize]
    public class PatientsController : Controller 
    {

        private readonly PatientManager _manager = new PatientManager();

        public IActionResult Index(string? recherche)
        {
            var patients = string.IsNullOrWhiteSpace(recherche)
                ? _manager.ObtenirTous()
                : _manager.RechercherParNom(recherche);

            ViewBag.Recherche = recherche;

            return View(patients);
        }
    }
}