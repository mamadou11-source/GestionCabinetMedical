using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.DAL;

namespace GestionCabinetMedical.BLL.Managers
{
    public class RendezVousManager
    {
        private readonly CabinetDAL _dal = new CabinetDAL();

        public void ValiderRendezVous(DateTime debut, int duree)
        {
            if (debut <= DateTime.Now)
                throw new ValidationException("Le rendez-vous doit être dans le futur.");

            if (duree < 15 || duree > 120)
                throw new ValidationException("La durée doit être entre 15 et 120 minutes.");

            if (debut.DayOfWeek == DayOfWeek.Saturday ||
                debut.DayOfWeek == DayOfWeek.Sunday)
                throw new ValidationException("Le cabinet est fermé la fin de semaine.");

            DateTime fin = debut.AddMinutes(duree);

            if (debut.TimeOfDay < TimeSpan.FromHours(8) ||
                fin.TimeOfDay > TimeSpan.FromHours(17))
                throw new ValidationException("Le rendez-vous doit se situer entre 8 h et 17 h.");
        }
        public List<RendezVous> ObtenirAgenda(int idMedecin, DateTime jour)
        {
            var table = _dal.ObtenirAgenda(idMedecin, jour);

            List<RendezVous> rendezVous = new List<RendezVous>();

            foreach (var ligne in table)
            {
                rendezVous.Add(new RendezVous
                {
                    IdRendezVous = ligne.IdRendezVous,
                    IdPatient = ligne.IdPatient,
                    IdMedecin = ligne.IdMedecin,
                    DateHeureDebut = ligne.DateHeureDebut,
                    DureeMinutes = ligne.DureeMinutes,
                    Motif = ligne.IsMotifNull() ? null : ligne.Motif,
                    Statut = ligne.Statut
                });
            }

            return rendezVous;
        }
        public int Planifier(int idPatient, int idMedecin, DateTime debut, int duree, string? motif)
        {
            ValiderRendezVous(debut, duree);

            var conflit = _dal.InsererSansConflit(
                idPatient, idMedecin, debut, duree, motif, out int idRendezVous);

            if (conflit != null)
            {
                DateTime finConflit = conflit.Value.DateHeureDebut
                    .AddMinutes(conflit.Value.DureeMinutes);

                throw new ValidationException(
                    $"Conflit avec un rendez-vous de {conflit.Value.DateHeureDebut:HH:mm} à {finConflit:HH:mm}.");
            }

            return idRendezVous;
        }
        public void Annuler(int idRendezVous)
        {
            _dal.AnnulerRendezVous(idRendezVous);
        }
        public List<RendezVous> ObtenirAgendaPlanifie(int idMedecin, DateTime jour)
        {
            var rendezVous = ObtenirAgenda(idMedecin, jour);

            var agenda = rendezVous
                .Where(r => r.Statut == "Planifie")
                .OrderBy(r => r.DateHeureDebut)
                .ToList();

            return agenda;
        }
        public List<RendezVous> ObtenirAgendaPlanifieQuery(int idMedecin, DateTime jour)
        {
            var rendezVous = ObtenirAgenda(idMedecin, jour);

            var agenda = from r in rendezVous
                         where r.Statut == "Planifie"
                         orderby r.DateHeureDebut
                         select r;

            return agenda.ToList();
        }
        public List<DateTime> CreneauxLibres(int idMedecin, DateTime jour, int duree = 30)
        {
            var occupes = ObtenirAgenda(idMedecin, jour)
                .Where(r => r.Statut == "Planifie")
                .ToList();

            var libres = new List<DateTime>();

            for (var t = jour.Date.AddHours(8);
                 t.AddMinutes(duree) <= jour.Date.AddHours(17);
                 t = t.AddMinutes(duree))
            {
                var test = new RendezVous
                {
                    IdMedecin = idMedecin,
                    DateHeureDebut = t,
                    DureeMinutes = duree
                };

                if (!occupes.Any(o => o.Chevauche(test)))
                {
                    libres.Add(t);
                }
            }

            return libres;
        }
        public void ExporterAgendaCSV(int idMedecin, DateTime jour, string cheminFichier)
        {
            var rendezVous = ObtenirAgenda(idMedecin, jour);

            using (StreamWriter writer = new StreamWriter(cheminFichier, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("IdRendezVous;IdPatient;IdMedecin;DateHeureDebut;DateHeureFin;DureeMinutes;Motif;Statut");

                foreach (var r in rendezVous)
                {
                    writer.WriteLine(
                        $"{r.IdRendezVous};{r.IdPatient};{r.IdMedecin};" +
                        $"{r.DateHeureDebut:yyyy-MM-dd HH:mm};" +
                        $"{r.DateHeureFin:yyyy-MM-dd HH:mm};" +
                        $"{r.DureeMinutes};{r.Motif};{r.Statut}");
                }
            }
        }
        // Retourne le nombre de rendez-vous planifiés aujourd'hui.
        public int CompterRendezVousAujourdhui()
        {
            return _dal.CompterRendezVousAujourdhui();
        }

        // Retourne le nombre total de rendez-vous annulés.
        public int CompterRendezVousAnnules()
        {
            return _dal.CompterRendezVousAnnules();
        }
    }
}