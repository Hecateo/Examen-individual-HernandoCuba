using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedio
{
    internal class thirdSituation:Game
    {
        public void runSituation3(string name)
        {
            while (TheGameIsOver==true)
            {
                Console.WriteLine($"{name} estas apunto de salir ya ves la puerto, pero derrepente ves a una flecha dirigiendose hacia ti");
                Console.WriteLine("1.agarras a la persona de tu izquierda y haces que reciba esa flecha por ti");
                Console.WriteLine("2.recibes la flecha");
                option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    Console.WriteLine("la flecha impacta en el corazon del tipo al que agarraste,sin embargo gracias a eso no recibiste daños y sales de la pueblo.");
                    break;
                }
                else
                {
                    Console.WriteLine($"recibes la flecha pero por suerte no te dio en algun organo vital, logras salir de la pueblo(pierdes 1 vida tu vida actual es {lifePlayer-1})");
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
