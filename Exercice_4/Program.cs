namespace Exercice_4;

class Program
{
    static void Main(string[] args)
    {
        //crear una suscripcion mensual
        Abonnementmensuel mensual = new Abonnementmensuel();
        
        //calcular y mostrar el monto
        Console.WriteLine("Detalles de la suscripcion mensual:");
        Console.WriteLine($"monto calculado: {mensual.Calculermontant()}");
        mensual.Afficherfacture();
        Console.WriteLine();
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine();
        Abonnementannuel anual = new Abonnementannuel();
        Console.WriteLine("Detalles de la suscripcion mensual:");
        Console.WriteLine($"monto calculado: {anual.Calculermontant()} ");
        anual.Afficherfacture();
        
    }
}