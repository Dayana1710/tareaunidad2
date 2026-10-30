using ejerciciosclase.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejerciciosclase
{
    public partial class Form1 : Form
    {
        private Productoservice productoservice;
        public Form1()
        {
            InitializeComponent();
            productoservice = new Productoservice();
    }

        public object DataGridVienAutoSizecolumnsMode { get; private set; }

        private void btncargar_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = productoservice.Obtenerproducos();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void Form1_load(object sender, EventArgs e)
          
        {
            lblFecha.Text = "";
            lblFecha.Text = "Fecha y hora actual:" + DateTime.Now.ToString("dd/MM/yyyy HH : mm: ss");

        }
    }
    }

