using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ExamenPromedio
{
    internal class Game
    {
        public string playername;
        public string nameO;
        public int lifePlayer;
        public bool TheGameIsOver = true;
        public int option;

        public void execute()
        {
            runGame();
        }

        private void runGame()
        {
            //while (TheGameIsOver == true)
            //{
                Situations game = new Situations();
                game.runS();

                if (TheGameIsOver == true)
                {
                    finals();
                }
                //break;
            //}
        }

        public void run()
        {
            Console.WriteLine("Introdusca su nombre:");
            playername = Console.ReadLine();
            nameO = playername;
            lifePlayer = 3;
            Console.WriteLine($"Su nombre es {nameO} y su cantidad de vida es {lifePlayer}");
            firstsituation situation1 = new firstsituation();

            situation1.runSituation1(playername);
            lifePlayer = situation1.lifePlayer;
            playername = situation1.playername;
            if (lifePlayer == 0)
            {
                retry();
            }
        }
        public void run2()
        {

            secondsituation situation2 = new secondsituation();
            situation2.lifePlayer = lifePlayer;
            situation2.runSituation2(nameO);
            lifePlayer = situation2.lifePlayer;
            playername = situation2.playername;
            if (lifePlayer == 0)
            {
                retry();
            }

        }
        public void run3()
        {
            thirdSituation situation3 = new thirdSituation();
            situation3.lifePlayer = lifePlayer;
            situation3.runSituation3(nameO);
            lifePlayer = situation3.lifePlayer;
            playername = situation3.playername;
            finals();
            if (lifePlayer == 0)
            {
                retry();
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
                runGame();
            }
            else
            {
                TheGameIsOver = false;
                Environment.Exit(0);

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
