namespace SAV.Metier.Modeles
{
    /// <summary>
    /// Cycle de vie d'un ticket (cahier des charges, partie 7).
    /// Liste, pour chaque statut, les statuts vers lesquels on a le droit de passer :
    ///
    ///   Nouveau  -> En cours
    ///   En cours -> Accepté ou Refusé
    ///   Accepté  -> Résolu
    ///   Résolu   -> Fermé
    ///   Refusé   -> Fermé  (un ticket refusé est fermé sans passer par "Résolu")
    ///   Fermé    -> (plus rien)
    /// </summary>
    public static class CycleTicket
    {
        private static readonly Dictionary<StatutTicket, StatutTicket[]> transitions =
            new Dictionary<StatutTicket, StatutTicket[]>
            {
                { StatutTicket.Nouveau, new[] { StatutTicket.EnCours } },
                { StatutTicket.EnCours, new[] { StatutTicket.Accepte, StatutTicket.Refuse } },
                { StatutTicket.Accepte, new[] { StatutTicket.Resolu } },
                { StatutTicket.Resolu,  new[] { StatutTicket.Ferme } },
                { StatutTicket.Refuse,  new[] { StatutTicket.Ferme } },
                { StatutTicket.Ferme,   new StatutTicket[0] }
            };

        /// <summary>Statuts possibles après le statut actuel.</summary>
        public static StatutTicket[] StatutsSuivants(StatutTicket actuel)
        {
            return transitions[actuel];
        }

        /// <summary>Vrai si on a le droit de passer de "actuel" à "nouveau".</summary>
        public static bool EstAutorisee(StatutTicket actuel, StatutTicket nouveau)
        {
            return transitions[actuel].Contains(nouveau);
        }
    }
}
