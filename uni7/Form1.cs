using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Unidad7_BD;

namespace uni7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnmostrar_Click(object sender, EventArgs e)
        {
            Conexion conexionBD = new Conexion();
            try
            {
                using (MySqlConnection conn = conexionBD.ObtenerConexion())
                {
                    conn.Open();
                    MessageBox.Show("¡Conexión exitosa a la base de datos!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textnombre_TextChanged(object sender, EventArgs e)
        {
            // Este evento se deja vacío ya que no se usa para insertar al escribir
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validar que los campos no estén vacíos
            if (string.IsNullOrWhiteSpace(textnombre.Text) || string.IsNullOrWhiteSpace(textcorreo.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion conexionBD = new Conexion();
            try
            {
                using (MySqlConnection conn = conexionBD.ObtenerConexion())
                {
                    conn.Open();
                    // Consulta SQL parametrizada para insertar de forma segura
                    string query = "INSERT INTO Clientes (Nombre, Correo) VALUES (@nombre, @correo)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", textnombre.Text);
                        cmd.Parameters.AddWithValue("@correo", textcorreo.Text);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("¡Datos insertados correctamente en la base de datos!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiar las cajas de texto después de guardar
                    textnombre.Clear();
                    textcorreo.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclientes_Click(object sender, EventArgs e)
        {
          
            Conexion conexionBD = new Conexion();
            try
            {
                using (MySqlConnection conn = conexionBD.ObtenerConexion())
                {
                    conn.Open();
                    // Consulta para traer los registros
                    string query = "SELECT IdCliente, Nombre, Correo FROM Clientes";

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conn))
                    {
                        DataTable tablaClientes = new DataTable();
                        adaptador.Fill(tablaClientes);

                        // Asignamos los datos al DataGridView (revisa que se llame dgvClientes)
                        dgvclientes.DataSource = tablaClientes;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }
