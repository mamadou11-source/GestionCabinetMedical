namespace GestionCabinetMedical.BLL.Models
{
    public class RendezVous
    {
        public int IdRendezVous { get; set; }
        public int IdPatient { get; set; }
        public int IdMedecin { get; set; }
        public DateTime DateHeureDebut { get; set; }
        public int DureeMinutes { get; set; } = 30;
        public string? Motif { get; set; }
        public string Statut { get; set; } = "Planifie";

        public DateTime DateHeureFin => DateHeureDebut.AddMinutes(DureeMinutes);

        public bool Chevauche(RendezVous autre)
            => DateHeureDebut < autre.DateHeureFin && DateHeureFin > autre.DateHeureDebut;
    }
}