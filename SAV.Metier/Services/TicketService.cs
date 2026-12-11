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
        private readonly UserRepository utilisateurs;

        public TicketService(TicketRepository tickets, OrderLineRepository lignes, OrderRepository commandes,
            UserRepository utilisateurs)
        {
            this.tickets = tickets;
            this.lignes = lignes;
            this.commandes = commandes;
            this.utilisateurs = utilisateurs;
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
        //  Côté client, administrateur ET agent
        // =====================================================================

        /// <summary>
        /// F06 / F10 : détail d'un ticket. Chacun ne voit que ce qui le concerne :
        ///  - un client : uniquement ses propres tickets (RG02) ;
        ///  - un agent  : uniquement les tickets qui lui sont assignés (RG15) ;
        ///  - l'administrateur : tous les tickets.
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

            if (utilisateur.Role == Role.AgentSav && ticket.IdAgent != utilisateur.Id)
            {
                throw new RegleMetierException("Ce ticket n'est pas assigné à vous.");
            }

            return ticket;
        }

        // =====================================================================
        //  Côté administrateur SAV : voir tous les tickets et les assigner
        // =====================================================================

        /// <summary>F09 : tous les tickets (réservé à l'administrateur).</summary>
        public List<SAVTicket> ConsulterTousLesTickets(User administrateur)
        {
            Controles.VerifierRole(administrateur, Role.Administrateur);
            return tickets.All();
        }

        /// <summary>Liste des agents SAV, pour choisir à qui assigner un ticket.</summary>
        public List<User> ListerAgents(User administrateur)
        {
            Controles.VerifierRole(administrateur, Role.Administrateur);
            return utilisateurs.FindAgents();
        }

        /// <summary>
        /// Assigner (ou réassigner) un ticket à un agent.
        /// RG13 : seul l'administrateur peut assigner, et uniquement à un agent SAV.
        /// RG14 : un seul agent par ticket ; réassignation possible tant que le ticket n'est pas fermé.
        /// L'assignation ne change pas le statut : c'est l'agent qui fera évoluer le ticket.
        /// </summary>
        public void AssignerTicket(User administrateur, int idTicket, int idAgent)
        {
            Controles.VerifierRole(administrateur, Role.Administrateur);

            SAVTicket ticket = tickets.Find(idTicket);
            if (ticket == null)
            {
                throw new RegleMetierException("Ce ticket n'existe pas.");
            }

            if (ticket.Statut == StatutTicket.Ferme)
            {
                throw new RegleMetierException("Ce ticket est fermé : il ne peut plus être assigné.");
            }

            User agent = utilisateurs.Find(idAgent);
            if (agent == null || agent.Role != Role.AgentSav)
            {
                throw new RegleMetierException("La personne choisie n'est pas un agent SAV.");
            }

            if (ticket.IdAgent == idAgent)
            {
                throw new RegleMetierException("Ce ticket est déjà assigné à " + agent.NomComplet + ".");
            }

            tickets.Assign(idTicket, idAgent);
        }

        // =====================================================================
        //  Côté agent SAV : traiter les tickets qui lui sont assignés
        // =====================================================================

        /// <summary>RG15 : un agent ne voit que les tickets qui lui sont assignés.</summary>
        public List<SAVTicket> ConsulterTicketsAgent(User agent)
        {
            Controles.VerifierRole(agent, Role.AgentSav);
            return tickets.FindByAgent(agent.Id);
        }

        /// <summary>F12 : accepter la demande.</summary>
        public void Accepter(User agent, int idTicket)
        {
            ChangerStatut(agent, idTicket, StatutTicket.Accepte);
        }

        /// <summary>F12 : refuser la demande.</summary>
        public void Refuser(User agent, int idTicket)
        {
            ChangerStatut(agent, idTicket, StatutTicket.Refuse);
        }

        /// <summary>
        /// F13 : faire évoluer le statut.
        /// RG11 : seul l'agent ASSIGNÉ au ticket peut le faire, et seulement selon le cycle de vie.
        /// </summary>
        public void ChangerStatut(User agent, int idTicket, StatutTicket nouveauStatut)
        {
            Controles.VerifierRole(agent, Role.AgentSav);

            SAVTicket ticket = tickets.Find(idTicket);
            if (ticket == null)
            {
                throw new RegleMetierException("Ce ticket n'existe pas.");
            }

            if (ticket.IdAgent != agent.Id)
            {
                throw new RegleMetierException("Seul l'agent assigné à ce ticket peut modifier son statut.");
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
