using ejersicio2.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ejersicio2.DAL;
namespace ejersicio2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void BTNMOSTRAR_Click(object sender, EventArgs e)
        {
            Estudiante estudiante = new Estudiante();

            estudiante.AñoNacimiento = int.Parse(txtnacimiento.Text);

            List<Estudiante> estudiantes = new List<Estudiante>();

            estudiantes.Add(estudiante);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = estudiantes;

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    }
    }

