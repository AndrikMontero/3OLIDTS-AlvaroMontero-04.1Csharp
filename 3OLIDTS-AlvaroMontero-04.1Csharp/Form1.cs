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
using System.Text.RegularExpressions;

namespace _3OLIDTS_AlvaroMontero_04._1Csharp
{
    public partial class Form1 : Form
    {
        private string rutaArchivo;

        public Form1()
        {
            InitializeComponent();
            // Guardar en Mis Documentos (más seguro que ruta fija)
            rutaArchivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RegistroUsuarios.txt");
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            string genero = rbFemenino.Checked ? "Femenino" :
                           rbMasculino.Checked ? "Masculino" : "No especificado";

            string datos = $"Nombre: {tbNombre.Text}\r\n" +
                           $"Apellidos: {tbApellidos.Text}\r\n" +
                           $"Edad: {tbEdad.Text}\r\n" +
                           $"Estatura: {tbEstatura.Text}\r\n" +
                           $"Teléfono: {tbTelefono.Text}\r\n" +
                           $"Género: {genero}\r\n" +
                           "--------------------------------------";

            try
            {
                File.AppendAllText(rutaArchivo, datos + Environment.NewLine);
                MessageBox.Show("Datos guardados con éxito en:\n" + rutaArchivo,
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Métodos de ayuda
        private void LimpiarFormulario()
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellidos.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text) ||
                string.IsNullOrWhiteSpace(tbEstatura.Text) ||
                string.IsNullOrWhiteSpace(tbTelefono.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Edad numérica
            if (!int.TryParse(tbEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("Ingrese una edad válida.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Teléfono solo números
            if (!Regex.IsMatch(tbTelefono.Text, @"^\d+$"))
            {
                MessageBox.Show("Ingrese un número de teléfono válido.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}

