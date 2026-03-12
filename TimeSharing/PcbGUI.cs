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
    public partial class PcbGUI : Form
    {
        public PcbGUI()
        {
            InitializeComponent();
        }

        public void updatePCB(List<Proceso> pcb)
        {
            if (pcb == null)
                return;

            this.lstProcessControlBlock.DataSource = null;
            this.lstProcessControlBlock.DataSource = pcb;
        }

        private void btnBackToOS_Click(object sender, EventArgs e)
        {
            this.Hide();            

        }

        private void PcbGUI_Load(object sender, EventArgs e)
        {

        }
    }
}
