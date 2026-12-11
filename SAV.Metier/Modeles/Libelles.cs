namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Textes en français affichés à l'écran pour chaque valeur d'énumération.
    /// </summary>
    public static class Libelles
    {
        public static string Statut(StatutTicket statut)
        {
            switch (statut)
            {
                case StatutTicket.Nouveau: return "Nouveau";
                case StatutTicket.EnCours: return "En cours";
                case StatutTicket.Accepte: return "Accepté";
                case StatutTicket.Refuse: return "Refusé";
                case StatutTicket.Resolu: return "Résolu";
                case StatutTicket.Ferme: return "Fermé";
                default: return statut.ToString();
            }
        }

        public static string Motif(MotifRetour motif)
        {
            switch (motif)
            {
                case MotifRetour.Defectueux: return "Défectueux";
                case MotifRetour.Endommage: return "Endommagé";
                case MotifRetour.MauvaisArticle: return "Mauvais article reçu";
                case MotifRetour.ArticleManquant: return "Article manquant";
                case MotifRetour.Autre: return "Autre";
                default: return motif.ToString();
            }
        }

        public static string Etat(EtatArticle etat)
        {
            switch (etat)
            {
                case EtatArticle.NonOuvert: return "Non ouvert";
                case EtatArticle.Ouvert: return "Ouvert";
                case EtatArticle.Endommage: return "Endommagé";
                default: return etat.ToString();
            }
        }

        public static string Solution(SolutionSouhaitee solution)
        {
            switch (solution)
            {
                case SolutionSouhaitee.Echange: return "Échange";
                case SolutionSouhaitee.Remboursement: return "Remboursement";
                default: return solution.ToString();
            }
        }

        public static string RoleUtilisateur(Role role)
        {
            switch (role)
            {
                case Role.Client: return "Client";
                case Role.Administrateur: return "Administrateur SAV";
                case Role.AgentSav: return "Agent SAV";
                default: return role.ToString();
            }
        }
    }
}
