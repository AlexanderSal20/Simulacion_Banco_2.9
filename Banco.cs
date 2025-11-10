using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulacion_Banco
{
    internal class Banco
    {
        private Queue<string> colaClientes;

        public Banco()
        {
            colaClientes = new Queue<string>();
        }

        public void AgregarCliente(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del cliente no puede estar vacío.");

            colaClientes.Enqueue(nombre);
        }

        public string AtenderCliente()
        {
            if (colaClientes.Count == 0)
                return null;

            return colaClientes.Dequeue();
        }

        public List<string> ObtenerClientes()
        {
            return new List<string>(colaClientes);
        }
        public bool EstaVacia()
        {
            return colaClientes.Count == 0;
        }
    }
}
