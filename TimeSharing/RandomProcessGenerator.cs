using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiProgrammedBatchSystem
{
    public class RandomProcessGenerator
    {
        private int probabilidad;
        private int process_identifier;

        public RandomProcessGenerator()
        {
            probabilidad = 50;
            process_identifier = 1;
        }

        public RandomProcessGenerator(int probabilidad)
        {
            this.probabilidad = probabilidad;
            process_identifier = 1;
        }

        public Proceso getNewProcess()
        {
            Random rnd = new Random();
            int size = rnd.Next(1, 15);
            int priority = rnd.Next(1, 5);

            int number = rnd.Next(0, 100);

            if (number <= probabilidad) //50% de probabilidad de que se cree un proceso
            {
                return new Proceso(process_identifier++, size, 0, priority);
            }
            return null;
            
        }

        public void setProbability(int prob)
        {
            this.probabilidad = prob;
        }

    }
}
