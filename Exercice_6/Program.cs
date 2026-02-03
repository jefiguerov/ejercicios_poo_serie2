namespace Exercice_6;

class Program
{
    static void Main(string[] args)
    {
        Rectangle monrectangle = new Rectangle(5, 3);
        Cercle moncercle = new Cercle(5);

        Console.WriteLine("===calcular des surface=======");
        Console.WriteLine($"surface du rectangle: {monrectangle.CalculerSurface()}");
        Console.WriteLine($"surface du cercle: {moncercle.CalculerSurface()}");
        Console.WriteLine();
        Console.WriteLine("=====Dessin des formes======");
        monrectangle.Dessiner();
        moncercle.Dessiner();
    }
}