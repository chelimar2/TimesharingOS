using MultiProgrammedBatchSystem;
using System;
using System.Collections.Generic;
using System.Linq;

public class OS
{
    const int MAX_PROCESS_IN_READY = 5;

    List<Proceso> newprocesses;
    List<Proceso> listReady;
    List<Proceso> listBlocked;
    List<Proceso> finished;
    List<Proceso> pcb;

    RandomProcessGenerator rpg;
    List<CPU> cpus;

    Config config;

    public OS(Config config)
    {
        this.config = config;

        cpus = new List<CPU>();
        for (int i = 0; i < config.getCantCPUs(); i++)
        {
            cpus.Add(new CPU(config.getQuantumTime()));
        }

        rpg = new RandomProcessGenerator(config.getProbability());

        newprocesses = new List<Proceso>();
        listReady = new List<Proceso>();
        finished = new List<Proceso>();
        pcb = new List<Proceso>();
        listBlocked = new List<Proceso>();
    }


    public void createNewProcess()
    {
        Proceso newp = rpg.getNewProcess();
        if (newp != null)
        {
            newprocesses.Add(newp);
            pcb.Add(newp);
        }
    }

    private void addToReady(Proceso p)
    {
        listReady.Add(p);
        listReady = listReady.OrderBy(proc => proc.getPriority()).ToList();
    }


    public void executeProcess()
    {
        foreach (CPU c in cpus)
        {
            c.execute();
        }
    }

    private void moveNEWtoREADY()
    {
        if (listReady.Count >= MAX_PROCESS_IN_READY || newprocesses.Count == 0)
            return;

        Proceso proceso_temp = newprocesses.First();
        proceso_temp.setState(Proceso.State.READY);
        addToReady(proceso_temp);
        listReady = listReady.OrderBy(p => p.getPriority()).ToList();
        newprocesses.RemoveAt(0);
    }

    private void scheduleProcesses()
    {
        foreach (CPU c in cpus)
        {
            if (!c.isExecutingAProcess() && listReady.Count > 0)
            {
                Proceso p = listReady[0];
                p.setState(Proceso.State.RUNNING);
                c.loadProcess(p);
                listReady.RemoveAt(0);
            }
        }
    }

    private void mmoveToFinished()
    {
        foreach (CPU c in cpus)
        {
            if (c.isExecutingProcessFinished())
            {
                c.getExecutingProcess().setState(Proceso.State.FINISHED);
                finished.Add(c.getExecutingProcess());
                c.unloadProcess();
            }
        }
    }

    private void handleQuantumTime()
    {
        foreach (CPU c in cpus)
        {
            if (c.isExecutingAProcess() && c.isQuantumTimeOver() && !c.isExecutingProcessFinished())
            {
                Proceso p = c.getExecutingProcess();
                p.setState(Proceso.State.READY);
                c.unloadProcess();
                addToReady(p);
            }
        }
    }

    private void MoveBlockedToRunning() 
    {
        if (listBlocked.Count <= 0) return;


            if(new Random().Next(1, 100) <= 40)
            {
                Proceso p = listBlocked[0];
                listReady.Add(p); 
                listBlocked.RemoveAt(0);
            }

    }

    public void setConfig(Config newConfig)
    {
        config = newConfig;

        // Re-crear CPUs
        cpus = new List<CPU>();
        for (int i = 0; i < config.getCantCPUs(); i++)
        {
            cpus.Add(new CPU(config.getQuantumTime()));
        }

        // Actualizar el generador
        rpg.setProbability(config.getProbability());
    }

    public Config getConfig()
    {
        return config;
    }



    public void clockTick()
    {
        createNewProcess();
        moveNEWtoREADY();
        scheduleProcesses();
        executeProcess();
        MoveRunningToBlocked();
        MoveBlockedToRunning();
        mmoveToFinished();
        handleQuantumTime();
    }

    private void MoveRunningToBlocked()
    {
        Random rand = new Random();

        foreach(CPU c in cpus) 
        {
            if(c.isExecutingAProcess() && rand.Next(1, 10) == 5) 
            {
                listBlocked.Add(c.getExecutingProcess());
                p.setState(Proceso.State.BLOCKED);
                c.unloadProcess();
            }
        }
    }

    public List<Proceso> getNewProcesses() => newprocesses;
    public List<Proceso> getReadyProcesses() => listReady;
    public List<Proceso> getFinished() => finished;
    public List<Proceso> getProcessControlBlock() => pcb;
    public List<CPU> getCPUs() => cpus;
    public List<Proceso> getBlocked() => listBlocked;
}
