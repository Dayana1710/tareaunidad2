using ejersico3.BL;
using ejersico3.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejersico3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            PersonaService servicio = new PersonaService();

            List<Persona> personas = servicio.ObtenerPersonas();

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Edad", "Edad");

            foreach (Persona persona in personas)
            {
                dataGridView1.Rows.Add(persona.Nombre, persona.Edad);
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnguardar_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
       "¿Desea guardar los cambios?",
       "Confirmar",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                MessageBox.Show("Cambios guardados correctamente");
            }
            else
            {
                MessageBox.Show("No se guardaron los cambios");
            }
        }
    }
    }
    

