using SAV.Metier.Modeles;

namespace SAV.Metier.Services
{
    /// <summary>Vérifications communes aux services (RG01 : utilisateur authentifié, bon rôle).</summary>
    internal static class Controles
    {
        public static void VerifierRole(User utilisateur, Role roleAttendu)
        {
            if (utilisateur == null)
            {
                throw new RegleMetierException("Vous devez être connecté.");
            }

            if (utilisateur.Role != roleAttendu)
            {
                throw new RegleMetierException("Cette action est réservée au rôle « " + Libelles.RoleUtilisateur(roleAttendu) + " ».");
            }
        }
    }
}
