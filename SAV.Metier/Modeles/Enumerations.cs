namespace SAV.Metier.Modeles
{
    // Une "énumération" (enum) est une liste fermée de valeurs possibles.
    // Le nom de chaque valeur est enregistré tel quel dans la base (ex. "EnCours").
    // Les textes affichés à l'écran ("En cours") sont dans la classe Libelles.

    /// <summary>Rôle d'un utilisateur (cahier des charges, partie 10).</summary>
    public enum Role
    {
        Client,
        EmployeSav
    }

    /// <summary>Motif de la demande SAV.</summary>
    public enum MotifRetour
    {
        Defectueux,
        Endommage,
        MauvaisArticle,
        ArticleManquant,
        Autre
    }

    /// <summary>État de l'article au moment de la demande.</summary>
    public enum EtatArticle
    {
        NonOuvert,
        Ouvert,
        Endommage
    }

    /// <summary>Solution souhaitée par le client.</summary>
    public enum SolutionSouhaitee
    {
        Echange,
        Remboursement
    }

    /// <summary>Statut d'un ticket (cycle de vie : voir CycleTicket).</summary>
    public enum StatutTicket
    {
        Nouveau,
        EnCours,
        Accepte,
        Refuse,
        Resolu,
        Ferme
    }
}
