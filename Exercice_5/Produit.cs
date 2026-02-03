namespace Exercice_5;

public struct Produit:Istockable
{
    //atributos
    public string Nom;
    public int Prix;
    public int Quantite;
    
    //constructor
    public Produit(string nom, int prix, int quantite)
    {
        this.Nom = nom;
        this.Prix = prix;
        this.Quantite = quantite;
    }
    
    //metodo de la interfas y otros metodos

    public void Afficher()
    {
        Console.WriteLine($"produit: {Nom}");
        Console.WriteLine($"prix: {Prix}");
        Console.WriteLine($"quantite: {Quantite}");
        Console.WriteLine("---------------------------------");
    }

    public void Ajouterstock(int quantite)
    {
        if (quantite > 0)
        {
            Quantite += quantite;
        }
    }
    
    
}