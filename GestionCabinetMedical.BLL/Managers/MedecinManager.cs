using GestionCabinetMedical.BLL.Models;
using GestionCabinetMedical.DAL;

namespace GestionCabinetMedical.BLL.Managers
{
    public class MedecinManager
    {
        private readonly CabinetDAL _dal = new CabinetDAL();

        public List<Medecin> ObtenirTous()
        {
            var table = _dal.GetMedecins();

            List<Medecin> medecins = new List<Medecin>();

            foreach (var ligne in table)
            {
                medecins.Add(new Medecin
                {
                    IdMedecin = ligne.IdMedecin,
                    Nom = ligne.Nom,
                    Prenom = ligne.Prenom,
                    Specialite = ligne.Specialite
                });
            }

            return medecins;
        }
        public void Ajouter(Medecin medecin)
        {
            _dal.AjouterMedecin(
                medecin.Nom,
                medecin.Prenom,
                medecin.Specialite
            );
        }
        public void Modifier(Medecin medecin)
        {
            _dal.ModifierMedecin(
                medecin.IdMedecin,
                medecin.Nom,
                medecin.Prenom,
                medecin.Specialite
            );
        }
        public void Supprimer(int idMedecin)
        {
            _dal.SupprimerMedecin(idMedecin);
        }
        // Retourne le nombre total de médecins pour le tableau de bord.
        public int CompterMedecins()
        {
            return _dal.CompterMedecins();
        }
    }
}