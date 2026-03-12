using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiProgrammedBatchSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Mostrar configuración antes de lanzar el sistema
            ConfigGUI configForm = new ConfigGUI(new Config());

            // Solo si se presiona guardar
            if (configForm.ShowDialog() == DialogResult.OK)
            {
                // Crear el form principal con la configuración
                Form1 mainForm = new Form1(configForm.getUpdatedConfig());
                Application.Run(mainForm);  // <-- Solo se ejecuta aquí
            }
            else
            {
                // Cancelado: se cierra
                MessageBox.Show("La configuración fue cancelada. El programa se cerrará.");
            }
        }


    }
}
