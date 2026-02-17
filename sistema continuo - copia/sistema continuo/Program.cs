using System;

enum EstadoElevador
{
    Libre,       // Estado cuando el elevador está disponible
    Ocupado,     // Estado cuando el elevador está lleno
    ErrorSensor  // Estado cuando el sensor falla y marca mal
}

class Elevador
{
    private EstadoElevador estado; // Variable que guarda el estado actual del elevador
    private Random rng;            // Generador de números aleatorios

    public Elevador()
    {
        estado = EstadoElevador.Libre; // Inicialmente el elevador está libre
        rng = new Random();            // Inicializo el generador aleatorio
    }

    public void Simular(int repeticiones)
    {
        // Repetir la simulación la cantidad de veces indicada
        for (int i = 1; i <= repeticiones; i++)
        {
            // Genero un número aleatorio entre 0 y 9
            int valor = rng.Next(0, 10);

            // Decido el estado según el número aleatorio
            if (valor < 4) // 40% de probabilidad
                estado = EstadoElevador.Ocupado; // El elevador se llena
            else if (valor < 8) // 40% de probabilidad
                estado = EstadoElevador.Libre;   // El elevador está libre
            else // 20% de probabilidad
                estado = EstadoElevador.ErrorSensor; // El sensor falla

            // Imprimo el resultado de esta iteración
            Console.WriteLine($"Iteración {i}: Estado actual -> {estado}");
        }
    }
}

class Program
{
    static void Main()
    {
        Elevador elevador = new Elevador(); // Creo un objeto elevador
        elevador.Simular(5);                // Simulo 5 repeticiones
    }
}