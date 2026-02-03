namespace EXERCICE_2;

public class Transporteaereo:Transporte, Itranporturgencia
{
    public Transporteaereo(Mercancia mercancia) : base(mercancia)
    {
        
    }

    public override double preciounitario()
    {
        return 10;
    }

    public override double encombrement()
    {
        return Mercancia.Peso;
    }

    public double calculartarifurgent()
    {
        return calculartarifa() * 2;
    }
}