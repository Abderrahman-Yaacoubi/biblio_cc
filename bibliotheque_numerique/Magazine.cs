namespace bibliotheque_numerique;

public class Magazine : Document
{
    public int Numero;

    public Magazine(Guid ID, string t, string a, int an, int numero) : base(ID, t, a,  an)
    {
        Numero = numero;
    }
    
    public override void AfficherDetails()
    {
        Console.WriteLine($"Magazine: id : {Id} - titre : {Titre} - autheur : {Autheur} - annee : {Annee} - numero : {Numero}");
    }
}