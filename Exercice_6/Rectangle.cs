namespace Exercice_6;

public class Rectangle:Forme, IDessinable
{
    //pripiedades especificas ddel rectangulo
    public double Largeur { get; set; }
    public double Hauteur { get; set; }
    
    //Constructor 
    public Rectangle(double largeur, double hauteur)
    {
        this.Largeur = largeur;
        this.Hauteur = hauteur;
    }
    
    //implemetamos el metodo abstracto de la clase base
    public override double CalculerSurface()
    {
        return Largeur * Hauteur;
    }
    
    //implementar el metodo de la interfaz IDessinable
    public void Dessiner()
    {
        double sur = CalculerSurface();
        Console.WriteLine($"===Rectangle Dessiner ====");
        Console.WriteLine($"Largeur: {this.Largeur}");
        Console.WriteLine($"Hauteur: {this.Hauteur}");
        Console.WriteLine($"Sur: {sur}");
    }
    
}