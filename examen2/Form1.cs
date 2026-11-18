using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace examen2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNAGRGAR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textnombre.Text) || string.IsNullOrWhiteSpace(textprecio.Text) || string.IsNullOrWhiteSpace(textcantidad.Text))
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
                    string query = "INSERT INTO Producto (Nombre, Precio, Cantidad, CodigoCategoria) VALUES (@nombre, @precio, @cantidad, 1)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", textnombre.Text);
                        cmd.Parameters.AddWithValue("@precio", Convert.ToDecimal(textprecio.Text));
                        cmd.Parameters.AddWithValue("@cantidad", Convert.ToInt32(textcantidad.Text));
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("¡Producto agregado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textnombre.Clear();
                    textprecio.Clear();
                    textcantidad.Clear();
                    textcodigo.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTNMOSTRAR_Click(object sender, EventArgs e)
        {
            Conexion conexionBD = new Conexion();
            try
            {
                using (MySqlConnection conn = conexionBD.ObtenerConexion())
                {
                    conn.Open();
                    string query = "SELECT Codigo, Nombre, Precio, Cantidad, CodigoCategoria FROM Producto";

                    using (MySqlDataAdapter adaptador = new MySqlDataAdapter(query, conn))
                    {
                        DataTable tablaProductos = new DataTable();
                        adaptador.Fill(tablaProductos);
                        dgvproductos.DataSource = tablaProductos;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BTNELIMINAR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textcodigo.Text))
            {
                MessageBox.Show("Por favor, ingrese el código del producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de que desea eliminar este producto?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.Yes)
            {
                Conexion conexionBD = new Conexion();
                try
                {
                    using (MySqlConnection conn = conexionBD.ObtenerConexion())
                    {
                        conn.Open();
                        string query = "DELETE FROM Producto WHERE Codigo = @codigo";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@codigo", Convert.ToInt32(textcodigo.Text));
                            int filas = cmd.ExecuteNonQuery();

                            if (filas > 0)
                            {
                                MessageBox.Show("Producto eliminado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                textcodigo.Clear();
                                BTNMOSTRAR_Click(sender, e);
                            }
                            else
                            {
                                MessageBox.Show("No se encontró ningún producto con ese código.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        }
    }

