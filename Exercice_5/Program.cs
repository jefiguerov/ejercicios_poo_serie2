namespace Exercice_5;

class Program
{
    static void Main(string[] args)
    {
        //Crear una lista vacia de productos
        
        List<Produit> inventaire = new List<Produit>();
        
        //Agregamos varios productos 
        inventaire.Add(new Produit("Computadora",1000,5));
        inventaire.Add(new Produit("Pantalla",500,7));
        inventaire.Add(new Produit("teclado",90,4));
        inventaire.Add(new Produit("mause",45,9));

        Console.WriteLine("-----inventario actual--------");
        foreach (var produit in inventaire)
        {
            produit.Afficher();
        }
    }
}