namespace bibliotheque_numerique;

public class Livre : Document
{
    public int NombrePages;

    public Livre(Guid ID, string t, string a, int an, int nbPages) : base(ID, t, a,  an)
    {
        NombrePages = nbPages;
    }

    public override void AfficherDetails()
    {
        Console.WriteLine($"Livre: id : {Id} - titre : {Titre} - autheur : {Autheur} - annee : {Annee} - nombre des pages : {NombrePages}");
    }
}