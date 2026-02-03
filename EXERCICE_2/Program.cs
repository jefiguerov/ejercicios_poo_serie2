namespace EXERCICE_2;

class Program
{
    static void Main(string[] args)
    {
        Mercancia mercancia = new Mercancia(50, 30);
        
        Transporte aereo = new Transporteaereo(mercancia);
        Transporte routier = new Transporteroutier(mercancia);

        Console.WriteLine("tarifa transporte aereo: "+ aereo.calculartarifa());
        Console.WriteLine("tarifa routier: "+ routier.calculartarifa());
        
        Transporteaereo aereourgencia  = new Transporteaereo(mercancia);
        Console.WriteLine("tarifa transporte aereo urgencia "+aereourgencia.calculartarifurgent());
    }
}