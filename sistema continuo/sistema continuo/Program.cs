using System;
using System.Threading;

enum EstadoElevador
{
    Libre,
    Ocupado
}

class Elevador
{
    private EstadoElevador estado;
    private Random rng;

    public Elevador()
    {
        estado = EstadoElevador.Libre; // estado inicial
        rng = new Random();
    }

    public void Simular()
    {
        int cantidadRepeticiones=0;
        while (cantidadRepeticiones<=5) // ciclo continuo
        {
            
            int valor = rng.Next(0, 2); // genera 0 o 1

            if (valor == 0)
                estado = EstadoElevador.Ocupado;
            else
                estado = EstadoElevador.Libre;

            Console.WriteLine($"Estado actual: {estado}");

            cantidadRepeticiones++;
        }
    }
}

class Program
{
    static void Main()
    {
        Elevador elevador = new Elevador();
        elevador.Simular();
    }
}