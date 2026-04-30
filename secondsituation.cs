using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedio
{
    internal class secondsituation:Game
    {
        public void runSituation2(string name)
        {
            while (TheGameIsOver==true)
            {
                Console.WriteLine($"{name} en el camino de tu escape te encuentras un niño apunto de ser asesinado por un soldado,tienes que tomar una decision");
                Console.WriteLine("1.aprovechar la situacion");
                Console.WriteLine("2.salvar al niño");
                option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    Console.WriteLine($"Pasas corriendo sin mirar atras...");
                    break;
                }
                else
                {
                    Console.WriteLine($"luchas contra el soldado pero este es mas fuerte y te escapas a otro lado(pierdes 1 de vida tu vida actual es {lifePlayer - 1})");
                    lifePlayer--;
                    if (lifePlayer == 0)
                    {
                        Console.WriteLine("por todas las heridas que tienes has muerto");
                        break;
                        //retry();
                    }
                }
            }
        }

        private void retry()
        {
            Console.WriteLine("quieres volver a reintentarlo?");
            Console.WriteLine("1.si");
            Console.WriteLine("2.no");
            option = int.Parse(Console.ReadLine());
            if (option == 1)
            {
                TheGameIsOver = true;
                lifePlayer = 3;
            }
            else
            {
                TheGameIsOver = false;
            }

        }
    }
}
