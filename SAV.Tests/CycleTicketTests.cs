using SAV.Metier.Modeles;

namespace SAV.Tests
{
    /// <summary>Tests du cycle de vie d'un ticket (cahier des charges, partie 7).</summary>
    public class CycleTicketTests
    {
        [Theory]
        [InlineData(StatutTicket.Nouveau, StatutTicket.EnCours)]
        [InlineData(StatutTicket.EnCours, StatutTicket.Accepte)]
        [InlineData(StatutTicket.EnCours, StatutTicket.Refuse)]
        [InlineData(StatutTicket.Accepte, StatutTicket.Resolu)]
        [InlineData(StatutTicket.Resolu, StatutTicket.Ferme)]
        [InlineData(StatutTicket.Refuse, StatutTicket.Ferme)]
        public void Transitions_prevues_sont_autorisees(StatutTicket actuel, StatutTicket nouveau)
        {
            Assert.True(CycleTicket.EstAutorisee(actuel, nouveau));
        }

        [Theory]
        [InlineData(StatutTicket.Nouveau, StatutTicket.Accepte)]   // il faut d'abord passer "En cours"
        [InlineData(StatutTicket.Nouveau, StatutTicket.Ferme)]
        [InlineData(StatutTicket.Refuse, StatutTicket.Resolu)]     // un refusé n'est pas "résolu"
        [InlineData(StatutTicket.Accepte, StatutTicket.Refuse)]
        [InlineData(StatutTicket.Ferme, StatutTicket.EnCours)]     // on ne rouvre pas un ticket fermé
        public void Transitions_non_prevues_sont_interdites(StatutTicket actuel, StatutTicket nouveau)
        {
            Assert.False(CycleTicket.EstAutorisee(actuel, nouveau));
        }

        [Fact]
        public void Un_ticket_ferme_n_a_plus_de_statut_suivant()
        {
            Assert.Empty(CycleTicket.StatutsSuivants(StatutTicket.Ferme));
        }
    }
}
