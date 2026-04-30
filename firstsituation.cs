using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ExamenPromedio
{
    internal class firstsituation : Game
    {
        public void runSituation1(string name)
        {
            lifePlayer = 3;
            while (TheGameIsOver)
            {
                Console.WriteLine($"{name} despiertas en un pueblo siendo atacado por unos bandidos en la noche");
                Console.WriteLine("sales de tu casa para escapar pero se te presentan 2 opciones");
                Console.WriteLine("1.pasar corriendo entre los soldados enemigos");
                Console.WriteLine("2.pasar de manera sigilosa entre los soldados");
                option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    Console.WriteLine($"Intentas pasar pero te haces un rasguño con la lanza afilada del enemigo y regresas corriendo a tu casa(pierdes 1 vida te quedan {lifePlayer - 1}");
                    lifePlayer--;
                    if (lifePlayer == 0)
                    {
                        Console.WriteLine("por todas las heridas que tienes has muerto");
                        break;
                        //retry();
                    }
                }
                else
                {
                    Console.WriteLine("Logras pasar de manera sigilosa sin alertar a los enemigos");
                    break;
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
