namespace SAV.WinForms.Outils
{
    /// <summary>
    /// Élément d'une liste déroulante (ComboBox) : une valeur + le texte affiché.
    /// Exemple : new Choix&lt;StatutTicket&gt;(StatutTicket.EnCours, "En cours").
    /// </summary>
    internal class Choix<T>
    {
        public T Valeur { get; }
        public string Texte { get; }

        public Choix(T valeur, string texte)
        {
            Valeur = valeur;
            Texte = texte;
        }

        // La ComboBox affiche ce que renvoie ToString().
        public override string ToString()
        {
            return Texte;
        }
    }
}
