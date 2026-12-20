using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.DAL;

namespace GestionCabinetMedical.BLL.Managers
{
    public class PatientManager
    {
        private readonly CabinetDAL _dal = new CabinetDAL();

        public List<Patient> ObtenirTous()
        {
            var table = _dal.GetPatients();

            List<Patient> patients = new List<Patient>();

            foreach (var ligne in table)
            {
                patients.Add(new Patient
                {
                    IdPatient = ligne.IdPatient,
                    Nom = ligne.Nom,
                    Prenom = ligne.Prenom,
                    DateNaissance = ligne.DateNaissance,
                    Telephone = ligne.IsTelephoneNull() ? null : ligne.Telephone,
                    Courriel = ligne.IsCourrielNull() ? null : ligne.Courriel
                });
            }

            return patients;
        }

        public List<Patient> RechercherParNom(string nom)
        {
            var table = _dal.RechercherPatients(nom);

            List<Patient> patients = new List<Patient>();

            foreach (var ligne in table)
            {
                patients.Add(new Patient
                {
                    IdPatient = ligne.IdPatient,
                    Nom = ligne.Nom,
                    Prenom = ligne.Prenom,
                    DateNaissance = ligne.DateNaissance,
                    Telephone = ligne.IsTelephoneNull() ? null : ligne.Telephone,
                    Courriel = ligne.IsCourrielNull() ? null : ligne.Courriel
                });
            }

            return patients;
        }
        public void Ajouter(Patient patient)
        {
            _dal.AjouterPatient(
                patient.Nom,
                patient.Prenom,
                patient.DateNaissance,
                patient.Telephone,
                patient.Courriel
            );
        }
        public void Modifier(Patient patient)
        {
            _dal.ModifierPatient(
                patient.IdPatient,
                patient.Nom,
                patient.Prenom,
                patient.DateNaissance,
                patient.Telephone,
                patient.Courriel
            );
        }
        public void Supprimer(int idPatient)
        {
            _dal.SupprimerPatient(idPatient);
        }
        // Retourne le nombre total de patients pour le tableau de bord.
        public int CompterPatients()
        {
            return _dal.CompterPatients();
        }
    }

}