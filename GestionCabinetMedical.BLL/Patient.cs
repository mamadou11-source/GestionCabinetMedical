namespace GestionCabinetMedical.BLL.Models
{
    public class Patient
    {
        public int IdPatient { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateNaissance { get; set; }
        public string? Telephone { get; set; }
        public string? Courriel { get; set; }
    }
}