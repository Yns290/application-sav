using SAV.Metier.Modeles;
using SAV.Metier.Services;

namespace SAV.Tests
{
    /// <summary>Tests des tickets SAV : création (F04), consultation (F05, F06, F09), statut (F12, F13).</summary>
    public class TicketServiceTests : BaseDeTest
    {
        // ------------------------------------------------------------------
        //  Création d'un ticket
        // ------------------------------------------------------------------

        [Fact]
        public void Un_ticket_cree_a_le_statut_Nouveau()   // RG07
        {
            int id = CreerTicketValide(Alice);

            SAVTicket ticket = Tickets.ConsulterTicket(Alice, id);
            Assert.Equal(StatutTicket.Nouveau, ticket.Statut);
            Assert.Equal(Alice.Id, ticket.IdClient);
        }

        [Fact]
        public void Le_ticket_cree_apparait_dans_les_tickets_du_client()   // F05
        {
            int avant = Tickets.ConsulterTicketsClient(Alice).Count;

            int id = CreerTicketValide(Alice);

            List<SAVTicket> apres = Tickets.ConsulterTicketsClient(Alice);
            Assert.Equal(avant + 1, apres.Count);
            Assert.Contains(apres, t => t.Id == id);
        }

        [Fact]
        public void Quantite_egale_a_la_quantite_achetee_est_acceptee()   // RG06 (limite haute)
        {
            OrderLine ligne = UneLigneDe(Alice);

            int id = Tickets.CreerTicket(Alice, ligne.Id, ligne.Quantite, MotifRetour.Endommage,
                EtatArticle.Endommage, SolutionSouhaitee.Remboursement, "Colis abîmé");

            Assert.True(id > 0);
        }

        [Fact]
        public void Quantite_nulle_est_refusee()   // RG06
        {
            OrderLine ligne = UneLigneDe(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Alice, ligne.Id, 0,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "Test"));
        }

        [Fact]
        public void Quantite_superieure_a_la_quantite_achetee_est_refusee()   // RG06
        {
            OrderLine ligne = UneLigneDe(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Alice, ligne.Id, ligne.Quantite + 1,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "Test"));
        }

        [Fact]
        public void Description_vide_est_refusee()
        {
            OrderLine ligne = UneLigneDe(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Alice, ligne.Id, 1,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "   "));
        }

        [Fact]
        public void Un_client_ne_peut_pas_creer_un_ticket_sur_l_article_d_un_autre()   // RG02
        {
            OrderLine ligneDeBruno = UneLigneDe(Bruno);

            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Alice, ligneDeBruno.Id, 1,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "Test"));
        }

        [Fact]
        public void Le_personnel_SAV_ne_cree_pas_de_ticket()
        {
            OrderLine ligne = UneLigneDe(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Sarah, ligne.Id, 1,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "Test"));
            Assert.Throws<RegleMetierException>(() => Tickets.CreerTicket(Karim, ligne.Id, 1,
                MotifRetour.Defectueux, EtatArticle.Ouvert, SolutionSouhaitee.Echange, "Test"));
        }

        [Fact]
        public void Un_nouveau_ticket_n_est_assigne_a_personne()
        {
            int id = CreerTicketValide(Alice);

            Assert.False(Tickets.ConsulterTicket(Sarah, id).EstAssigne);
        }

        // ------------------------------------------------------------------
        //  Consultation
        // ------------------------------------------------------------------

        [Fact]
        public void Un_client_ne_voit_que_ses_tickets()   // RG02
        {
            List<SAVTicket> ticketsAlice = Tickets.ConsulterTicketsClient(Alice);

            Assert.All(ticketsAlice, t => Assert.Equal(Alice.Id, t.IdClient));
        }

        [Fact]
        public void Un_client_ne_peut_pas_ouvrir_le_ticket_d_un_autre()   // RG02
        {
            int idTicketBruno = CreerTicketValide(Bruno);

            Assert.Throws<RegleMetierException>(() => Tickets.ConsulterTicket(Alice, idTicketBruno));
        }

        [Fact]
        public void L_administrateur_voit_les_tickets_de_tous_les_clients()   // F09
        {
            CreerTicketValide(Alice);
            CreerTicketValide(Bruno);

            List<SAVTicket> tous = Tickets.ConsulterTousLesTickets(Sarah);

            Assert.Contains(tous, t => t.IdClient == Alice.Id);
            Assert.Contains(tous, t => t.IdClient == Bruno.Id);
        }

        [Fact]
        public void Seul_l_administrateur_voit_tous_les_tickets()
        {
            Assert.Throws<RegleMetierException>(() => Tickets.ConsulterTousLesTickets(Alice));
            Assert.Throws<RegleMetierException>(() => Tickets.ConsulterTousLesTickets(Karim));
        }

        // ------------------------------------------------------------------
        //  Changement de statut (par l'agent assigné)
        // ------------------------------------------------------------------

        [Fact]
        public void Un_client_ne_peut_pas_modifier_le_statut()   // RG11
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Assert.Throws<RegleMetierException>(() => Tickets.ChangerStatut(Alice, id, StatutTicket.EnCours));
        }

        [Fact]
        public void L_agent_assigne_fait_suivre_au_ticket_le_cycle_complet()   // F12, F13
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Tickets.ChangerStatut(Karim, id, StatutTicket.EnCours);
            Tickets.Accepter(Karim, id);
            Tickets.ChangerStatut(Karim, id, StatutTicket.Resolu);
            Tickets.ChangerStatut(Karim, id, StatutTicket.Ferme);

            Assert.Equal(StatutTicket.Ferme, Tickets.ConsulterTicket(Alice, id).Statut);
        }

        [Fact]
        public void Un_ticket_refuse_peut_etre_ferme_directement()
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Tickets.ChangerStatut(Karim, id, StatutTicket.EnCours);
            Tickets.Refuser(Karim, id);
            Tickets.ChangerStatut(Karim, id, StatutTicket.Ferme);

            Assert.Equal(StatutTicket.Ferme, Tickets.ConsulterTicket(Sarah, id).Statut);
        }

        [Fact]
        public void On_ne_peut_pas_accepter_un_ticket_qui_n_est_pas_en_cours()
        {
            int id = CreerTicketAssigne(Alice, Karim);   // statut "Nouveau"

            Assert.Throws<RegleMetierException>(() => Tickets.Accepter(Karim, id));
            Assert.Equal(StatutTicket.Nouveau, Tickets.ConsulterTicket(Sarah, id).Statut);
        }
    }
}
