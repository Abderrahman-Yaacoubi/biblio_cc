using bibliotheque_numerique;

class Program
{
    static void Main(string[] args)
    {
        Bibliotheque biblio = new Bibliotheque();
        int choix;

        do
        {
            Console.WriteLine("\n===== MENU BIBLIOTHÈQUE =====");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.Write("Votre choix : ");

            if (!int.TryParse(Console.ReadLine(), out choix))
            {
                Console.WriteLine("Veuillez entrer un nombre !");
                continue;
            }

            switch (choix)
            {
                case 1:
                    AjouterMenu(biblio);
                    break;

                case 2:
                    biblio.AfficherTous();
                    break;

                case 3:
                    Console.Write("Mot clé : ");
                    string motCle = Console.ReadLine();
                    biblio.Rechercher(motCle);
                    break;

                case 4:
                    Console.WriteLine("\n--- Liste des documents ---");
                    foreach (var doc in biblio.Documents)
                    {
                        Console.WriteLine($"{doc.Id} | {doc.Titre} | {doc.Autheur} | {doc.Annee}");
                    }

                    Console.WriteLine("----------------------------");
                    Console.Write("Entrez l'ID du document à supprimer : ");
                    
                    string saisieId = Console.ReadLine();

                    if (Guid.TryParse(saisieId, out Guid idToDelete))
                    {
                        try
                        {
                            biblio.SupprimerDocument(idToDelete);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Format d'ID invalide !");
                    }
                    break;


                case 5:
                    Console.Write("Chemin du fichier : ");
                    string fichierSave = Console.ReadLine();
                    biblio.Sauvegarder(fichierSave);
                    Console.WriteLine("Sauvegarde terminée !");
                    break;

                case 6:
                    Console.Write("Chemin du fichier : ");
                    string fichierLoad = Console.ReadLine();
                    try
                    {
                        biblio.Charger(fichierLoad);
                        Console.WriteLine("Chargement terminé !");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 7:
                    Console.WriteLine("Au revoir !");
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }

        } while (choix != 7);
    }
    
    static void AjouterMenu(Bibliotheque biblio)
    {
        Console.WriteLine("\n--- Ajouter un document ---");
        Console.WriteLine("1. Livre");
        Console.WriteLine("2. Magazine");
        Console.WriteLine("3. Document PDF");
        Console.Write("Votre choix : ");

        int type;
        if (!int.TryParse(Console.ReadLine(), out type))
        {
            Console.WriteLine("Choix invalide.");
            return;
        }

        Console.Write("Titre : ");
        string titre = Console.ReadLine();
        Console.Write("Auteur : ");
        string auteur = Console.ReadLine();
        Console.Write("Année : ");
        int annee = int.Parse(Console.ReadLine());

        Guid id = Guid.NewGuid();

        if (type == 1)
        {
            Console.Write("Nombre de pages : ");
            int pages = int.Parse(Console.ReadLine());
            biblio.AjouterDocument(new Livre(id, titre, auteur, annee, pages));
        }
        else if (type == 2)
        {
            Console.Write("Numéro : ");
            int numero = int.Parse(Console.ReadLine());
            biblio.AjouterDocument(new Magazine(id, titre, auteur, annee, numero));
        }
        else if (type == 3)
        {
            Console.Write("Taille en Mo : ");
            int taille = int.Parse(Console.ReadLine());
            biblio.AjouterDocument(new DocumentPDF(id, titre, auteur, annee, taille));
        }
        else
        {
            Console.WriteLine("Type invalide.");
        }
    }
}
