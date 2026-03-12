using System;

namespace MultiProgrammedBatchSystem
{
	public class Proceso
	{
		//constantes:
		
		public enum State {NEW, READY, RUNNING, FINISHED, BLOCKED};

		//propiedades
		private int pid;
		private int size;
		private int pc;
		private int priority;
		private State state;

		//constructor (inicializa valores y separa espacio en memoria para guardar todo l0 que necesita)
		public Proceso()
		{
			pid = 1;
			size = 15;
			pc = 1;
			priority = 5;
			state = State.NEW;
		}

        public override string ToString()
        {
            return "PID: " + pid + " | Size: " + size + " | PC: " + pc + " | PRIO: " + getPriority() + " | STATE: " + this.getState();
        }

        public Proceso(int pid, int size, int pc)
		{
			this.pid = pid;
			this.size = size;
			this.pc = pc;
			this.state = State.NEW;
			Console.WriteLine("Se creo un proceso nuevo...");
			Console.WriteLine(this.ToString());
		}

        public Proceso(int pid, int size, int pc, int priority)
        {
            this.pid = pid;
            this.size = size;
            this.pc = pc;
			this.priority = priority;	
            Console.WriteLine("Se creo un proceso nuevo...");
            Console.WriteLine(this.ToString());
        }

        //metodos
        public void setPid(int pid)
		{
			this.pid = (int)(pid); //type casting: fuerza a que el valor sea de tipo entero. trunca
		}
		public int getPid()
		{
			return pid;
		}
		public void setSize(int size)
		{
			this.size = size;
		}
		public int getSize()
		{
			return size;
		}
		public void setPc(int pc)
		{
			this.pc = pc;
		}
		public int getPc()
		{
			return pc;
		}

		public void setState(State s)
		{
            this.state = s;
        }

		public string getState()
		{ 
			switch(state) 
			{ 
				case State.NEW:
					return "NEW";
				case State.READY:
					return "READY";
				case State.RUNNING:
					return "RUNNING";
				case State.FINISHED:
					return "FINISHED";
                case State.BLOCKED:
                    return "BLOCKED";
                default:
					return "UNKNOWN";


			}
		}

		public void setPriority(int n)
		{
            priority = n;
        }

		public int getPriority()
		{
			return priority;
		}


	}
}