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
    public partial class ConfigGUI : Form
    {
        private Config config;

        public ConfigGUI(Config currentConfig)
        {
            InitializeComponent();
            config = currentConfig;

            numQuantum.Value = config.getQuantumTime();
            numCPUs.Value = config.getCantCPUs();
            numMaxSize.Value = config.getMaxSize();
            numProbability.Value = config.getProbability();
        }


        public Config getUpdatedConfig()
        {
            return config;
        }


        private void ConfigGUI_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            config.setQuantumTime((int)numQuantum.Value);
            config.setCantCPU((int)numCPUs.Value);
            config.setMaxSize((int)numMaxSize.Value);
            config.setProbability((int)numProbability.Value);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
