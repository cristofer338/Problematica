using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Problematica
{
    public partial class Form1 : Form
    {
        int tamaño = 10;
        string archivoHash = "hash.txt";
        string archivo = "empleados.txt";

        public Form1()
        {
            InitializeComponent();
            // Inicializar archivo hash si no existe
            if (!File.Exists(archivoHash))
            {
                using (StreamWriter sw = new StreamWriter(archivoHash))
                    for (int i = 0; i < tamaño; i++)
                        sw.WriteLine("VACIO");
            }
        }

        // Guardar registro y actualizar índice
        private void AgregarIndexado(string id, string nombre, string dept)
        {
            string registro = $"{id},{nombre},{dept}";
            int posicion = File.Exists(archivo) ? File.ReadAllLines(archivo).Length : 0;

            File.AppendAllText(archivo, registro + Environment.NewLine);
            File.AppendAllText("indice.txt", $"{id},{posicion}" + Environment.NewLine);
        }

        // Buscar registro usando índice
        private string BuscarIndexado(string id)
        {
            if (!File.Exists("indice.txt") || !File.Exists(archivo))
                return null;

            foreach (var linea in File.ReadAllLines("indice.txt"))
            {
                var partes = linea.Split(',');
                if (partes[0] == id)
                {
                    int pos = int.Parse(partes[1]);
                    return File.ReadAllLines(archivo)[pos];
                }
            }
            return null;
        }
        // Insertar registro en hash
        private void InsertarHash(int id, string nombre)
        {
            int pos = id % tamaño;
            string[] lineas = File.ReadAllLines(archivoHash);

            int intentos = 0;

            while (!lineas[pos].StartsWith("VACIO") && intentos < tamaño)
            {
                pos = (pos + 1) % tamaño; // avanzar posición
                intentos++;
            }

            if (intentos < tamaño)
            {
                lineas[pos] = $"{id},{nombre}";
                File.WriteAllLines(archivoHash, lineas);
            }
            else
            {
                MessageBox.Show("Tabla hash llena");
            }
        }
        private string BuscarHash(int id)
        {
            int pos = id % tamaño;
            string[] lineas = File.ReadAllLines(archivoHash);

            int intentos = 0;

            while (intentos < tamaño)
            {
                if (!lineas[pos].StartsWith("VACIO"))
                {
                    string[] partes = lineas[pos].Split(',');

                    if (int.Parse(partes[0]) == id)
                        return lineas[pos];
                }

                pos = (pos + 1) % tamaño;
                intentos++;
            }

            return null;
        }

        private void btnAgregar1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("El ID debe ser numérico");
                return;
            }

            // Guardar en archivo + índice
            AgregarIndexado(txtId.Text, txtNombre.Text, txtDept.Text);

            // Guardar en hash
            InsertarHash(id, txtNombre.Text);

            MessageBox.Show("Registro agregado correctamente");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("ID inválido");
                return;
            }

            string resultado = BuscarHash(id);

            if (resultado != null)
                MessageBox.Show("Encontrado (Hash): " + resultado);
            else
                MessageBox.Show("No encontrado");
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            lstRegistros.Items.Clear();

            if (File.Exists(archivo))
            {
                string[] lineas = File.ReadAllLines(archivo);

                foreach (var linea in lineas)
                    lstRegistros.Items.Add(linea);
            }
        }
    }
}
