using Entidades;
using CapaPresentacionConsola;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace CapaPresentacion
{
    public partial class FrmConsultas : Form
    {
        public FrmConsultas()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnTelefonosContacto_Click(object sender, EventArgs e)
        {

        }

        private void btnTodosContactos_Click(object sender, EventArgs e)
        {

        }

        private void btnContactosTelefono_Click(object sender, EventArgs e)
        {
        }

        // NO BORRAR
        private void btnAltaContactos_Click(object sender, EventArgs e)
        {
            try
            {
                // Ruta al ejecutable de tu proyecto de consola
                string miRuta = Application.StartupPath;
                string rutaConsola = miRuta.Replace("CapaPresentacion", "CapaPresentacionConsola");
                string rutaEjecutableConsola = rutaConsola + @"\CapaPresentacionConsola.exe";
                // Crear un nuevo proceso
                Process procesoConsola = new Process();
                procesoConsola.StartInfo.FileName = rutaEjecutableConsola;

                // Estas opciones permiten que la consola se muestre
                procesoConsola.StartInfo.UseShellExecute = true;
                procesoConsola.StartInfo.CreateNoWindow = false;

                // Iniciar el proceso
                procesoConsola.Start();

                // Esperar a que el proceso termine (opcional)
                // consoleProcess.WaitForExit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar el proceso de consola: {ex.Message}");
            }
        }

    }
}
