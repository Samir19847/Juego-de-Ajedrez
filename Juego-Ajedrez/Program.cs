using System.Runtime.CompilerServices;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Design;

namespace Juego_Ajedrez
{
    internal class Program
    {
        static string Password = "E$quizo1984";
        static string Usuario = "Koalas";
        static string UsuarioUsado = "";
        static string UserPassword = "";
        static int intentos = 3;
        static bool login = false;
        static List<(string nombre, int puntaje)> ranking = new List<(string, int)>();
        public class Jugador
        {
            public string nombre { get; set; }
            public string equipo { get; set; }
            public int puntaje { get; private set; }
            public ConsoleColor color { get; set; }
            public Jugador(string nombre1, string equipo1, ConsoleColor color1)
            {
                this.nombre = nombre1;
                puntaje = 0;
                this.equipo = equipo1;
                this.color = color1;
            }

            public void SumarPuntos(int puntos)
            {
                puntaje += puntos;
            }
        }
        public abstract class Pieza
        {
            public string Equipo { get; set; }
            public string Simbolo { get; set; }
            public Pieza(string equipo) => Equipo = equipo;
            public abstract bool MovimientoValido(int fO, int cO, int FD, int CD, Pieza[,] tablero);
        }
        public class Rey : Pieza
        {
            public Rey(string equipo) : base(equipo) => Simbolo = equipo == "J1" ? "R1" : "R2";

            public override bool MovimientoValido(int fO, int cO, int fD, int cD, Pieza[,] tablero)
            {
                return Math.Abs(fD - fO) <= 1 && Math.Abs(cD - cO) <= 1;
            }
        }

        public class Torre : Pieza
        {
            public Torre(string equipo) : base(equipo) => Simbolo = equipo == "J1" ? "T1" : "T2";

            public override bool MovimientoValido(int fO, int cO, int fD, int cD, Pieza[,] tablero)
            {
                if (fO != fD && cO != cD) return false;
                if (fO == fD)
                {
                    int paso = cO < cD ? 1 : -1;
                    for (int c = cO + paso; c != cD; c += paso)
                        if (tablero[fO, c] != null) return false;
                }
                else
                {
                    int paso = fO < fD ? 1 : -1;
                    for (int f = fO + paso; f != fD; f += paso)
                        if (tablero[f, cO] != null) return false;
                }
                return true;
            }
        }
        public class Soldado : Pieza
        {
            public Soldado(string equipo) : base(equipo) => Simbolo = equipo == "J1" ? "S1" : "S2";

            public override bool MovimientoValido(int fO, int cO, int fD, int cD, Pieza[,] tablero)
            {
                int dir = Equipo == "J1" ? 1 : -1;
                if (cD == cO && fD == fO + dir && tablero[fD, cD] == null) return true;
                if (Math.Abs(cD - cO) == 1 && fD == fO + dir && tablero[fD, cD] != null) return true;
                return false;
            }
        }

        public class Tablero
        {
            private Pieza[,] casillas = new Pieza[8, 8];

            public Tablero()
            {
                casillas[0, 4] = new Rey("J1");
                casillas[0, 0] = new Torre("J1"); casillas[0, 7] = new Torre("J1");
                casillas[1, 2] = new Soldado("J1"); casillas[1, 3] = new Soldado("J1");
                casillas[1, 4] = new Soldado("J1"); casillas[1, 5] = new Soldado("J1");

                casillas[7, 4] = new Rey("J2");
                casillas[7, 0] = new Torre("J2"); casillas[7, 7] = new Torre("J2");
                casillas[6, 2] = new Soldado("J2"); casillas[6, 3] = new Soldado("J2");
                casillas[6, 4] = new Soldado("J2"); casillas[6, 5] = new Soldado("J2");
            }

            public void DibujarTablero(Jugador j1, Jugador j2)
            {
                Console.WriteLine("    0  1  2  3  4  5  6  7");
                Console.WriteLine("  -------------------------");
                for (int i = 0; i < 8; i++)
                {
                    Console.Write(i + " | ");
                    for (int z = 0; z < 8; z++)
                    {
                        if (casillas[i, z] == null)
                        {
                            Console.Write(".  ");
                        }
                        else
                        {
                            Console.ForegroundColor = casillas[i, z].Equipo == "J1" ? j1.color : j2.color;
                            Console.Write(casillas[i, z].Simbolo + " ");
                            Console.ResetColor();
                        }
                    }
                    Console.WriteLine();
                }
            }

            public bool Mover(int fO, int cO, int fD, int cD, Jugador actual)
            {
                if (fO < 0 || fO > 7 || cO < 0 || cO > 7 || fD < 0 || fD > 7 || cD < 0 || cD > 7)
                    return false;

                Pieza po = casillas[fO, cO];
                if (po == null || po.Equipo != actual.equipo) return false;
                if (casillas[fD, cD] != null && casillas[fD, cD].Equipo == actual.equipo) return false;

                if (po.MovimientoValido(fO, cO, fD, cD, casillas))
                {
                    if (casillas[fD, cD] != null)
                    {
                        int puntos = 10;
                        if (casillas[fD, cD] is Rey) puntos += 50;
                        actual.SumarPuntos(puntos);
                    }
                    casillas[fD, cD] = po;
                    casillas[fO, cO] = null;
                    return true;
                }
                return false;
            }

            public bool ReyCapturado(string Enemigo)
            {
                for (int i = 0; i < 8; i++)
                    for (int z = 0; z < 8; z++)
                        if (casillas[i, z] is Rey && casillas[i, z].Equipo == Enemigo)
                            return false;
                return true;
            }

            public int PiezasFaltantes(string equipo)
            {
                int contador = 0;
                for (int i = 0; i < 8; i++)
                    for (int z = 0; z < 8; z++)
                        if (casillas[i, z] != null && casillas[i, z].Equipo == equipo)
                            contador++;
                return contador;
            }
        }
        static void Main(string[] args)
        {
            void TClear() { Console.ReadKey(); Console.Clear(); }

            void MClear()
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("Presione cualquier tecla para continuar: ");
                Console.ReadKey();
                Console.ResetColor();
                Console.Clear();
            }

            string LeerContra()
            {
                StringBuilder sb = new StringBuilder();
                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Enter) break;
                    if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        sb.Append(key.KeyChar);
                        Console.Write("*");
                    }
                }
                return sb.ToString();
            }

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-                 SISTEMA DE ACCESO                 -_-");
                Console.WriteLine("-_-                 Juego de Ajedrez                  -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.Write($"Por favor, ingrese el usuario, intento {intentos}: ");
                UsuarioUsado = Console.ReadLine();
                Console.WriteLine();
                Console.Write($"Por favor, ingrese la contraseña, intento {intentos}: ");
                UserPassword = LeerContra();
                Console.WriteLine();
                Console.WriteLine();

                if (UsuarioUsado == Usuario && UserPassword == Password)
                {
                    login = true;
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                    Console.WriteLine("-_-                  DATOS INCORRECTOS                -_-");
                    Console.WriteLine($"-_-            Te quedan {3 - i - 1} de 3 intentos              -_-");
                    Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                    Console.WriteLine();
                    Console.Write("Presione cualquier letra para continuar: ");
                    intentos--;
                    TClear();
                    Console.ResetColor();
                }
            }
            Console.Clear();
            if (login)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-                   DATOS CORRECTOS                 -_-");
                Console.WriteLine("-_-  El usuario y contraseña ingresados son correctos -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.ResetColor();
                MClear();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Intentos acabados. Acceso denegado.\nIngrese cualquier letra para salir del programa: ");
                Console.ReadKey();
                Console.ResetColor();
                return;
            }
            int opcion = 0;
            bool validacion = true;
            do
            {
                Console.Clear();
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-          ¡Bienvenido al sistema!          -_-");
                Console.WriteLine("-_-             Juego de Ajedrez              -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-              JUEGO DE TABLERO             -_-");
                Console.WriteLine("-_-            1. Iniciar Partida             -_-");
                Console.WriteLine("-_-            2. Ver reglas del Juego        -_-");
                Console.WriteLine("-_-            3. Ranking                     -_-");  
                Console.WriteLine("-_-            4. Salir                       -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.Write("Seleccione una opción: ");
                validacion = int.TryParse(Console.ReadLine(), out opcion);
                while (!validacion || opcion < 1 || opcion > 4)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\nOpción no válida.\nPor favor, seleccione una opción del 1 al 4: ");
                    Console.ResetColor();
                    validacion = int.TryParse(Console.ReadLine(), out opcion);
                }
                switch (opcion)
                {
                    case 1:
                        IniciarPartida();
                        break;
                    case 2:
                        MostrarReglas();
                        break;
                    case 3:
                        VerRanking();
                        break;
                    case 4:
                        Console.Clear();
                        Console.WriteLine("Saliendo del programa...");
                        Console.WriteLine();
                        break;
                }
            } while (opcion != 4);

            ConsoleColor ElegirColor(string nombreJugador, ConsoleColor colorUsado)
            {
                var opciones = new List<(string nombre, ConsoleColor color)>
                {
                    ("Rojo",      ConsoleColor.Red),
                    ("Verde",     ConsoleColor.Green),
                    ("Amarillo",  ConsoleColor.Yellow),
                    ("Azul",      ConsoleColor.Blue),
                    ("Magenta",   ConsoleColor.Magenta),
                    ("Cian",      ConsoleColor.Cyan),
                    ("Blanco",    ConsoleColor.White),
                };
                var disponibles = opciones.Where(o => o.color != colorUsado).ToList();

                Console.WriteLine($"\nElige el color para {nombreJugador}:");
                for (int i = 0; i < disponibles.Count; i++)
                {
                    Console.ForegroundColor = disponibles[i].color;
                    Console.WriteLine($"  {i + 1}. {disponibles[i].nombre}");
                    Console.ResetColor();
                }
                int sel = 0;
                bool ok = false;
                while (!ok)
                {
                    Console.Write("Opción: ");
                    ok = int.TryParse(Console.ReadLine(), out sel) && sel >= 1 && sel <= disponibles.Count;
                    if (!ok)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Elige un número del 1 al {disponibles.Count}.");
                        Console.ResetColor();
                    }
                }
                return disponibles[sel - 1].color;
            }

            void IniciarPartida()
            {
                Console.Clear();
                Console.Write("Ingrese nombre Jugador 1 (J1): ");
                string nombreJ1 = Console.ReadLine();

                Console.Write("Ingrese nombre Jugador 2 (J2): ");
                string nombreJ2 = Console.ReadLine(); 
                Console.Clear();
                ConsoleColor colorJ1 = ElegirColor(nombreJ1, ConsoleColor.Black);
                Console.Clear();
                ConsoleColor colorJ2 = ElegirColor(nombreJ2, colorJ1);
                Console.Clear();
                Jugador j1 = new Jugador(nombreJ1, "J1", colorJ1);
                Jugador j2 = new Jugador(nombreJ2, "J2", colorJ2);
                Tablero tablero = new Tablero();
                bool FinJuego = false;
                Jugador Turno = j1;
                Jugador oponente = j2;

                while (!FinJuego)
                {
                    Console.Clear();
                    Console.BackgroundColor = Turno.color;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"  TURNO DE: {Turno.nombre} ({Turno.equipo})  |  Puntos: {Turno.puntaje}  ");
                    Console.ResetColor();
                    Console.WriteLine();

                    tablero.DibujarTablero(j1, j2);
                    Console.WriteLine();

                    int fO = -1, cO = -1, fD = -1, cD = -1;
                    bool posicionesValidas = false;

                    while (!posicionesValidas)
                    {
                        try
                        {
                            Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_ Movimiento -_-_-_-_-_-_-_-_-_-_-_-_-_-_");
                            Console.WriteLine("Ejemplo: FilaOrigen ColumnaOrigen FilaDestino ColumnaDestino -- "+ "1 2 2 2");
                            Console.Write("Ingrese el movimiento: ");
                            string[] entradas = Console.ReadLine().Split(' ');
                            fO = int.Parse(entradas[0]);
                            cO = int.Parse(entradas[1]);
                            fD = int.Parse(entradas[2]);
                            cD = int.Parse(entradas[3]);
                            posicionesValidas = true;
                        }
                        catch
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nDato no válido. Utilice 4 números separados por espacio.\n");
                            Console.ResetColor();
                        }
                    }

                    if (tablero.Mover(fO, cO, fD, cD, Turno))
                    {
                        if (tablero.ReyCapturado(oponente.equipo) || tablero.PiezasFaltantes(oponente.equipo) == 0)
                        {
                            ActualizarRanking(Turno);
                            Console.Clear();
                            tablero.DibujarTablero(j1, j2);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n¡EL JUEGO TERMINÓ!\nGanador: {Turno.nombre} con {Turno.puntaje} puntos");
                            Console.ResetColor();
                            Console.WriteLine();
                            MostrarRankingResumen();
                            Console.Write("\nPresione cualquier tecla para continuar: ");
                            Console.ReadKey();
                            FinJuego = true;
                        }
                        else
                        {
                            Jugador temporal = Turno;
                            Turno = oponente;
                            oponente = temporal;
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nMovimiento no válido. Presione una tecla para intentar de nuevo.\n");
                        Console.ReadKey();
                        Console.ResetColor();
                    }
                }
            }
            void ActualizarRanking(Jugador ganador)
            {
                ranking.Add((ganador.nombre, ganador.puntaje));
                ranking = ranking.OrderByDescending(r => r.puntaje).Take(10).ToList();
            }
            void MostrarRankingResumen()
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-                  RANKING                  -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.ResetColor();

                string[] medallas = { "", "", "" };
                for (int i = 0; i < 3; i++)
                {
                    if (i < ranking.Count)
                        Console.WriteLine($"  {medallas[i]}  #{i + 1}  {ranking[i].nombre,-20} {ranking[i].puntaje} pts");
                    else
                        Console.WriteLine($"  {medallas[i]}  #{i + 1}  No hay registro");
                }
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
            }
            void VerRanking()
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-                   RANKING                  -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.ResetColor();

                if (ranking.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n  Aún no se han registrado puntajes.\n");
                    Console.ResetColor();
                }
                else
                {
                    string[] medallas={"", "", ""};
                    for (int i = 0; i < ranking.Count; i++)
                    {
                        string medalla = i < 3 ? medallas[i] + " " : "   ";
                        if (i < 3) Console.ForegroundColor = ConsoleColor.Yellow;
                        else Console.ResetColor();
                        Console.WriteLine($"  {medalla} #{i + 1,-3} {ranking[i].nombre,-20} {ranking[i].puntaje} pts");
                        Console.ResetColor();
                    }
                }

                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.Write("\nPresione cualquier tecla para continuar: ");
                Console.ReadKey();
            }

            void MostrarReglas()
            {
                Console.Clear();
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine("-_-              Reglas del Juego             -_-");
                Console.WriteLine("-_-                 De Ajedrez                -_-");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("-_-_-_-_-_-_-_-  PIEZAS POR JUGADOR  -_-_-_-_-_-_-");
                Console.WriteLine("   Rey      ->  x1");
                Console.WriteLine("   Torre    ->  x2");
                Console.WriteLine("   Soldado  ->  x4");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.ResetColor();
                Console.WriteLine("-_-_-_-_-_-_-_-_-  MOVIMIENTOS  -_-_-_-_-_-_-_-_-");
                Console.WriteLine("   Rey     : Una casilla en cualquier direccion.");
                Console.WriteLine("   Torre   : Linea recta, no salta piezas.");
                Console.WriteLine("   Soldado : Avanza una, ataca diagonal,");
                Console.WriteLine("             no puede retroceder.");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("-_-_-_-_-_-_-_-  ATAQUE Y VICTORIA  -_-_-_-_-_-_-");
                Console.WriteLine("   Moverse a casilla rival -> elimina esa pieza.");
                Console.WriteLine("   Ganas si: Capturas al Rey rival.");
                Console.WriteLine("   Ganas si: Eliminas todas las piezas del rival.");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.ResetColor();
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-  PROHIBIDO  -_-_-_-_-_-_-_-_-");
                Console.WriteLine("   Salirse del tablero.");
                Console.WriteLine("   Mover piezas del rival.");
                Console.WriteLine("   Ir a casilla propia ocupada.");
                Console.WriteLine("   Torre no puede atravesar piezas.");
                Console.WriteLine("-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
                Console.WriteLine();
                Console.Write("Presione cualquier tecla para continuar: ");
                Console.ReadKey();
            }
        }
    }
}