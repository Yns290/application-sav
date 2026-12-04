using System.Security.Cryptography;

namespace SAV.Metier.Services
{
    /// <summary>
    /// Hachage des mots de passe (contrainte : "jamais stockés en clair").
    ///
    /// Principe : on ne stocke pas le mot de passe, mais une "empreinte" calculée avec
    /// l'algorithme PBKDF2 (SHA-256, 100 000 tours). On ne peut pas retrouver le mot de
    /// passe à partir de l'empreinte. À la connexion, on recalcule l'empreinte du mot de
    /// passe saisi et on compare.
    ///
    /// Un "sel" aléatoire est ajouté : deux utilisateurs ayant le même mot de passe
    /// n'auront pas la même empreinte.
    ///
    /// Format stocké en base : "iterations.sel.empreinte" (sel et empreinte en Base64).
    /// </summary>
    public static class HachageMotDePasse
    {
        private const int Iterations = 100000;
        private const int TailleSel = 16;        // octets
        private const int TailleEmpreinte = 32;  // octets

        public static string Hacher(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(TailleSel);
            byte[] empreinte = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleEmpreinte);

            return Iterations + "." + Convert.ToBase64String(sel) + "." + Convert.ToBase64String(empreinte);
        }

        public static bool Verifier(string motDePasse, string valeurStockee)
        {
            if (string.IsNullOrEmpty(motDePasse) || string.IsNullOrEmpty(valeurStockee))
            {
                return false;
            }

            string[] parties = valeurStockee.Split('.');
            if (parties.Length != 3)
            {
                return false;
            }

            int iterations = int.Parse(parties[0]);
            byte[] sel = Convert.FromBase64String(parties[1]);
            byte[] empreinteAttendue = Convert.FromBase64String(parties[2]);

            byte[] empreinteCalculee = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, iterations, HashAlgorithmName.SHA256, empreinteAttendue.Length);

            // Comparaison en temps constant (bonne pratique de sécurité).
            return CryptographicOperations.FixedTimeEquals(empreinteCalculee, empreinteAttendue);
        }
    }
}
