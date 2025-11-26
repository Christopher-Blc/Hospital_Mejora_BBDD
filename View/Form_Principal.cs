using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Mejora_BBDD
{


    public partial class Form_Principal : Form
    {
        string cadena = ConfigurationManager.ConnectionStrings["conBD"].ConnectionString;

        DataTable dt = new DataTable();
        private Form_Paciente formPaciente;
        private Form_Ingresos form_ingresos;


        public Form_Principal()
        {
            InitializeComponent();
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
                    dt.Clear();
                    da.Fill(dt);

                }
            }
            catch(Exception ex) 
            {
                MessageBox.Show("Error con la conexion" + ex);

            }

            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = dt;
        }

        public void CargarDummie()
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    MessageBox.Show("Conexion abierta correctamente.");


                    SqlCommand cantPacientesCmd = new SqlCommand("SELECT COUNT(*) FROM Pacientes", conn);
                    int cantidad = (int)cantPacientesCmd.ExecuteScalar();

                    //crear dummie y subirlo solo si la bbdd esta vacia, si no esta vacia , solo varga los datos en el dgv
                    if (cantidad == 0)
                    {
                        //hacemos el sql para añadir un usuario de dummie y le ponemos datos
                        string sqlNewUser = "INSERT INTO Pacientes (Nombre, Apellidos , Edad) VALUES (@nombre , @apellidos , @edad)";
                        SqlCommand newUser = new SqlCommand(sqlNewUser, conn);
                        newUser.Parameters.AddWithValue("@nombre", "chris");
                        newUser.Parameters.AddWithValue("@apellidos", "bolocan");
                        newUser.Parameters.AddWithValue("@edad", 18);

                        //ejectutamos el sql (newUser) y mostramos cuantos se han cargado para comprobar de que todo haya ido bien
                        int filasAfectadas = newUser.ExecuteNonQuery();
                        MessageBox.Show(filasAfectadas + " Dummie cargado correctamente");
                        Refrescar();
                    }
                    else
                    {
                        Refrescar();
                    }


                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error con la conexion" + ex);
            }
        }
        private void Form_Principal_Load(object sender, EventArgs e)
        {


            CargarDummie();
            
            //Cargamos datos de prueba a la lista de pacientes
            //pacientes.Add(new Paciente { Id = contador++, Nombre = "Maria", Apellidos = "Martinez", Edad = 19});
            //dgvPacientes.DataSource = pacientes;

        }

        private void btnHistorial_Click_1(object sender, EventArgs e)
        {
            //si el dgv esta vacio , no deja abrir el formulario de ingresos
            if (dgvPacientes.RowCount == 0)
            {
                MessageBox.Show("No hay ningun paciente");
            }
            else
            {
                int.TryParse(dgvPacientes.CurrentRow.Cells[0].Value.ToString() , out int pacienteId);
                form_ingresos = new Form_Ingresos(pacienteId);
                form_ingresos.ShowDialog();
            }
                
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            formPaciente = new Form_Paciente();
            formPaciente.ShowDialog();
            
        }

        //bien
        private void btnEditar_Click_1(object sender, EventArgs e)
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

                            cmd.Parameters.AddWithValue("@id" , dgvPacientes.CurrentRow.Cells[0].Value);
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

        //bien
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Si se apreta el boton de eliminar y no hay ningun paciente , este if nos
            //controla este "error" avisandonos que la lista esta vacia y no nos deja
            //eliminar este paciente.
            if (dgvPacientes.RowCount == 0)
            {
                MessageBox.Show("No hay ningun paciente para eliminar");
            }
            else 
            {
                
                using(SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    int.TryParse(dgvPacientes.CurrentRow.Cells[0].Value.ToString(), out int pacienteId);

                    //Borramos todos los ingresos de este paciente
                    string sqlDeleteIngreso = "DELETE FROM Ingresos WHERE idPaciente = @id";
                    SqlCommand cmdDeleteIngreso = new SqlCommand(sqlDeleteIngreso, conn);
                    cmdDeleteIngreso.Parameters.AddWithValue("@id", pacienteId);
                    cmdDeleteIngreso.ExecuteNonQuery();

                    //borramos el paciente
                    string sqlDeletePaciente = "DELETE FROM Pacientes WHERE id = @id";
                    SqlCommand cmdDeleteaciente = new SqlCommand(sqlDeletePaciente, conn);
                    cmdDeleteaciente.Parameters.AddWithValue("@id", pacienteId);

                    int filasafectadas = cmdDeleteaciente.ExecuteNonQuery();
                    MessageBox.Show($"Filas afectadas: {filasafectadas}");
                    Refrescar();
                }
               
            }
           
        }

        //bien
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

        //Cuando se focusea el formprincipal osea se cierra otra pantalla , se refresca el dgv
        private void Form_Principal_Activated(object sender, EventArgs e)
        {
            Refrescar();
        }
    }
}

