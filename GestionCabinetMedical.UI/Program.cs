using GestionCabinetMedical.UI.Forms;

namespace GestionCabinetMedical.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using (FrmSplash splash = new FrmSplash())
            {
                splash.ShowDialog();
            }

            Application.Run(new FrmMain());
        }
    }
}