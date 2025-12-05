namespace bibliotheque_numerique;

public abstract class Document
{
    public Guid Id = new Guid();
    public string Titre;
    public string Autheur;
    public int Annee;

    public Document(Guid id, string titre, string autheur, int annee)
    {
        Id = id;
        Titre = titre;
        Autheur = autheur;
        Annee = annee;
    }

    public abstract void AfficherDetails();
}