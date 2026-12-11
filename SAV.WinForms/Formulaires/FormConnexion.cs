using SAV.Metier.Modeles;
using SAV.WinForms.Outils;

namespace SAV.WinForms.Formulaires
{
    /// <summary>Fenêtre de connexion (F01). C'est la première fenêtre affichée.</summary>
    public partial class FormConnexion : Form
    {
        public FormConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            lblErreur.Text = "";

            User utilisateur = AppServices.Auth.Authentifier(txtEmail.Text, txtMotDePasse.Text);
            if (utilisateur == null)
            {
                lblErreur.Text = "E-mail ou mot de passe incorrect.";
                txtMotDePasse.Clear();
                txtMotDePasse.Focus();
                return;
            }

            Session.UtilisateurConnecte = utilisateur;

            // On cache la connexion et on ouvre l'écran d'accueil selon le rôle.
            Hide();
            Form accueil;
            if (utilisateur.Role == Role.Client)
            {
                accueil = new FormCommandes();
            }
            else
            {
                // Administrateur ET agent : même fenêtre, qui s'adapte au rôle
                // (tous les tickets pour l'admin, seulement les siens pour l'agent).
                accueil = new FormTicketsSav();
            }

            // ShowDialog "attend" que la fenêtre d'accueil soit fermée (= déconnexion).
            accueil.ShowDialog();
            accueil.Dispose();

            // Déconnexion : on oublie l'utilisateur et on revient à la connexion.
            Session.UtilisateurConnecte = null;
            txtMotDePasse.Clear();
            Show();
            txtEmail.Focus();
        }
    }
}
