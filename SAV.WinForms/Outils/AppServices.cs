using SAV.Metier.Donnees;
using SAV.Metier.Services;

namespace SAV.WinForms.Outils
{
    /// <summary>
    /// Crée une seule fois la base et les services au démarrage,
    /// puis les rend accessibles à toutes les fenêtres.
    /// </summary>
    internal static class AppServices
    {
        public static AuthService Auth { get; private set; }
        public static CommandeService Commandes { get; private set; }
        public static TicketService Tickets { get; private set; }

        public static void Initialiser(string cheminBase)
        {
            BaseDeDonnees baseDeDonnees = new BaseDeDonnees(cheminBase);
            baseDeDonnees.Initialiser();

            UserRepository utilisateurs = new UserRepository(baseDeDonnees);
            OrderRepository commandes = new OrderRepository(baseDeDonnees);
            OrderLineRepository lignes = new OrderLineRepository(baseDeDonnees);
            TicketRepository tickets = new TicketRepository(baseDeDonnees);

            Auth = new AuthService(utilisateurs);
            Commandes = new CommandeService(commandes, lignes);
            Tickets = new TicketService(tickets, lignes, commandes, utilisateurs);
        }
    }
}
