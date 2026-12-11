using SAV.Metier.Modeles;

namespace SAV.WinForms.Outils
{
    /// <summary>Petites aides d'affichage partagées par les fenêtres.</summary>
    internal static class Affichage
    {
        /// <summary>Couleur associée à chaque statut de ticket.</summary>
        public static Color CouleurStatut(StatutTicket statut)
        {
            switch (statut)
            {
                case StatutTicket.Nouveau: return Color.RoyalBlue;
                case StatutTicket.EnCours: return Color.DarkOrange;
                case StatutTicket.Accepte: return Color.ForestGreen;
                case StatutTicket.Refuse: return Color.Firebrick;
                case StatutTicket.Resolu: return Color.Teal;
                default: return Color.DimGray;
            }
        }

        /// <summary>Texte affiché quand aucun agent n'a encore été choisi.</summary>
        public const string TexteNonAssigne = "En attente d'attribution";

        /// <summary>Version courte, pour une colonne de tableau : "Julie Moreau (Livraison et colis)".</summary>
        public static string AgentCourt(SAVTicket ticket)
        {
            if (!ticket.EstAssigne)
            {
                return TexteNonAssigne;
            }
            return ticket.NomAgent + " (" + ticket.SpecialiteAgent + ")";
        }

        /// <summary>Version complète, pour le détail : "Julie Moreau – Agent SAV, service Livraison et colis".</summary>
        public static string AgentComplet(SAVTicket ticket)
        {
            if (!ticket.EstAssigne)
            {
                return TexteNonAssigne + " à un agent";
            }
            return ticket.NomAgent + "  –  Agent SAV, service « " + ticket.SpecialiteAgent + " »";
        }

        public static string Prix(decimal montant)
        {
            return montant.ToString("0.00") + " €";
        }

        public static string Date(DateTime date)
        {
            return date.ToString("dd/MM/yyyy");
        }

        public static string DateHeure(DateTime date)
        {
            return date.ToString("dd/MM/yyyy à HH:mm");
        }

        /// <summary>Message d'erreur "règle de gestion non respectée".</summary>
        public static void Avertir(string message)
        {
            MessageBox.Show(message, "Application SAV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Informer(string message)
        {
            MessageBox.Show(message, "Application SAV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Retourne la valeur (cachée) de la colonne "Id" de la ligne sélectionnée,
        /// ou -1 si aucune ligne n'est sélectionnée.
        /// </summary>
        public static int IdSelectionne(DataGridView grille, DataGridViewColumn colonneId)
        {
            if (grille.CurrentRow == null)
            {
                return -1;
            }
            return (int)grille.CurrentRow.Cells[colonneId.Index].Value;
        }
    }
}
