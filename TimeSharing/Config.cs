using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiProgrammedBatchSystem
{
    public class Config
    {
        private int maxSize;
        private int probability;
        private int cant_cpu;
        //private bool completelyRandom;
        private int quantumTime;

        public void setMaxSize(int size) { maxSize = size; }
        public int getMaxSize() { return maxSize; }

        public void setProbability(int n) { probability = n; }
        public int getProbability() { return probability; }

        public void setCantCPU(int n) { cant_cpu = n; }
        public int getCantCPUs() { return cant_cpu; }

        public void setQuantumTime(int t) { quantumTime = t; }
        public int getQuantumTime() { return quantumTime; }

        //public void setCompletelyRandom(bool r) { completelyRandom = r; }
       // public bool isCompletelyRandom() { return completelyRandom; }
    }

}
