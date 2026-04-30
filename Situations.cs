using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPromedio
{
    internal class Situations:Game
    {

        public int contador = 0;
        List<Game> situation = new List<Game>()
        {
            new firstsituation(),
            new secondsituation(),
            new thirdSituation()
        };
        
        public void runS()
        {
            foreach (var s in situation)
            {

                if (contador == 0)
                {
                    s.run();
                    contador++;
                }
                if (contador == 1)
                {
                    s.run2();
                    contador++;
                }
                if (contador == 2)
                {
                    s.run3();
                    contador++;
                }
            }
        }
    }
}
