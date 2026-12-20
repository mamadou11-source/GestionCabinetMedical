using GestionCabinetMedical.UI.Forms;
using GestionCabinetMedical.BLL.Managers;

namespace GestionCabinetMedical.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Affichage du Splash Screen.
            using (FrmSplash splash = new FrmSplash())
            {
                splash.ShowDialog();
            }

            // Vérification de l'existence des comptes.
            AuthentificationManager authManager =
                new AuthentificationManager();

            if (!authManager.UtilisateursExistants())
            {
                // Initialisation des comptes lors du premier démarrage.
                using (FrmInitialisation initialisation =
                       new FrmInitialisation())
                {
                    if (initialisation.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }
            }

            // Affichage de la connexion.
            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            // Gestion des sessions utilisateur.
            bool continuer = true;

            while (continuer)
            {
                using (FrmMain main = new FrmMain())
                {
                    Application.Run(main);

                    // Si l'utilisateur demande une déconnexion,
                    // on retourne à la page de connexion.
                    if (main.DeconnexionDemandee)
                    {
                        using (FrmLogin login = new FrmLogin())
                        {
                            continuer = login.ShowDialog() == DialogResult.OK;
                        }
                    }
                    else
                    {
                        continuer = false;
                    }
                }
            }
        }
    }
}