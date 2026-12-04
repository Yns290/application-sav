namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Compte utilisateur : client ou employé SAV (table "utilisateur").
    /// Correspond à la classe User du diagramme de classes.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }

        /// <summary>Mot de passe HACHÉ (jamais le mot de passe en clair).</summary>
        public string MotDePasse { get; set; }

        public Role Role { get; set; }

        public string NomComplet
        {
            get { return Prenom + " " + Nom; }
        }
    }
}
