namespace EXERCICE_2;

public class Transporteroutier:Transporte
{
    public Transporteroutier(Mercancia mercancia) : base(mercancia)
    {
        
    }

    public override double preciounitario()
    {
        return 2;
    }

    public override double encombrement()
    {
        return Mercancia.Volumen;
    }
}