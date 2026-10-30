using ejercicios.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ejercicios.DAL;
namespace ejercicios
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblFecha.Text = "";
            lblFecha.Text = "Fecha y hora actual:" + DateTime.Now.ToString("dd/MM/yyyy HH : mm: ss");
        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            Productosservice servicio = new Productosservice();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = servicio.Obtenerproductos();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
