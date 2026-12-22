using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestionCabinetMedical.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly PatientManager _manager = new PatientManager();

        // GET : api/patients
        [HttpGet]
        public IActionResult ObtenirTous()
        {
            var patients = _manager.ObtenirTous();

            return Ok(patients);
        }

        // POST : api/patients
        [HttpPost]
        public IActionResult Ajouter(Patient patient)
        {
            if (patient == null)
                return BadRequest("Les informations du patient sont obligatoires.");

            _manager.Ajouter(patient);

            return Ok("Patient ajouté avec succès.");
        }
    }
}