namespace SAV.Metier.Services
{
    /// <summary>
    /// Erreur levée quand une règle de gestion n'est pas respectée
    /// (ex. quantité trop grande, accès à la commande d'un autre client...).
    /// Le message est rédigé pour être affiché tel quel à l'utilisateur.
    /// </summary>
    public class RegleMetierException : Exception
    {
        public RegleMetierException(string message) : base(message)
        {
        }
    }
}
