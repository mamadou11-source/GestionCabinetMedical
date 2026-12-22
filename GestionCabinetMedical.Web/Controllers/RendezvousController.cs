using GestionCabinetMedical.BLL;
using GestionCabinetMedical.BLL.Managers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GestionCabinetMedical.Web.Controllers
{
    [Authorize]

    public class RendezvousController : Controller
    {
        private readonly RendezVousManager _rendezVousManager = new RendezVousManager();
        private readonly MedecinManager _medecinManager = new MedecinManager();
        private readonly PatientManager _patientManager = new PatientManager();

        // Afficher l'agenda d'un médecin
        public IActionResult Index(int idMedecin = 1, DateTime? jour = null)
        {
            DateTime date = jour ?? DateTime.Today;

            var agenda = _rendezVousManager.ObtenirAgenda(idMedecin, date);

            ViewBag.Medecins = _medecinManager.ObtenirTous();
            ViewBag.IdMedecin = idMedecin;
            ViewBag.Jour = date.ToString("yyyy-MM-dd");

            return View(agenda);
        }

        // Afficher les créneaux libres
        public IActionResult Creneaux(int idMedecin, DateTime jour)
        {
            var creneaux = _rendezVousManager.CreneauxLibres(idMedecin, jour);

            ViewBag.IdMedecin = idMedecin;
            ViewBag.Jour = jour.ToString("yyyy-MM-dd");

            return View(creneaux);
        }

        // Afficher le formulaire de réservation
        [HttpGet]
        public IActionResult Create(int idMedecin, DateTime debut)
        {
            ViewBag.Patients = _patientManager.ObtenirTous();
            ViewBag.IdMedecin = idMedecin;
            ViewBag.Debut = debut.ToString("yyyy-MM-ddTHH:mm");

            return View();
        }

        // Enregistrer le rendez-vous
        [HttpPost]
        public IActionResult Create(int idPatient, int idMedecin,
            DateTime debut, int duree, string? motif)
        {
            try
            {
                _rendezVousManager.Planifier(
                    idPatient,
                    idMedecin,
                    debut,
                    duree,
                    motif
                );

                TempData["Message"] = "Rendez-vous réservé avec succès.";

                return RedirectToAction("Index", new
                {
                    idMedecin,
                    jour = debut.Date
                });
            }
            catch (ValidationException ex)
            {
                ViewBag.Patients = _patientManager.ObtenirTous();
                ViewBag.IdMedecin = idMedecin;
                ViewBag.Debut = debut.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.Erreur = ex.Message;

                return View();
            }
        }
    }
}