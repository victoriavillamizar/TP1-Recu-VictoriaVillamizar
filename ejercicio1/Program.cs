using System;
using System.Collections.Generic;
using System.Threading;
/*Realizar un programa en consola que represente una simulación de vehículos circulando por una autopista de varios carriles, utilizando el símbolo > (o =) para representar cada vehículo.


El programa debe cumplir con las siguientes condiciones:

• Definir una clase Configuracion que almacene los parámetros de la simulación, como la cantidad de carriles (filas), el largo de la autopista (columnas), la velocidad base de actualización y la cantidad máxima de vehículos permitidos en simultáneo.
• Definir una clase Vehiculo que modele el comportamiento de un auto. Cada vehículo debe tener una posición dentro de la consola (carril y columna), una velocidad propia y métodos para mostrarse, borrarse y desplazarse hacia la derecha.
• Usar una lista (List<Vehiculo>) para administrar todos los vehículos activos durante la simulación.
• Implementar una lógica que controle el avance de los vehículos evitando colisiones (dos vehículos nunca deben ocupar la misma posición). Si un vehículo intenta avanzar hacia una posición ocupada por otro más lento, deberá intentar cambiar a un carril adyacente libre o esperar en su lugar hasta poder avanzar.
• Los vehículos deben circular con distintas velocidades entre sí para generar un flujo realista.
• Cuando un vehículo llegue al final de la autopista (última columna), deberá eliminarse de la simulación para permitir el ingreso de nuevos vehículos. Los nuevos vehículos deben aparecer en la primera columna de forma aleatoria (tanto en el momento de aparición como en el carril), sin superponerse con otros que estén ingresando.
• El programa debe ejecutarse en un ciclo continuo, generando una animación fluida que simule el tránsito circulando por la consola.*/

class Autopista
{
    private Configuracion config;
    private List<Vehiculo> vehiculos;
    private Random azar;

    public Autopista()
    {
        config = new Configuracion();
        vehiculos = new List<Vehiculo>();
        azar = new Random();
    }

    public void Ejecutar()
    {
        Console.CursorVisible = false;

        while (true)
        {
            // Eliminar los vehículos que llegaron al final
            for (int i = vehiculos.Count - 1; i >= 0; i--)
            {
                if (vehiculos[i].Columna >= config.Columnas)
                {
                    vehiculos.RemoveAt(i);
                }
            }

            // Actualizar los vehículos de derecha a izquierda
            for (int columna = config.Columnas - 1; columna >= 0; columna--)
            {
                for (int i = 0; i < vehiculos.Count; i++)
                {
                    if (vehiculos[i].Columna == columna)
                    {
                        ActualizarVehiculo(vehiculos[i]);
                    }
                }
            }

            GenerarVehiculo();
            DibujarAutopista();

            Thread.Sleep(config.VelocidadActualizacion);
        }
    }

    private void ActualizarVehiculo(Vehiculo v)
    {
        v.Contador++;

        if (v.Contador < v.Velocidad)
        {
            return;
        }

        v.Contador = 0;

        int siguienteColumna = v.Columna + 1;

        if (!PosicionOcupada(v.Carril, siguienteColumna))
        {
            v.Avanzar();
        }
        else
        {
            int carrilArriba = v.Carril - 1;
            int carrilAbajo = v.Carril + 1;

            if (azar.Next(0, 2) == 0)
            {
                if (!IntentarCambiarCarril(v, carrilArriba))
                {
                    IntentarCambiarCarril(v, carrilAbajo);
                }
            }
            else
            {
                if (!IntentarCambiarCarril(v, carrilAbajo))
                {
                    IntentarCambiarCarril(v, carrilArriba);
                }
            }
        }
    }

    private bool PosicionOcupada(int carril, int columna)
    {
        foreach (Vehiculo v in vehiculos)
        {
            if (v.Carril == carril && v.Columna == columna)
            {
                return true;
            }
        }

        return false;
    }

    private bool IntentarCambiarCarril(Vehiculo v, int nuevoCarril)
    {
        if (nuevoCarril < 0 || nuevoCarril >= config.Carriles)
        {
            return false;
        }

        if (PosicionOcupada(nuevoCarril, v.Columna))
        {
            return false;
        }

        if (PosicionOcupada(nuevoCarril, v.Columna + 1))
        {
            return false;
        }

        v.Carril = nuevoCarril;
        v.Avanzar();

        return true;
    }

    private void GenerarVehiculo()
    {
        if (vehiculos.Count < config.MaxVehiculos)
        {
            if (azar.Next(0, 100) < 25)
            {
                int carril = azar.Next(0, config.Carriles);

                if (!PosicionOcupada(carril, 0))
                {
                    int velocidad = azar.Next(1, 4);

                    Vehiculo nuevo = new Vehiculo(carril, 0, velocidad);

                    vehiculos.Add(nuevo);
                }
            }
        }
    }

    private void DibujarAutopista()
    {
        // Calcular la posición para centrar la autopista
        int inicio = (Console.WindowHeight - (config.Carriles + 2)) / 2;

        if (inicio < 0)
        {
            inicio = 0;
        }

        // Dibujar la línea superior
        Console.SetCursorPosition(0, inicio);
        Console.WriteLine(new string('=', config.Columnas));

        // Dibujar las tres filas de circulación
        for (int i = 0; i < config.Carriles; i++)
        {
            char[] fila = new char[config.Columnas];

            // Dejar la fila vacía
            for (int j = 0; j < config.Columnas; j++)
            {
                fila[j] = ' ';
            }

            // Colocar los vehículos en sus posiciones
            foreach (Vehiculo v in vehiculos)
            {
                if (v.Carril == i && v.Columna >= 0 &&
                    v.Columna < config.Columnas)
                {
                    fila[v.Columna] = '>';
                }
            }

            // Mostrar la fila
            Console.SetCursorPosition(0, inicio + i + 1);
            Console.Write(new string(fila));
        }

        // Dibujar la línea inferior
        Console.SetCursorPosition(0, inicio + config.Carriles + 1);
        Console.Write(new string('=', config.Columnas));
    }
}

class Vehiculo
{
    public int Carril;
    public int Columna;
    public int Velocidad;
    public int Contador;

    public Vehiculo(int carril, int columna, int velocidad)
    {
        Carril = carril;
        Columna = columna;
        Velocidad = velocidad;
        Contador = 0;
    }

    public void Avanzar()
    {
        Columna++;
    }
}

class Configuracion
{
    public int Carriles;
    public int Columnas;
    public int VelocidadActualizacion;
    public int MaxVehiculos;

    public Configuracion()
    {
        Carriles = 3;
        Columnas = 60;
        VelocidadActualizacion = 150;
        MaxVehiculos = 15;
    }
}

class Principal
{
    static void Main(string[] args)
    {
        Autopista autopista = new Autopista();

        autopista.Ejecutar();
    }
}