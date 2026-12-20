using System;
using System.Security.Cryptography;
using GestionCabinetMedical.DAL;

namespace GestionCabinetMedical.BLL.Managers
{
    public class AuthentificationManager
    {
        private const int Iterations = 600000;

        private readonly CabinetDAL _dal = new CabinetDAL();

        // Génère un hachage sécurisé du mot de passe.
        public string HacherMotDePasse(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                motDePasse,
                sel,
                Iterations,
                HashAlgorithmName.SHA256,
                32);

            return $"{Iterations}.{Convert.ToBase64String(sel)}." +
                   $"{Convert.ToBase64String(hash)}";
        }

        // Vérifie le mot de passe.
        public bool VerifierMotDePasse(
            string motDePasse,
            string motDePasseHash)
        {
            try
            {
                string[] parties = motDePasseHash.Split('.');

                if (parties.Length != 3)
                    return false;

                int iterations = int.Parse(parties[0]);

                byte[] sel = Convert.FromBase64String(parties[1]);
                byte[] hashEnregistre =
                    Convert.FromBase64String(parties[2]);

                byte[] hashCalcule = Rfc2898DeriveBytes.Pbkdf2(
                    motDePasse,
                    sel,
                    iterations,
                    HashAlgorithmName.SHA256,
                    hashEnregistre.Length);

                return CryptographicOperations.FixedTimeEquals(
                    hashCalcule,
                    hashEnregistre);
            }
            catch
            {
                return false;
            }
        }

        // Crée un nouvel utilisateur.
        public void CreerUtilisateur(
            string nomUtilisateur,
            string motDePasse,
            string role)
        {
            if (string.IsNullOrWhiteSpace(nomUtilisateur) ||
                string.IsNullOrWhiteSpace(motDePasse) ||
                string.IsNullOrWhiteSpace(role))
            {
                throw new ArgumentException(
                    "Tous les champs sont obligatoires.");
            }

            string motDePasseHash = HacherMotDePasse(motDePasse);

            _dal.AjouterUtilisateur(
                nomUtilisateur,
                motDePasseHash,
                role);
        }

        // Authentifie un utilisateur.
        public bool Authentifier(
            string nomUtilisateur,
            string motDePasse,
            out string role)
        {
            role = string.Empty;

            if (string.IsNullOrWhiteSpace(nomUtilisateur) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                return false;
            }

            var utilisateur = _dal.ObtenirUtilisateur(nomUtilisateur);

            if (utilisateur == null)
                return false;

            if (!VerifierMotDePasse(
                motDePasse,
                utilisateur.Value.MotDePasseHash))
            {
                return false;
            }

            role = utilisateur.Value.Role;

            return true;
        }
        // Vérifie si des comptes utilisateurs existent.
        public bool UtilisateursExistants()
        {
            return _dal.CompterUtilisateurs() > 0;
        }
    }
}