using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using exa2;

namespace exa2
{
    public partial class Form1 : Form
    {
       
        private List<Actividad> listaActividades = new List<Actividad>();

        public Form1()
        {
            InitializeComponent();
        }

     
        private void btnAgregar_Click(object sender, EventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(textdescripcion.Text) ||
                string.IsNullOrWhiteSpace(textresponsable.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                Actividad nuevaActividad = new Actividad
                {
                    Descripcion = textdescripcion.Text,
                    Responsable = textresponsable.Text
                };

                
                listaActividades.Add(nuevaActividad);

                MessageBox.Show("¡Actividad registrada correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                textdescripcion.Clear();
                textresponsable.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvActividades.DataSource = null;

            BindingList<Actividad> fuenteVisual = new BindingList<Actividad>();

           
            foreach (var act in listaActividades)
            {
                fuenteVisual.Add(act);
            }

         
            dgvActividades.DataSource = fuenteVisual;
        }

        private void dgvActividades_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}