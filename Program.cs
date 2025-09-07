using System;
using System.Collections.Generic;

class Jugador
{
    public string Cedula { get; set; }
    public string Nombre { get; set; }

    public Jugador(string cedula, string nombre)
    {
        Cedula = cedula;
        Nombre = nombre;
    }

    public override bool Equals(object obj)
    {
        return obj is Jugador jugador && Cedula == jugador.Cedula;
    }

    public override int GetHashCode()
    {
        return Cedula.GetHashCode();
    }
}

class Equipo
{
    public string Id { get; set; }
    public string Nombre { get; set; }
    public HashSet<Jugador> Jugadores { get; set; }

    public Equipo(string id, string nombre)
    {
        Id = id;
        Nombre = nombre;
        Jugadores = new HashSet<Jugador>();
    }
}

class TorneoFutbol
{
    private Dictionary<string, Equipo> equipos;

    public TorneoFutbol()
    {
        equipos = new Dictionary<string, Equipo>();
    }

    public void AgregarEquipo()
    {
        Console.Write("Ingrese el ID del equipo: ");
        string id = Console.ReadLine();
        Console.Write("Ingrese el nombre del equipo: ");
        string nombre = Console.ReadLine();

        if (!equipos.ContainsKey(id))
        {
            equipos[id] = new Equipo(id, nombre);
            Console.WriteLine($"Equipo '{nombre}' agregado.");
        }
        else
        {
            Console.WriteLine("El equipo ya existe.");
        }
    }

    public void AgregarJugador()
    {
        Console.Write("Ingrese la cédula del jugador: ");
        string cedula = Console.ReadLine();
        Console.Write("Ingrese el nombre del jugador: ");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese el ID del equipo al que pertenece: ");
        string idEquipo = Console.ReadLine();

        if (!equipos.ContainsKey(idEquipo))
        {
            Console.WriteLine("El equipo no existe.");
            return;
        }

        Jugador jugador = new Jugador(cedula, nombre);
        if (equipos[idEquipo].Jugadores.Add(jugador))
            Console.WriteLine($"Jugador '{nombre}' agregado al equipo '{equipos[idEquipo].Nombre}'.");
        else
            Console.WriteLine("El jugador ya está registrado en ese equipo.");
    }

    public void ConsultarEquipos()
    {
        if (equipos.Count == 0)
        {
            Console.WriteLine("No hay equipos registrados.");
            return;
        }

        Console.WriteLine("\nEquipos registrados:");
        Console.WriteLine("\nID | Nombre | Jugadores \n");
        foreach (var equipo in equipos.Values)
        {
            Console.WriteLine($"{equipo.Id} | {equipo.Nombre} | {equipo.Jugadores.Count}");
        }
    }

    public void ConsultarJugadoresPorEquipo(string idEquipo)
    {
        if (!equipos.ContainsKey(idEquipo))
        {
            Console.WriteLine("Equipo no encontrado.");
            return;
        }

        Console.WriteLine($"\nJugadores del equipo '{equipos[idEquipo].Nombre}':");
        Console.WriteLine("\nCédula | Nombres \n");
        foreach (var jugador in equipos[idEquipo].Jugadores)
        {
            Console.WriteLine($" {jugador.Cedula} | {jugador.Nombre} ");
        }
    }

    public void ConsultarTodosJugadores()
    {
        HashSet<Jugador> todos = new HashSet<Jugador>();
        foreach (var equipo in equipos.Values)
            todos.UnionWith(equipo.Jugadores);

        Console.WriteLine("\nListado de jugadores del torneo:");
        Console.WriteLine("\nCédula | Nombres | Equipo \n");
        foreach (var equipo in equipos.Values)
        {
            foreach (var jugador in equipo.Jugadores)
            {
                Console.WriteLine($"{jugador.Cedula} | {jugador.Nombre} | {equipo.Nombre}");
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        TorneoFutbol torneo = new TorneoFutbol();
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n===== MENÚ TORNEO DE FÚTBOL =====");
            Console.WriteLine("1. Agregar equipo");
            Console.WriteLine("2. Agregar jugador");
            Console.WriteLine("3. Consultar equipos");
            Console.WriteLine("4. Consultar jugadores por equipo");
            Console.WriteLine("5. Consultar todos los jugadores");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    torneo.AgregarEquipo();
                    break;
                case "2":
                    torneo.AgregarJugador();
                    break;
                case "3":
                    torneo.ConsultarEquipos();
                    break;
                case "4":
                    Console.Write("Ingrese el ID del equipo: ");
                    string idEquipo = Console.ReadLine();
                    torneo.ConsultarJugadoresPorEquipo(idEquipo);
                    break;
                case "5":
                    torneo.ConsultarTodosJugadores();
                    break;
                case "0":
                    salir = true;
                    Console.WriteLine("Gracias por utilizar el programa. Adiós");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente nuevamente.");
                    break;
            }
        }
    }
}
