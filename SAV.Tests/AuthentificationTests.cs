using SAV.Metier.Donnees;
using SAV.Metier.Modeles;
using SAV.Metier.Services;

namespace SAV.Tests
{
    /// <summary>Tests de la connexion (F01) et du hachage des mots de passe.</summary>
    public class AuthentificationTests : BaseDeTest
    {
        [Fact]
        public void Le_mot_de_passe_n_est_pas_stocke_en_clair()
        {
            Assert.NotEqual(DonneesDemo.MotDePasseClient, Alice.MotDePasse);
            Assert.DoesNotContain(DonneesDemo.MotDePasseClient, Alice.MotDePasse);
        }

        [Fact]
        public void Deux_hachages_du_meme_mot_de_passe_sont_differents_grace_au_sel()
        {
            string hachage1 = HachageMotDePasse.Hacher("secret");
            string hachage2 = HachageMotDePasse.Hacher("secret");

            Assert.NotEqual(hachage1, hachage2);
            Assert.True(HachageMotDePasse.Verifier("secret", hachage1));
            Assert.True(HachageMotDePasse.Verifier("secret", hachage2));
        }

        [Fact]
        public void Connexion_reussie_avec_le_bon_mot_de_passe()
        {
            User utilisateur = Auth.Authentifier(DonneesDemo.EmailSarah, DonneesDemo.MotDePasseEmploye);

            Assert.NotNull(utilisateur);
            Assert.Equal(Role.Administrateur, utilisateur.Role);
        }

        [Fact]
        public void Un_agent_se_connecte_avec_son_role_et_sa_specialite()
        {
            User utilisateur = Auth.Authentifier(DonneesDemo.EmailKarim, DonneesDemo.MotDePasseEmploye);

            Assert.NotNull(utilisateur);
            Assert.Equal(Role.AgentSav, utilisateur.Role);
            Assert.False(string.IsNullOrEmpty(utilisateur.Specialite));
        }

        [Fact]
        public void Connexion_ignore_les_majuscules_et_espaces_de_l_email()
        {
            User utilisateur = Auth.Authentifier("  ALICE.Martin@demo.fr ", DonneesDemo.MotDePasseClient);

            Assert.NotNull(utilisateur);
            Assert.Equal(Alice.Id, utilisateur.Id);
        }

        [Theory]
        [InlineData(DonneesDemo.EmailAlice, "mauvais")]
        [InlineData("inconnu@demo.fr", DonneesDemo.MotDePasseClient)]
        [InlineData("", "")]
        public void Connexion_refusee_si_identifiants_incorrects(string email, string motDePasse)
        {
            Assert.Null(Auth.Authentifier(email, motDePasse));
        }
    }
}
