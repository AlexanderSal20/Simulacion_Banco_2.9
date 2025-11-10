using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simulacion_Banco
{
    public partial class Form1 : Form
    {
        private Banco banco;
        public Form1()
        {
            InitializeComponent();
            banco = new Banco();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            string nombre = txtCliente.Text.Trim();

            try
            {
                banco.AgregarCliente(nombre);
                ActualizarLista();
                MessageBox.Show($"Cliente {nombre} agregado a la cola.");
                txtCliente.Clear();
                txtCliente.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void btnAtender_Click_1(object sender, EventArgs e)
        {
            if (banco.EstaVacia())
            {
                MessageBox.Show("No hay clientes en la cola.");
                return;
            }

            string clienteAtendido = banco.AtenderCliente();
            ActualizarLista();

            MessageBox.Show($"Cliente: {clienteAtendido} atendido");
        }
        private void ActualizarLista()
        {
            lstFila.Items.Clear();
            foreach (var cliente in banco.ObtenerClientes())
            {
                lstFila.Items.Add(cliente);
            }
        }

    }
}
