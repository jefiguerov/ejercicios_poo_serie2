namespace exercis_1;

class Program
{
    static void Main(string[] args)
    {
        //crear dos puntos y mostrar sus coordenas
        Point p1 = new Point(3,4);
        Point p2 = new Point(7,1);

        Console.WriteLine("punto 1");
        p1.mostrar();

        Console.WriteLine("punto 2");
        p2.mostrar();
        
        //calcular y mostrar la distacia entre los dos puntos 
        double dist = p1.Distance(p2);
        Console.WriteLine($"Distancia entre p1 y p2: {dist}");
        
        //Desplazar un punto y mostrar nuevas coordenadas
        p1.Desplazar(2,-3);
        Console.WriteLine("punto 1 despues de moverlo");
        p1.mostrar();
    }
}