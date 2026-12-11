namespace SAV.Metier.Modeles
{
    // Une "énumération" (enum) est une liste fermée de valeurs possibles.
    // Le nom de chaque valeur est enregistré tel quel dans la base (ex. "EnCours").
    // Les textes affichés à l'écran ("En cours") sont dans la classe Libelles.

    /// <summary>
    /// Rôle d'un utilisateur.
    ///  - Client         : crée des tickets sur ses articles et suit leur traitement ;
    ///  - Administrateur : voit tous les tickets et les assigne aux agents ;
    ///  - AgentSav       : traite les tickets qui lui sont assignés (change leur statut).
    /// </summary>
    public enum Role
    {
        Client,
        Administrateur,
        AgentSav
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
