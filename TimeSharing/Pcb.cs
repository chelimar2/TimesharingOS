using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiProgrammedBatchSystem
{
    public class Pcb
    {
        private int pid;
        private int pc;
        private int priority;
        private int size;
        private Proceso.State state;

        public Pcb(Proceso p)
        {
            this.pid = p.getPid();
            this.pc = p.getPc();
            this.priority = p.getPriority();
            this.size = p.getSize();
            this.state = (Proceso.State)Enum.Parse(typeof(Proceso.State), p.getState());
        }

        public int getPid() { return pid; }
        public int getPc() { return pc; }
        public int getPriority() { return priority; }
        public int getSize() { return size; }
        public Proceso.State getState() { return state; }

        public override string ToString()
        {
            return "PID: " + pid + " | Size: " + size + " | PC: " + pc + " | PRIO: " + priority + " | STATE: " + state.ToString();
        }
    }

}
