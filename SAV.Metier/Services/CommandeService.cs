using SAV.Metier.Donnees;
using SAV.Metier.Modeles;

namespace SAV.Metier.Services
{
    /// <summary>
    /// Consultation des commandes par le client (F02, F03).
    /// Joue le rôle du "OrderController" du diagramme de séquence "Consulter ses commandes".
    /// </summary>
    public class CommandeService
    {
        private readonly OrderRepository commandes;
        private readonly OrderLineRepository lignes;

        public CommandeService(OrderRepository commandes, OrderLineRepository lignes)
        {
            this.commandes = commandes;
            this.lignes = lignes;
        }

        /// <summary>F02 : uniquement les commandes du client connecté (RG02).</summary>
        public List<Order> ConsulterCommandes(User client)
        {
            Controles.VerifierRole(client, Role.Client);
            return commandes.FindByUser(client.Id);
        }

        /// <summary>F03 : une commande, seulement si elle appartient au client (RG02).</summary>
        public Order ConsulterCommande(User client, int idCommande)
        {
            Controles.VerifierRole(client, Role.Client);

            Order commande = commandes.Find(idCommande);
            if (commande == null || commande.IdUtilisateur != client.Id)
            {
                throw new RegleMetierException("Cette commande n'existe pas ou ne vous appartient pas.");
            }
            return commande;
        }

        /// <summary>F03 : les articles (lignes) d'une commande du client.</summary>
        public List<OrderLine> ConsulterLignes(User client, int idCommande)
        {
            ConsulterCommande(client, idCommande); // vérifie que la commande est bien à lui
            return lignes.FindByOrder(idCommande);
        }
    }
}
