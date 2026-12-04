using SAV.Metier.Modeles;
using SAV.Metier.Services;

namespace SAV.Tests
{
    /// <summary>Tests de la consultation des commandes (F02, F03, RG02).</summary>
    public class CommandeServiceTests : BaseDeTest
    {
        [Fact]
        public void Un_client_ne_voit_que_ses_commandes()
        {
            List<Order> commandesAlice = Commandes.ConsulterCommandes(Alice);
            List<Order> commandesBruno = Commandes.ConsulterCommandes(Bruno);

            Assert.Equal(2, commandesAlice.Count);
            Assert.Single(commandesBruno);
            Assert.All(commandesAlice, c => Assert.Equal(Alice.Id, c.IdUtilisateur));
        }

        [Fact]
        public void Une_commande_contient_ses_articles_avec_le_produit()
        {
            Order commande = Commandes.ConsulterCommandes(Alice)[0];
            List<OrderLine> lignes = Commandes.ConsulterLignes(Alice, commande.Id);

            Assert.NotEmpty(lignes);
            Assert.All(lignes, l => Assert.False(string.IsNullOrEmpty(l.Produit.Nom)));
        }

        [Fact]
        public void Un_client_ne_peut_pas_ouvrir_la_commande_d_un_autre()
        {
            Order commandeDeBruno = Commandes.ConsulterCommandes(Bruno)[0];

            Assert.Throws<RegleMetierException>(() => Commandes.ConsulterCommande(Alice, commandeDeBruno.Id));
        }

        [Fact]
        public void Un_employe_n_utilise_pas_l_ecran_des_commandes_client()
        {
            Assert.Throws<RegleMetierException>(() => Commandes.ConsulterCommandes(Sarah));
        }
    }
}
