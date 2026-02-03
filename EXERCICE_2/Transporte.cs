namespace EXERCICE_2;

public abstract class Transporte
{
    protected Mercancia Mercancia;

    protected Transporte(Mercancia mercancia)
    {
        Mercancia = mercancia;
    }

    public abstract double preciounitario();
    public abstract double encombrement();

    public virtual double calculartarifa()
    {
        return preciounitario() * encombrement();
    }
}