using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_1
{
    // Clase para gestionar los puntos
    public class Puntos
    {
        public int Valor { get; private set; }

        public Puntos()
        {
            Valor = 0;
        }

        public void Sumar(int cantidad)
        {
            if (cantidad > 0)
            {
                Valor += cantidad;
                Console.WriteLine($"Cantidad de Puntos Actuales: {Valor}");
            }
        }

        public void Reiniciar()
        {
            Valor = 0;
            Console.WriteLine("Reinicio de Puntos.");
        }
    }

    // Clase para gestionar el movimiento en 2D
    public class Movimiento
    {
        public float Velocidad { get; set; }
        public (float x, float y) Posicion { get; private set; }

        public Movimiento(float velocidad, float xInicial = 0, float yInicial = 0)
        {
            Velocidad = velocidad;
            Posicion = (xInicial, yInicial);
        }

        public void MoverArriba(float tiempo)
        {
            Posicion = (Posicion.x, Posicion.y + Velocidad * tiempo);
            Console.WriteLine($"Moviendo arriba. Posicion Actual: ({Posicion.x}, {Posicion.y})");
        }

        public void MoverAbajo(float tiempo)
        {
            Posicion = (Posicion.x, Posicion.y - Velocidad * tiempo);
            Console.WriteLine($"Moviendo abajo. Posicion Actual: ({Posicion.x}, {Posicion.y})");
        }

        public void MoverIzquierda(float tiempo)
        {
            Posicion = (Posicion.x - Velocidad * tiempo, Posicion.y);
            Console.WriteLine($"Moviendo izquierda. Posicion Actual: ({Posicion.x}, {Posicion.y})");
        }

        public void MoverDerecha(float tiempo)
        {
            Posicion = (Posicion.x + Velocidad * tiempo, Posicion.y);
            Console.WriteLine($"Moviendo derecha. Posicion Actual: ({Posicion.x}, {Posicion.y})");
        }
    }

    // Clase para representar a un jugador
    public class Jugador
    {
        public string Codigo { get; private set; }
        public string Nombre { get; set; }
        public Puntos Puntuacion { get; private set; }

        public Jugador(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
            Puntuacion = new Puntos();
        }

        public void AgregarPuntos(int cantidad)
        {
            Puntuacion.Sumar(cantidad);
        }
    }

    // Clase para representar un personaje
    public class Personaje
    {
        public string Nombre { get; set; }
        public int Vida { get; set; }
        public Movimiento Movimiento { get; private set; }
        public Jugador Dueño { get; private set; }

        public Personaje(string nombre, int vida, float velocidad, Jugador dueño)
        {
            Nombre = nombre;
            Vida = vida;
            Movimiento = new Movimiento(velocidad);
            Dueño = dueño;
        }

        public void RecibirDaño(int daño)
        {
            Vida -= daño;
            if (Vida < 0) Vida = 0;
            Console.WriteLine($"{Nombre} recibió {daño} de daño. Vida restante: {Vida}");
            if (Vida == 0)
            {
                Console.WriteLine($"¡{Nombre} ha sido Eliminado(Exterminado)!");
            }
        }

        public void RecolectarPuntos(int cantidad)
        {
            Dueño.AgregarPuntos(cantidad);
            Console.WriteLine($"{Nombre} recolectó {cantidad} puntos para {Dueño.Nombre}.");
        }

        public void Atacar(Personaje objetivo, int daño)
        {
            if (Vida <= 0)
            {
                Console.WriteLine($"{Nombre} no puede atacar porque está Eliminado(Esterminado).");
                return;
            }
            Console.WriteLine($"{Nombre} ataca a {objetivo.Nombre} causando {daño} de daño.");
            objetivo.RecibirDaño(daño);
        }

        public void MoverArriba(float tiempo) => Movimiento.MoverArriba(tiempo);
        public void MoverAbajo(float tiempo) => Movimiento.MoverAbajo(tiempo);
        public void MoverIzquierda(float tiempo) => Movimiento.MoverIzquierda(tiempo);
        public void MoverDerecha(float tiempo) => Movimiento.MoverDerecha(tiempo);
    }

    // Clase para gestionar el juego
    public class Juego
    {
        private List<Jugador> jugadores;
        private List<Personaje> personajes;

        public Juego()
        {
            jugadores = new List<Jugador>();
            personajes = new List<Personaje>();
        }

        public void AgregarJugador(string codigo, string nombre)
        {
            jugadores.Add(new Jugador(codigo, nombre));
            Console.WriteLine($"Jugador {nombre} (Código: {codigo}) creado.");
        }

        public void AgregarPersonaje(string nombre, int vida, float velocidad, string codigoJugador)
        {
            Jugador jugador = jugadores.Find(j => j.Codigo == codigoJugador);
            if (jugador == null)
            {
                Console.WriteLine($"Error: No se encontró un jugador con código {codigoJugador}.");
                return;
            }
            personajes.Add(new Personaje(nombre, vida, velocidad, jugador));
            Console.WriteLine($"Personaje {nombre} creado para {jugador.Nombre}.");
        }

        public void ListarJugadores()
        {
            Console.WriteLine("\nLista de jugadores:");
            foreach (var jugador in jugadores)
            {
                int cantidadPersonajes = personajes.Count(p => p.Dueño.Codigo == jugador.Codigo);
                Console.WriteLine($"Código: {jugador.Codigo}, Nombre: {jugador.Nombre}, Puntos: {jugador.Puntuacion.Valor}, Personajes: {cantidadPersonajes}");
            }
        }

        public void ListarPersonajes()
        {
            Console.WriteLine("\nLista de personajes:");
            foreach (var personaje in personajes)
            {
                string estado = personaje.Vida > 0 ? "Vivo" : "Eliminado(Exterminado)";
                Console.WriteLine($"Nombre: {personaje.Nombre}, Vida: {personaje.Vida} ({estado}), Posición: ({personaje.Movimiento.Posicion.x}, {personaje.Movimiento.Posicion.y}), Dueño: {personaje.Dueño.Nombre}");
            }
        }

        public void MoverPersonaje(string nombrePersonaje, string direccion, float tiempo)
        {
            Personaje personaje = personajes.Find(p => p.Nombre == nombrePersonaje);
            if (personaje == null)
            {
                Console.WriteLine($"Error: No se encontró un personaje con nombre {nombrePersonaje}.");
                return;
            }
            if (personaje.Vida <= 0)
            {
                Console.WriteLine($"Error: {nombrePersonaje} está Eliminado(Exterminado) y no puede moverse.");
                return;
            }

            switch (direccion.ToLower())
            {
                case "arriba":
                    personaje.MoverArriba(tiempo);
                    break;
                case "abajo":
                    personaje.MoverAbajo(tiempo);
                    break;
                case "izquierda":
                    personaje.MoverIzquierda(tiempo);
                    break;
                case "derecha":
                    personaje.MoverDerecha(tiempo);
                    break;
                default:
                    Console.WriteLine("Dirección no válida. Usar: arriba, abajo, izquierda, derecha.");
                    break;
            }
        }

        public void DañarPersonaje(string nombrePersonaje, int daño)
        {
            Personaje personaje = personajes.Find(p => p.Nombre == nombrePersonaje);
            if (personaje == null)
            {
                Console.WriteLine($"Error: No se encontró un personaje con nombre {nombrePersonaje}.");
                return;
            }
            personaje.RecibirDaño(daño);
        }

        public void AtacarPersonaje(string nombreAtacante, string nombreObjetivo, int daño)
        {
            Personaje atacante = personajes.Find(p => p.Nombre == nombreAtacante);
            Personaje objetivo = personajes.Find(p => p.Nombre == nombreObjetivo);

            if (atacante == null)
            {
                Console.WriteLine($"Error: No se encontró un personaje con nombre {nombreAtacante}.");
                return;
            }
            if (objetivo == null)
            {
                Console.WriteLine($"Error: No se encontró un personaje con nombre {nombreObjetivo}.");
                return;
            }
            if (atacante == objetivo)
            {
                Console.WriteLine("Error: Un personaje no puede atacarse a sí mismo.");
                return;
            }

            atacante.Atacar(objetivo, daño);
        }

        public void RecolectarPuntosPersonaje(string nombrePersonaje, int cantidad)
        {
            Personaje personaje = personajes.Find(p => p.Nombre == nombrePersonaje);
            if (personaje == null)
            {
                Console.WriteLine($"Error: No se encontró un personaje con nombre {nombrePersonaje}.");
                return;
            }
            if (personaje.Vida <= 0)
            {
                Console.WriteLine($"Error: {nombrePersonaje} está Eliminado(Exterminado) y no puede recolectar puntos.");
                return;
            }
            personaje.RecolectarPuntos(cantidad);
        }
    }

    // Clase principal con el menú en consola
    internal class Program
    {
        static void Main(string[] args)
        {
            Juego juego = new Juego();
            bool ejecutando = true;

            while (ejecutando)
            {
                Console.Clear(); // Limpia la consola antes de mostrar el menú
                Console.WriteLine("\n=== Menú del Juego ===");
                Console.WriteLine("1. Crear jugador");
                Console.WriteLine("2. Crear personaje");
                Console.WriteLine("3. Listar jugadores");
                Console.WriteLine("4. Listar personajes");
                Console.WriteLine("5. Mover personaje");
                Console.WriteLine("6. Dañar personaje");
                Console.WriteLine("7. Recolectar puntos");
                Console.WriteLine("8. Atacar con personaje");
                Console.WriteLine("9. Salir");
                Console.Write("Elige una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Código del jugador: ");
                        string codigo = Console.ReadLine();
                        Console.Write("Nombre del jugador: ");
                        string nombre = Console.ReadLine();
                        juego.AgregarJugador(codigo, nombre);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Nombre del personaje: ");
                        string nombrePersonaje = Console.ReadLine();
                        Console.Write("Vida del personaje: ");
                        string vidaInput = Console.ReadLine();
                        int vida;
                        if (!int.TryParse(vidaInput, out vida))
                        {
                            Console.WriteLine("¡Oye, la vida tiene que ser un numero, no te pases!");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        Console.Write("Velocidad del personaje: ");
                        string velocidadInput = Console.ReadLine();
                        float velocidad;
                        if (!float.TryParse(velocidadInput, out velocidad))
                        {
                            Console.WriteLine("Error: La velocidad debe ser un número.");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        Console.Write("Código del jugador dueño: ");
                        string codigoJugador = Console.ReadLine();
                        juego.AgregarPersonaje(nombrePersonaje, vida, velocidad, codigoJugador);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "3":
                        juego.ListarJugadores();
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "4":
                        juego.ListarPersonajes();
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "5":
                        Console.Write("Nombre del personaje: ");
                        string moverPersonaje = Console.ReadLine();
                        Console.Write("Dirección (arriba, abajo, izquierda, derecha): ");
                        string direccion = Console.ReadLine();
                        Console.Write("Tiempo de movimiento: ");
                        string tiempoInput = Console.ReadLine();
                        float tiempo;
                        if (!float.TryParse(tiempoInput, out tiempo))
                        {
                            Console.WriteLine("Error: El tiempo debe ser un número.");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        juego.MoverPersonaje(moverPersonaje, direccion, tiempo);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.Write("Nombre del personaje: ");
                        string dañarPersonaje = Console.ReadLine();
                        Console.Write("Cantidad de daño: ");
                        string dañoInput = Console.ReadLine();
                        int daño;
                        if (!int.TryParse(dañoInput, out daño))
                        {
                            Console.WriteLine("Error: El daño debe ser un número.");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        juego.DañarPersonaje(dañarPersonaje, daño);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "7":
                        Console.Write("Nombre del personaje: ");
                        string puntosPersonaje = Console.ReadLine();
                        Console.Write("Puntos a recolectar: ");
                        string puntosInput = Console.ReadLine();
                        int puntos;
                        if (!int.TryParse(puntosInput, out puntos))
                        {
                            Console.WriteLine("Error: Los puntos deben ser un número.");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        juego.RecolectarPuntosPersonaje(puntosPersonaje, puntos);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "8":
                        Console.Write("Nombre del personaje atacante: ");
                        string atacante = Console.ReadLine();
                        Console.Write("Nombre del personaje objetivo: ");
                        string objetivo = Console.ReadLine();
                        Console.Write("Cantidad de daño: ");
                        string ataqueInput = Console.ReadLine();
                        int dañoAtaque;
                        if (!int.TryParse(ataqueInput, out dañoAtaque))
                        {
                            Console.WriteLine("Error: El daño debe ser un número.");
                            Console.WriteLine("\nPresiona una tecla para continuar...");
                            Console.ReadKey();
                            break;
                        }
                        juego.AtacarPersonaje(atacante, objetivo, dañoAtaque);
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "9":
                        ejecutando = false;
                        Console.WriteLine("Saliendo del juego...");
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta otra vez.");
                        Console.WriteLine("\nPresiona una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}