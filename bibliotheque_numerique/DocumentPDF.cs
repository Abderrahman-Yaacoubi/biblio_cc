namespace bibliotheque_numerique;

public class DocumentPDF : Document
{
    public double TailleEnMo;

    public DocumentPDF(Guid ID, string t, string a, int an, double taille) : base(ID, t, a,  an)
    {
        TailleEnMo = taille;
    }
    
    public override void AfficherDetails()
    {
        Console.WriteLine($"DocumentPDF: id : {Id} - titre : {Titre} - autheur : {Autheur} - annee : {Annee} - Taille en Mo : {TailleEnMo}");
    }
}