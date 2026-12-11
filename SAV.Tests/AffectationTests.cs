using SAV.Metier.Donnees;
using SAV.Metier.Modeles;
using SAV.Metier.Services;

namespace SAV.Tests
{
    /// <summary>
    /// Tests de la V1.1 : l'administrateur assigne les tickets aux agents,
    /// et seul l'agent assigné traite le ticket (RG11, RG13, RG14, RG15).
    /// </summary>
    public class AffectationTests : BaseDeTest
    {
        // ------------------------------------------------------------------
        //  Assignation par l'administrateur (RG13, RG14)
        // ------------------------------------------------------------------

        [Fact]
        public void L_administrateur_assigne_un_ticket_a_un_agent()
        {
            int id = CreerTicketValide(Alice);

            Tickets.AssignerTicket(Sarah, id, Karim.Id);

            SAVTicket ticket = Tickets.ConsulterTicket(Sarah, id);
            Assert.Equal(Karim.Id, ticket.IdAgent);
            Assert.Equal(Karim.NomComplet, ticket.NomAgent);
        }

        [Fact]
        public void L_assignation_ne_change_pas_le_statut()
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Assert.Equal(StatutTicket.Nouveau, Tickets.ConsulterTicket(Sarah, id).Statut);
        }

        [Fact]
        public void La_liste_des_agents_ne_contient_que_des_agents()
        {
            List<User> agents = Tickets.ListerAgents(Sarah);

            Assert.Equal(DonneesDemo.NombreAgents, agents.Count);   // Karim, Julie, Thomas, Inès
            Assert.All(agents, a => Assert.Equal(Role.AgentSav, a.Role));
        }

        [Fact]
        public void Seul_l_administrateur_peut_assigner()   // RG13
        {
            int id = CreerTicketValide(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.AssignerTicket(Alice, id, Karim.Id));
            Assert.Throws<RegleMetierException>(() => Tickets.AssignerTicket(Karim, id, Karim.Id));
        }

        [Fact]
        public void On_ne_peut_assigner_qu_a_un_agent()   // RG13
        {
            int id = CreerTicketValide(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.AssignerTicket(Sarah, id, Alice.Id));
            Assert.Throws<RegleMetierException>(() => Tickets.AssignerTicket(Sarah, id, Sarah.Id));
        }

        [Fact]
        public void L_administrateur_peut_reassigner_a_un_autre_agent()   // RG14
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Tickets.AssignerTicket(Sarah, id, Julie.Id);

            // Désormais c'est Julie qui traite le ticket, et plus Karim.
            Tickets.ChangerStatut(Julie, id, StatutTicket.EnCours);
            Assert.Throws<RegleMetierException>(() => Tickets.ChangerStatut(Karim, id, StatutTicket.Ferme));
        }

        [Fact]
        public void Un_ticket_ferme_ne_peut_plus_etre_reassigne()   // RG14
        {
            int id = CreerTicketAssigne(Alice, Karim);
            Tickets.ChangerStatut(Karim, id, StatutTicket.EnCours);
            Tickets.Refuser(Karim, id);
            Tickets.ChangerStatut(Karim, id, StatutTicket.Ferme);

            Assert.Throws<RegleMetierException>(() => Tickets.AssignerTicket(Sarah, id, Julie.Id));
        }

        // ------------------------------------------------------------------
        //  Traitement par l'agent assigné (RG11, RG15)
        // ------------------------------------------------------------------

        [Fact]
        public void L_administrateur_ne_change_pas_le_statut()   // RG11
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Assert.Throws<RegleMetierException>(() => Tickets.ChangerStatut(Sarah, id, StatutTicket.EnCours));
        }

        [Fact]
        public void Un_agent_ne_peut_pas_traiter_le_ticket_d_un_autre_agent()   // RG11
        {
            int id = CreerTicketAssigne(Alice, Karim);

            Assert.Throws<RegleMetierException>(() => Tickets.ChangerStatut(Julie, id, StatutTicket.EnCours));
        }

        [Fact]
        public void Un_agent_ne_peut_pas_traiter_un_ticket_non_assigne()   // RG11
        {
            int id = CreerTicketValide(Alice);

            Assert.Throws<RegleMetierException>(() => Tickets.ChangerStatut(Karim, id, StatutTicket.EnCours));
        }

        [Fact]
        public void Un_agent_ne_voit_que_ses_tickets()   // RG15
        {
            CreerTicketAssigne(Alice, Karim);
            CreerTicketAssigne(Bruno, Julie);

            List<SAVTicket> ticketsKarim = Tickets.ConsulterTicketsAgent(Karim);

            Assert.NotEmpty(ticketsKarim);
            Assert.All(ticketsKarim, t => Assert.Equal(Karim.Id, t.IdAgent));
        }

        [Fact]
        public void Le_client_voit_le_nom_et_le_service_de_l_agent()
        {
            int id = CreerTicketAssigne(Alice, Julie);

            SAVTicket ticket = Tickets.ConsulterTicket(Alice, id);

            Assert.Equal("Julie Moreau", ticket.NomAgent);
            Assert.Equal("Livraison et colis", ticket.SpecialiteAgent);
        }

        [Fact]
        public void Un_ticket_non_assigne_n_a_ni_agent_ni_service()
        {
            int id = CreerTicketValide(Alice);

            SAVTicket ticket = Tickets.ConsulterTicket(Alice, id);

            Assert.False(ticket.EstAssigne);
            Assert.Null(ticket.NomAgent);
            Assert.Null(ticket.SpecialiteAgent);
        }

        [Fact]
        public void Un_agent_ne_peut_pas_ouvrir_le_ticket_d_un_autre_agent()   // RG15
        {
            int id = CreerTicketAssigne(Alice, Julie);

            Assert.Throws<RegleMetierException>(() => Tickets.ConsulterTicket(Karim, id));
        }
    }
}
