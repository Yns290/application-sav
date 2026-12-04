using SAV.Metier.Donnees;
using SAV.Metier.Modeles;

namespace SAV.Metier.Services
{
    /// <summary>Authentification (F01, RG01).</summary>
    public class AuthService
    {
        private readonly UserRepository utilisateurs;

        public AuthService(UserRepository utilisateurs)
        {
            this.utilisateurs = utilisateurs;
        }

        /// <summary>
        /// Retourne l'utilisateur si l'e-mail et le mot de passe sont corrects, sinon null.
        /// On ne précise pas lequel des deux est faux (bonne pratique de sécurité).
        /// </summary>
        public User Authentifier(string email, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(motDePasse))
            {
                return null;
            }

            User utilisateur = utilisateurs.FindByEmail(email.Trim());
            if (utilisateur == null)
            {
                return null;
            }

            if (!HachageMotDePasse.Verifier(motDePasse, utilisateur.MotDePasse))
            {
                return null;
            }

            return utilisateur;
        }
    }
}
