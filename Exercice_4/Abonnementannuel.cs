namespace Exercice_4;

public class Abonnementannuel:Iabonnement
{
    public double Calculermontant()
    {
        return 500;
    }

    public void Afficherfacture()
    {
        Console.WriteLine($"suscripcion anual: {Calculermontant()}");
    }
}