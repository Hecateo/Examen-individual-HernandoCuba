using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedio
{
    internal class Game
    {
        protected string playername;
        protected int lifePlayer=3;
        protected bool TheGameIsOver = true;
        protected int option;

        public void execute()
        {
            runGame();
        }

        private void runGame()
        {
            while (TheGameIsOver == true)
            {
                Console.WriteLine("Introdusca su nombre:");
                playername = Console.ReadLine();
                Console.WriteLine($"Su nombre es {playername} y su cantidad de vida es {lifePlayer}");


                firstsituation situation1 = new firstsituation();
                situation1.playername = playername;
                situation1.lifePlayer = lifePlayer;
                situation1.TheGameIsOver= TheGameIsOver;
                situation1.runSituation1();
                lifePlayer = situation1.lifePlayer;


                if (TheGameIsOver == true)
                {
                    secondsituation situation2 = new secondsituation();
                    
                    situation2.playername = playername;
                    situation2.lifePlayer = lifePlayer;
                    situation2.TheGameIsOver = TheGameIsOver;
                    situation2.runSituation2();
                    lifePlayer = situation2.lifePlayer;

                }
                if( TheGameIsOver == true)
                {
                    thirdSituation situation3 = new thirdSituation();
                    situation3.playername = playername;
                    situation3.lifePlayer = lifePlayer;
                    situation3.TheGameIsOver = TheGameIsOver;
                    situation3.runSituation3();
                    lifePlayer = situation3.lifePlayer;

                }
                if (TheGameIsOver == true)
                {
                    finals();
                }
                break;
            }

        }
        public void finals()
        {
            if (lifePlayer == 3)
            {
                Console.WriteLine($"felicidades {playername} saliste del pueblo sin ningun rasguño");

            }
            else if (lifePlayer == 2)
            {
                Console.WriteLine($"bien hecho {playername}, al salir del pueblo te diriges a donde te lleva el viento para poder sanarte alguna de tus heridas");
            }
            else if (lifePlayer == 1)
            {
                Console.WriteLine($"Lograste salir de la ciudad pero tienes muchas heridas y caes unos minutos despues cerrando tus ojos por ultima vez");
            }
        }
    }


}
