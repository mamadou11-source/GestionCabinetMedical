using GestionCabinetMedical.BLL.Managers;
using Microsoft.AspNetCore.Mvc;

namespace GestionCabinetMedical.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedecinsController : ControllerBase
    {
        private readonly MedecinManager _manager = new MedecinManager();

        // GET : api/medecins
        [HttpGet]
        public IActionResult ObtenirTous()
        {
            var medecins = _manager.ObtenirTous();

            return Ok(medecins);
        }
    }
}