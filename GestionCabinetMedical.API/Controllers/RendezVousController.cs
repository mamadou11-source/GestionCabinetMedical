using GestionCabinetMedical.BLL.Managers;
using GestionCabinetMedical.BLL.Models;
using Microsoft.AspNetCore.Mvc;
using GestionCabinetMedical.BLL;

namespace GestionCabinetMedical.API.Controllers
{
    public record DemandeRdv(
        int IdPatient,
        int IdMedecin,
        DateTime Debut,
        int Duree,
        string? Motif
    );

    [Route("api/rendezvous")]
    [ApiController]
    public class RendezVousController : ControllerBase
    {
        private readonly RendezVousManager _manager = new RendezVousManager();

        // GET : api/rendezvous/medecins/1/creneaux?jour=2027-01-12
        [HttpGet("medecins/{id}/creneaux")]
        public IActionResult CreneauxLibres(int id, [FromQuery] DateTime jour)
        {
            var creneaux = _manager.CreneauxLibres(id, jour);

            return Ok(creneaux);
        }

        // GET : api/rendezvous/medecins/1/agenda?jour=2027-01-12
        [HttpGet("medecins/{id}/agenda")]
        public IActionResult ObtenirAgenda(int id, [FromQuery] DateTime jour)
        {
            var agenda = _manager.ObtenirAgenda(id, jour);

            return Ok(agenda);
        }

        // POST : api/rendezvous
        [HttpPost]
        public IActionResult Planifier([FromBody] DemandeRdv demande)
        {
            try
            {
                int id = _manager.Planifier(
                    demande.IdPatient,
                    demande.IdMedecin,
                    demande.Debut,
                    demande.Duree,
                    demande.Motif
                );

                return Created($"/api/rendezvous/{id}", new { IdRendezVous = id });
            }
            catch (ValidationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        // DELETE : api/rendezvous/1
        [HttpDelete("{id}")]
        public IActionResult Annuler(int id)
        {
            _manager.Annuler(id);

            return NoContent();
        }
    }
}