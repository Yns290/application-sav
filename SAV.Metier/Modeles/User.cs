namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Compte utilisateur : client, administrateur SAV ou agent SAV (table "utilisateur").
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

        /// <summary>
        /// Domaine de compétence d'un agent SAV (ex. "Produits défectueux").
        /// Vide (null) pour les clients et l'administrateur.
        /// Aide l'administrateur à choisir l'agent adapté au problème.
        /// </summary>
        public string Specialite { get; set; }

        public string NomComplet
        {
            get { return Prenom + " " + Nom; }
        }
    }
}
