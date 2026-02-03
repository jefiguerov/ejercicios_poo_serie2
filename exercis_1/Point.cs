namespace exercis_1;

public struct Point
{
    //atribut
    private int X;
    private int Y;
    
    //Constructeur
    public Point(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }
    
    //methode
    //metodo para calcular la distacio entre dos puntps
    public double Distance(Point other)
    {
        int diferenciaX = other.X - this.X;
        int diferenciaY = other.Y - this.Y;
        
        return Math.Sqrt(Math.Pow(diferenciaX, 2) + Math.Pow(diferenciaY, 2));
    }
    
    //metodo para desplazar el punto
    public void Desplazar(int deltaX, int deltaY)
    {
        X += deltaX;
        Y += deltaY;
    }
    
    //metodo mostrar coordenadas
    public void mostrar()
    {
        Console.WriteLine($"X: {this.X}, Y: {this.Y}");
    }
    
    
    
}