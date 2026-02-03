namespace Exercice_6;

public class Cercle:Forme, IDessinable
{
    //propiedades del circle
    public double Rayon { get; set; }
    
    //constructor
    public Cercle(double rayon)
    {
        this.Rayon = rayon;
    }
    
    //implementar el metodo abstracto 
    public override double CalculerSurface()
    {
        return Math.PI * Math.Pow(Rayon, 2);
    }
    
    //implementar el metodo de la interfaz
    public void Dessiner()
    {
        double sur = CalculerSurface();
        Console.WriteLine($"======Cercle=========");
        Console.WriteLine($"Rayon: {Rayon}");
        Console.WriteLine($"Sur: {sur}");
    }
}