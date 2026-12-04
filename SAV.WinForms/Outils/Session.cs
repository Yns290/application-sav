using SAV.Metier.Modeles;

namespace SAV.WinForms.Outils
{
    /// <summary>Mémorise l'utilisateur connecté pendant que l'application est ouverte.</summary>
    internal static class Session
    {
        public static User UtilisateurConnecte { get; set; }
    }
}
