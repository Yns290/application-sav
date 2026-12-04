using SAV.Metier.Donnees;
using SAV.Metier.Modeles;

namespace SAV.Metier.Services
{
    /// <summary>
    /// Toutes les actions sur les tickets SAV, avec leurs règles de gestion.
    /// Joue le rôle du "SAVController" des diagrammes de séquence.
    /// </summary>
    public class TicketService
    {
        public const int LongueurMaxDescription = 2000;

        private readonly TicketRepository tickets;
        private readonly OrderLineRepository lignes;
        private readonly OrderRepository commandes;

        public TicketService(TicketRepository tickets, OrderLineRepository lignes, OrderRepository commandes)
        {
            this.tickets = tickets;
            this.lignes = lignes;
            this.commandes = commandes;
        }

        // =====================================================================
        //  Côté client
        // =====================================================================

        /// <summary>
        /// F04 : créer un ticket sur une ligne de commande. Retourne le numéro du ticket.
        /// </summary>
        public int CreerTicket(User client, int idLigneCommande, int quantite, MotifRetour motif,
            EtatArticle etat, SolutionSouhaitee solution, string description)
        {
            Controles.VerifierRole(client, Role.Client);

            // RG05 : le ticket concerne une ligne de commande qui existe
            OrderLine ligne = lignes.Find(idLigneCommande);
            if (ligne == null)
            {
                throw new RegleMetierException("L'article sélectionné n'existe pas.");
            }

            // RG02 : la commande doit appartenir au client connecté
            Order commande = commandes.Find(ligne.IdCommande);
            if (commande == null || commande.IdUtilisateur != client.Id)
            {
                throw new RegleMetierException("Cet article ne fait pas partie de vos commandes.");
            }

            // RG06 : 1 <= quantité concernée <= quantité achetée
            if (quantite < 1 || quantite > ligne.Quantite)
            {
                throw new RegleMetierException("La quantité concernée doit être comprise entre 1 et " + ligne.Quantite + ".");
            }

            // RG08 : motif, état et solution doivent être des valeurs prévues
            if (!Enum.IsDefined(motif) || !Enum.IsDefined(etat) || !Enum.IsDefined(solution))
            {
                throw new RegleMetierException("Veuillez choisir un motif, un état et une solution valides.");
            }

            // Description obligatoire
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new RegleMetierException("La description du problème est obligatoire.");
            }
            if (description.Trim().Length > LongueurMaxDescription)
            {
                throw new RegleMetierException("La description ne doit pas dépasser " + LongueurMaxDescription + " caractères.");
            }

            SAVTicket ticket = new SAVTicket();
            ticket.IdLigneCommande = idLigneCommande;
            ticket.Quantite = quantite;
            ticket.Motif = motif;
            ticket.EtatArticle = etat;
            ticket.ResolutionSouhaitee = solution;
            ticket.Description = description.Trim();
            ticket.Statut = StatutTicket.Nouveau;   // RG07 : statut "Nouveau" à la création
            ticket.DateCreation = DateTime.Now;
            ticket.DateModification = ticket.DateCreation;

            return tickets.Create(ticket);
        }

        /// <summary>F05 : les tickets du client connecté uniquement (RG02).</summary>
        public List<SAVTicket> ConsulterTicketsClient(User client)
        {
            Controles.VerifierRole(client, Role.Client);
            return tickets.FindByUser(client.Id);
        }

        // =====================================================================
        //  Côté client ET employé
        // =====================================================================

        /// <summary>
        /// F06 / F10 : détail d'un ticket.
        /// Un client ne peut voir que ses propres tickets (RG02) ; un employé SAV voit tout.
        /// </summary>
        public SAVTicket ConsulterTicket(User utilisateur, int idTicket)
        {
            if (utilisateur == null)
            {
                throw new RegleMetierException("Vous devez être connecté.");
            }

            SAVTicket ticket = tickets.Find(idTicket);
            if (ticket == null)
            {
                throw new RegleMetierException("Ce ticket n'existe pas.");
            }

            if (utilisateur.Role == Role.Client && ticket.IdClient != utilisateur.Id)
            {
                throw new RegleMetierException("Ce ticket ne vous appartient pas.");
            }

            return ticket;
        }

        // =====================================================================
        //  Côté employé SAV
        // =====================================================================

        /// <summary>F09 : tous les tickets (réservé au service SAV).</summary>
        public List<SAVTicket> ConsulterTousLesTickets(User employe)
        {
            Controles.VerifierRole(employe, Role.EmployeSav);
            return tickets.All();
        }

        /// <summary>F12 : accepter la demande.</summary>
        public void Accepter(User employe, int idTicket)
        {
            ChangerStatut(employe, idTicket, StatutTicket.Accepte);
        }

        /// <summary>F12 : refuser la demande.</summary>
        public void Refuser(User employe, int idTicket)
        {
            ChangerStatut(employe, idTicket, StatutTicket.Refuse);
        }

        /// <summary>
        /// F13 : faire évoluer le statut.
        /// RG11 : seul un employé SAV peut le faire, et seulement selon le cycle de vie.
        /// </summary>
        public void ChangerStatut(User employe, int idTicket, StatutTicket nouveauStatut)
        {
            Controles.VerifierRole(employe, Role.EmployeSav);

            SAVTicket ticket = tickets.Find(idTicket);
            if (ticket == null)
            {
                throw new RegleMetierException("Ce ticket n'existe pas.");
            }

            if (!CycleTicket.EstAutorisee(ticket.Statut, nouveauStatut))
            {
                throw new RegleMetierException("Impossible de passer du statut « " + Libelles.Statut(ticket.Statut)
                    + " » au statut « " + Libelles.Statut(nouveauStatut) + " ».");
            }

            tickets.UpdateStatus(idTicket, nouveauStatut);
        }
    }
}
