namespace bibliotheque_numerique;

using System.Collections.Generic;

public class Bibliotheque
{
    public List<Document> Documents = new List<Document>();

    public void AjouterDocument(Document doc)
    {
        foreach (var d in Documents)
        {
            if (d.Id == doc.Id)
            {
                Console.WriteLine("Le document existe déjà !");
                return;
            }
        }

        Documents.Add(doc);
        Console.WriteLine("Document ajouté avec succès !");
    }


    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException() : base("Document non trouve") {}
        public DocumentNonTrouveException(string message) : base(message) {}
    }
    public void SupprimerDocument(Guid id)
    {
        bool trouve = false;
        for (int i = 0; i < Documents.Count; i++)
        {
            if (Documents[i].Id == id) 
            {
                Documents.RemoveAt(i);
                trouve = true;
                Console.WriteLine("Document a ete supprimer");
                return;
            }
        }
        if(trouve == false)
        {
            throw new DocumentNonTrouveException("Document introuvable!");
        }
    }

    public void Rechercher(string motCle)
    {
        bool trouve = false;

        foreach (var doc in Documents)
        {
            if (doc.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                doc.Autheur.Contains(motCle, StringComparison.OrdinalIgnoreCase))
            {
               doc.AfficherDetails();
                trouve = true;
            }
        }

        if (!trouve)
            Console.WriteLine("Aucun document trouvé.");
    }
    public void AfficherTous()
    {
        if (Documents.Count == 0)
        {
            Console.WriteLine("Le document est vide");
        }
        else
        {
            for (int i = 0; i < Documents.Count; i++)
            {
                Documents[i].AfficherDetails();
            }
        }
    }

    public void Sauvegarder(string cheminFichier)
    {
        using (FileStream fs = new FileStream(cheminFichier, FileMode.Append, FileAccess.Write))
        using (StreamWriter writer = new StreamWriter(fs))
        {
            foreach(Document doc in Documents)
            {
                if (doc is Livre livre)
                {
                    writer.WriteLine($"Livre;{livre.Id};{livre.Titre};{livre.Autheur};{livre.Annee};{livre.NombrePages}");
                }
                else if (doc is Magazine magazine)
                {
                    writer.WriteLine($"Magazine;{magazine.Id};{magazine.Titre};{magazine.Autheur};{magazine.Annee};{magazine.Numero}");
                }
                else if (doc is DocumentPDF docPDF)
                {
                    writer.WriteLine($"DocumentPDF;{docPDF.Id};{docPDF.Titre};{docPDF.Autheur};{docPDF.Annee};{docPDF.TailleEnMo}");
                }
            }
        }
    }

    public void Charger(string cheminFichier)
    {
        if (!File.Exists(cheminFichier))
            throw new FileNotFoundException($"Fichier introuvable: {cheminFichier}");

        using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
        using (StreamReader reader = new StreamReader(fs))
        {
            while (!reader.EndOfStream)
            {
                string ligne = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(ligne))
                    continue;

                string[] champs = ligne.Split(";");
                if (champs.Length != 6)
                    throw new FormatException($"Ligne incorrecte: {ligne}");

                string typeDoc = champs[0];
                Guid id = new Guid(champs[1]);
                string titre = champs[2];
                string auteur = champs[3];

                if (!int.TryParse(champs[4], out int annee))
                    throw new FormatException($"Année invalide: {champs[4]}");

                if (typeDoc == "Livre")
                {
                    if (!int.TryParse(champs[5], out int nbPages))
                        throw new FormatException($"Nombre de pages invalide: {champs[5]}");
                    Livre l = new Livre(id, titre, auteur, annee, nbPages);
                    Documents.Add(l);
                }
                else if (typeDoc == "Magazine")
                {
                    if (!int.TryParse(champs[5], out int num))
                        throw new FormatException($"Numéro invalide: {champs[5]}");
                    Magazine m = new Magazine(id, titre, auteur, annee, num);
                    Documents.Add(m);
                }
                else if (typeDoc == "DocumentPDF")
                {
                    if (!int.TryParse(champs[5], out int taille))
                        throw new FormatException($"Taille invalide: {champs[5]}");
                    DocumentPDF d = new DocumentPDF(id, titre, auteur, annee, taille);
                    Documents.Add(d);
                }
                else
                {
                    throw new ArgumentException($"Type de document inconnu: {typeDoc}");
                }
            }
        }
    }

    
}