using SAV.Metier.Donnees;
using SAV.Metier.Services;
using SAV.WinForms.Formulaires;
using SAV.WinForms.Outils;

namespace SAV.WinForms
{
    internal static class Program
    {
        /// <summary>Point d'entrée de l'application : c'est ici que tout commence.</summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Toute erreur non prévue est affichée proprement au lieu de fermer l'application.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += GererErreur;

            try
            {
                AppServices.Initialiser(BaseDeDonnees.CheminParDefaut());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible d'ouvrir la base de données :\n\n" + ex.Message,
                    "Application SAV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormConnexion());
        }

        private static void GererErreur(object sender, ThreadExceptionEventArgs e)
        {
            if (e.Exception is RegleMetierException)
            {
                // Règle de gestion non respectée : simple avertissement.
                Affichage.Avertir(e.Exception.Message);
            }
            else
            {
                MessageBox.Show("Une erreur inattendue s'est produite :\n\n" + e.Exception.Message,
                    "Application SAV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
