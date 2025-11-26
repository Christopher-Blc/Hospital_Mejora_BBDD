using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Mejora_BBDD
{
    public partial class Form_Paciente : Form
    {

        private DataTable dtPacientes;
        string cadena = ConfigurationManager.ConnectionStrings["conBD"].ConnectionString;


        //cambiamos el constructor para que reciba la lista de pacientes del form principal
        public Form_Paciente()
        {
            InitializeComponent();
            dtPacientes = new DataTable();

        }

        //en el load , asignamos el datasource del dgv a la lista de pacientes recibida
        //y inicializamos el contador para que continue desde el id mayor de la lista
        private void Form_Paciente_Load(object sender, EventArgs e)
        {
            //dgvPacientes.DataSource = listaPacientes;
            Refrescar();

        }


        public void Refrescar()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    //cargar datos en dgv
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Pacientes", conn);

                    //el dataAdapter puntea los datos de la BBDD a visual studio y carga sus datos al dt.
                    //despues asignamos los datos del datatable al dgv
                    dtPacientes.Clear();
                    da.Fill(dtPacientes);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error con la conexion" + ex);

            }

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = dtPacientes;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            //comprobamos si hay algun paciente para editar o no
            if (dgvPacientes.RowCount == 0)
            {
                MessageBox.Show("No hay ningun paciente para editar");
            }
            else
            {
                string nombre = txtNombre.Text;
                string apellidos = txtApellidos.Text;

                //comprobamos que no haya campos vacios
                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidos) || string.IsNullOrWhiteSpace(txtEdad.Text))
                {
                    MessageBox.Show("Por favor , rellene todos los campos.");
                }
                else
                {
                    //verificamos que la edad sea un numero
                    if (int.TryParse(txtEdad.Text, out int edad))
                    {
                        using (SqlConnection conn = new SqlConnection(cadena))
                        {
                            conn.Open();


                            string sql = "UPDATE Pacientes SET Nombre = @nombre , Apellidos = @apellidos , Edad = @edad  WHERE ID = @id";
                            SqlCommand cmd = new SqlCommand(sql, conn);

                            cmd.Parameters.AddWithValue("@id", dgvPacientes.CurrentRow.Cells[0].Value);
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@apellidos", apellidos);
                            cmd.Parameters.AddWithValue("@edad", edad);

                            int filasAfectadas = cmd.ExecuteNonQuery();
                            MessageBox.Show($"Paciente con id {dgvPacientes.CurrentRow.Cells[0].Value} editado correctamente.");
                        }

                        Refrescar();

                    }
                    else
                    {
                        MessageBox.Show("La edad tiene que ser un numero");
                    }

                }


            }
        }

        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {

            if (dgvPacientes.CurrentRow == null)
            {
                // Paciente pacienteSel = (Paciente)dgvPacientes.CurrentRow.DataBoundItem;
            }
            else
            {
                txtNombre.Text = dgvPacientes.CurrentRow.Cells[1].Value.ToString();//Nombre
                txtApellidos.Text = dgvPacientes.CurrentRow.Cells[2].Value.ToString();//Apellido
                txtEdad.Text = dgvPacientes.CurrentRow.Cells[3].Value.ToString();//edad

            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            string nombre = txtNombre.Text;
            string apellidos = txtApellidos.Text;

            //Comprobamos que no hayan campos vacios
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidos) || string.IsNullOrWhiteSpace(txtEdad.Text))
            {

                MessageBox.Show("Por favor , rellene todos los campos.");
            }
            else
            {   //Verificamis que la edad sea un numero
                if (int.TryParse(txtEdad.Text, out int edad))
                {
                    using(SqlConnection conn = new SqlConnection(cadena))
                    {
                        conn.Open();
                        string sqlAgregar = "INSERT INTO Pacientes (Nombre, Apellidos, Edad) VALUES (@nombre, @apellidos, @edad)";
                        SqlCommand cmdAgregar = new SqlCommand(sqlAgregar, conn);
                        cmdAgregar.Parameters.AddWithValue("@nombre", nombre);
                        cmdAgregar.Parameters.AddWithValue("@apellidos", apellidos);
                        cmdAgregar.Parameters.AddWithValue("@edad", edad);
                        cmdAgregar.ExecuteNonQuery();
                    }
                    MessageBox.Show("Paciente agregado correctamente.");
                    Refrescar();

                }
                else
                {
                    MessageBox.Show("La edad tiene que ser un numero");

                }
            }

        }

       
    }
}
