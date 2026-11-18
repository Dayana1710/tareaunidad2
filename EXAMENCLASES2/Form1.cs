using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace EXAMENCLASES2
{
    public partial class Form1 : Form
    {
        
        private List<Empleado> listaEmpleados = new List<Empleado>();

        public Form1()
        {
            InitializeComponent();
        }

       
        private void btnAgregar_Click(object sender, EventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                Empleado nuevoEmpleado = new Empleado
                {
                    Identificacion = txtIdentificacion.Text,
                    Nombre = txtNombre.Text,
                    Salario = Convert.ToDecimal(txtSalario.Text)
                };

                listaEmpleados.Add(nuevoEmpleado);

                MessageBox.Show("¡Empleado agregado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                txtIdentificacion.Clear();
                txtNombre.Clear();
                txtSalario.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en los datos numéricos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

     
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvEmpleados.DataSource = null;

          
            BindingList<Empleado> fuenteVisual = new BindingList<Empleado>();

          
            foreach (var emp in listaEmpleados)
            {
                fuenteVisual.Add(emp);
            }

           
            dgvEmpleados.DataSource = fuenteVisual;
        }
    }
}