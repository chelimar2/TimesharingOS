using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiProgrammedBatchSystem
{
    public partial class Form1 : Form
    {
        OS os;
        PcbGUI pcbGUI; 

        public Form1(Config config)
        {
            InitializeComponent();
            os = new OS(config);
            pcbGUI = new PcbGUI();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void newProcessesUpdate()
        {
            lstNew.DataSource = null;
            lstNew.DataSource = os.getNewProcesses();
        }

        private void updateReady()
        {
            lstReady.DataSource = null;
            lstReady.DataSource = os.getReadyProcesses();
        }
        private void updateFinish()
        {
            lstFinished.DataSource = null;
            lstFinished.DataSource = os.getFinished();
        }

        /*
        private void updateRunning()
        {
            this.txtPC.Text = "";
            this.txtPID.Text = "";
            this.txtSIZE.Text = "";

            if (os.getCpu().getExecutingProcess() == null)
                return;

            txtPID.Text = os.getCpu().getExecutingProcess().getPid().ToString();
            txtPC.Text = os.getCpu().getExecutingProcess().getPc().ToString();
            txtSIZE.Text = os.getCpu().getExecutingProcess().getSize().ToString();

        }
        */
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClockTick_Click(object sender, EventArgs e)
        {
            os.clockTick();

            //1. actualiza la lista de procesos nuevos
            newProcessesUpdate();

            //2. actualiza lista de procesos en ready
            updateReady();

            //3. actualiza el proceso en running (CPU)
            //updateRunning();

            //3. actualiza el estado de todas las CPUs
            updateCPUs();

            UpdateBlocked();

            //4. actualiza la lista de procesos terminados
            updateFinish();

            
        }

        private void btnProcessControlBlock_Click(object sender, EventArgs e)
        {
            // actualiza la lista de procesos en el PCB
            pcbGUI.updatePCB(os.getProcessControlBlock());
            //this.Hide();           
            pcbGUI.ShowDialog();


        }

        

        private void updateCPUs()
        {
            lstCPUStatus.DataSource = null;

            List<string> cpuInfo = new List<string>();

            int i = 0;
            foreach (CPU cpu in os.getCPUs())
            {
                string info = $"CPU {i}: ";

                if (cpu.isExecutingAProcess())
                {
                    Proceso p = cpu.getExecutingProcess();
                    info += $"PID {p.getPid()} | PC {p.getPc()} | SIZE {p.getSize()}";
                }
                else
                {
                    info += "IDLE";
                }

                cpuInfo.Add(info);
                i++;
            }

            lstCPUStatus.DataSource = cpuInfo;
        }

        private void UpdateBlocked()
        {
            lstBlocked.DataSource = null;
            lstBlocked.DataSource = os.getBlocked();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // No hace nada por ahora
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            // Le pasas la configuración actual al form
            ConfigGUI configForm = new ConfigGUI(os.getConfig());


            // Esperas a que lo cierren
            if (configForm.ShowDialog(this) == DialogResult.OK)

                {
                    // Tomas la nueva configuración y se la pasas al OS
                    os.setConfig(configForm.getUpdatedConfig());

                MessageBox.Show("Configuración actualizada.");
            }
        }

        private void lstBlock_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
