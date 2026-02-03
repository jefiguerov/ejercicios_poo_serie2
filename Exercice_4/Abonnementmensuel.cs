namespace Exercice_4;

public class Abonnementmensuel:Iabonnement
{
    public double Calculermontant()
    {
        return 50;
    }

    public void Afficherfacture()
    {
        Console.WriteLine($"suscripcion mensual: {Calculermontant()}");
    }
}