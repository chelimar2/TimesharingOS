using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiProgrammedBatchSystem
{
    public class CPU
    {
        private Proceso executingProcess;

        private int quantum_time;

        private int quantum_counter;

        private bool quantumTimeOver;

        public CPU()
        {
            executingProcess = null;
            //el default quantum_time es 3 clock ticks
            quantum_time = 3;
            quantum_counter = 0;
            quantumTimeOver = false;
        }

        public CPU(int quantumTime)
        {
            executingProcess = null;
            quantum_time = quantumTime;
            quantum_counter = 0;
            quantumTimeOver = false;
        }


        //carga un proceso a la CPU
        public void loadProcess(Proceso p)
        {
            executingProcess = p;
            quantum_counter = 0;         // Reiniciar el contador para el nuevo proceso
            quantumTimeOver = false;       // Reiniciar la bandera de quantum expirado
        }

        public void unloadProcess()
        {
            this.executingProcess = null;
            quantum_counter = 0;         // Reiniciar el contador al liberar el proceso
            quantumTimeOver = false;       // Reiniciar la bandera
        }

        private void verifyQuantumTime()
        {
            if (quantum_counter >= quantum_time)
            { 
                quantumTimeOver = true;
                quantum_counter = 0;
                
            }
            else
            {
                quantum_counter++;
                quantumTimeOver = false;
                
            }
            
        }

        public void setQuantumTime(int qt)
        {
            quantum_time = qt;
        }


        public bool isExecutingAProcess()
        {
            //devuelve si tiene un proceso ejecutando o no...
            return executingProcess != null;
        }

        public void incrementProgramCounter()
        {
            //si no tiene ningun proceso, no hay nada que ejecutar
            if (!this.isExecutingAProcess())
                return;
            //si el quantum counterue es mayor o igual al quantum time, no se incrementa el pc
            if (this.quantum_counter >= this.quantum_time)
                return;

            //se extrae el pc
            int pc = executingProcess.getPc();

            //si el pc es menor o igual al tamaño del proceso, incrementar el pc y guardar
            if (pc < this.executingProcess.getSize())
            {
                pc++; //incrementar el pc

                this.executingProcess.setPc(pc); //guardar el nuevo pc incrementado
            }
        }

        public Boolean isExecutingProcessFinished()
        {
            if (this.isExecutingAProcess())
            {
                Proceso p = this.getExecutingProcess();
                if(p.getPc() == p.getSize())
                    return true; 
                
            }
            return false;            
        }

        public void execute()
        {
            //1.si no tiene ningun proceso, no hay nada que ejecutar
            if(!this.isExecutingAProcess())
               return;            

            //2. si hay algun proceso, incrementar el PC
            this.incrementProgramCounter();

            //3. verificar el quantum_time
            this.verifyQuantumTime();



        }

        public Boolean isQuantumTimeOver()
        {
            return quantumTimeOver;
        }

        public Proceso getExecutingProcess()
        {
            return this.executingProcess;
        }
    }
}
