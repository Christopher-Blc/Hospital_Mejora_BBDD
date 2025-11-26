using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Mejora_BBDD
{ 

    public partial class Form_Ingresos : Form
    {
        private int idPaciente;
        string cadena = ConfigurationManager.ConnectionStrings["conBD"].ConnectionString;
        DataTable dtIngresos;
        //private int contadorIngresos;

        //Modificamos el constructor para que reciba un paciente 
        public Form_Ingresos(int idPaciente)
        {
            InitializeComponent();
            this.idPaciente = idPaciente;
            dtIngresos = new DataTable();
        }

        public void Limpiar()
        {
            txtEspecialidad.Clear();
            txtMotivo.Clear();
            txtHabitacion.Clear();
        }

        public void Refrescar()
        {
            try
            {

                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    string sqlSelectAll = "SELECT * FROM Ingresos WHERE idPaciente = @paciente";
                    SqlCommand cmdSelectAll = new SqlCommand(sqlSelectAll, conn);
                    cmdSelectAll.Parameters.AddWithValue("@paciente", idPaciente);

                    SqlDataAdapter da = new SqlDataAdapter(cmdSelectAll);

                    dtIngresos.Clear();
                    da.Fill(dtIngresos);
                }
                dgvIngresos.DataSource = null;
                dgvIngresos.DataSource = dtIngresos;

            } catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");

            }
        }

        //Load
        private void Form_Ingresos_Load(object sender, EventArgs e)
        {
            Refrescar();

        }



        //Editar
        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Si se apreta el boton de editar y no hay ningun ingreso , este if nos
            //controla este "error" avisando que la lista esta vacia y no nos deja
            //editar este ingreso.
            if (dgvIngresos.Rows.Count == 0)
            {
                MessageBox.Show("No hay ningun ingreso para editar");
            }
            else
            {

                int.TryParse(dgvIngresos.CurrentRow.Cells[0].Value.ToString(), out int idIngreso);
                DateTime fechaAlta = dtpAlta.Value;
                DateTime fechaIngreso = dtpIngreso.Value;
                string habitacion = txtHabitacion.Text;
                string motivo = txtMotivo.Text;
                string especialidad = txtEspecialidad.Text;

                try
                {

                    //Comprobamos que no hayan campos vacios
                    if (string.IsNullOrWhiteSpace(habitacion) || string.IsNullOrWhiteSpace(motivo) || string.IsNullOrWhiteSpace(especialidad))
                    {
                        MessageBox.Show("has dejado algun campo vacio");
                    }
                    else if (fechaAlta < fechaIngreso)
                    {
                        //si la fecha de alta es anterior a la de ingreso , sacamos un mensaje de error
                        MessageBox.Show("La fecha de alta no puede ser anterior a la fecha de ingreso");
                    }
                    else
                    {
                        //con este ifelse comprobamos si el checkbox de fecha de alta esta seleccionado
                        //si esta seleccionado , editamos la fecha de alta y sino no la añadimos al ingreso 
                        if (dtpAlta.Checked)
                        {
                            using (SqlConnection conn = new SqlConnection(cadena))
                            {
                                conn.Open();
                                string sql = "UPDATE Ingresos SET idPaciente = @idPaciente,FechaIngreso = @fechaIngreso,FechaAlta = @fechaAlta, Motivo = @motivo,Habitacion = @habitacion, Especialidad = @especialidad WHERE id = @idIngreso";

                                SqlCommand cmd = new SqlCommand(sql, conn);

                                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);
                                cmd.Parameters.AddWithValue("@fechaIngreso", fechaIngreso);
                                cmd.Parameters.AddWithValue("@fechaAlta", fechaAlta);
                                cmd.Parameters.AddWithValue("@motivo", motivo);
                                cmd.Parameters.AddWithValue("@habitacion", habitacion);
                                cmd.Parameters.AddWithValue("@especialidad", especialidad);
                                cmd.Parameters.AddWithValue("@idIngreso", idIngreso);

                                cmd.ExecuteNonQuery();
                            }

                            Refrescar();
                        }
                        else
                        {
                            using (SqlConnection conn = new SqlConnection(cadena))
                            {
                                conn.Open();
                                string sql = "UPDATE Ingresos SET idPaciente = @idPaciente,FechaIngreso = @fechaIngreso, Motivo = @motivo,Habitacion = @habitacion, Especialidad = @especialidad WHERE id = @idIngreso";

                                SqlCommand cmd = new SqlCommand(sql, conn);

                                cmd.Parameters.AddWithValue("@idPaciente", idPaciente);
                                cmd.Parameters.AddWithValue("@fechaIngreso", fechaIngreso);
                                //cmd.Parameters.AddWithValue("@fechaAlta", fechaAlta);
                                cmd.Parameters.AddWithValue("@motivo", motivo);
                                cmd.Parameters.AddWithValue("@habitacion", habitacion);
                                cmd.Parameters.AddWithValue("@especialidad", especialidad);
                                cmd.Parameters.AddWithValue("@idIngreso", idIngreso);

                                cmd.ExecuteNonQuery();
                            }

                            Refrescar();
                        }
                       
                    }
                   

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex);
                }
                
                
            }

        }

        //Cada vez que el usuario selecciona una fila , cargamos los datos del ingreso a los textboxes 
        private void dgvIngresos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIngresos.CurrentRow == null)
            {
                
            }
            else
            {
                DataGridViewRow ingSelecionado = dgvIngresos.CurrentRow;

                dtpAlta.Text = ingSelecionado.Cells[3].Value.ToString();
                dtpIngreso.Text = ingSelecionado.Cells[2].Value.ToString();
                txtHabitacion.Text = ingSelecionado.Cells[5].Value.ToString();
                txtMotivo.Text = ingSelecionado.Cells[4].Value.ToString();
                txtEspecialidad.Text = ingSelecionado.Cells[6].Value.ToString();
            }
                
            
        }

        //Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {

            //en teoria no haria falta el try catch pero lo dejo por si acaso como antes...
            try
            {       
                    DateTime fechaAlta = dtpAlta.Value;
                    DateTime fechaIngreso = dtpIngreso.Value;
                    string habitacion = txtHabitacion.Text.ToString();
                    string motivo = txtMotivo.Text.ToString();
                    string especialidad = txtEspecialidad.Text.ToString();

                //Comprobamos que no hayan campos vacios
                if (string.IsNullOrWhiteSpace(habitacion) || string.IsNullOrWhiteSpace(motivo) || string.IsNullOrWhiteSpace(especialidad))
                {
                    MessageBox.Show("has dejado algun campo vacio");
                }
                else 
                {
                    //añadimos el ingreso sin fecha de alta ya que al agregar un usuario
                    //este no tiene fecha de alta aun
                    using (SqlConnection conn = new SqlConnection(cadena))
                    {
                        conn.Open();

                        string sql = "INSERT INTO Ingresos (idPaciente, FechaIngreso, FechaAlta, Motivo, Habitacion, Especialidad) VALUES (@idPaciente, @fechaIngreso, @fechaAlta, @motivo, @habitacion, @especialidad)";
                        SqlCommand cmd = new SqlCommand(sql, conn);

                        cmd.Parameters.AddWithValue("@idPaciente", idPaciente); 
                        cmd.Parameters.AddWithValue("@fechaIngreso", fechaIngreso);
                        cmd.Parameters.AddWithValue("@fechaAlta", DBNull.Value);
                        cmd.Parameters.AddWithValue("@motivo", motivo);
                        cmd.Parameters.AddWithValue("@habitacion", habitacion);
                        cmd.Parameters.AddWithValue("@especialidad", especialidad);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Ingreso agregado correctamente.");
                    Refrescar();
                    
                }
                Limpiar();



            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Si se apreta el boton de eliminar y no hay ningun ingreso , este if nos
            //controla este "error" avisandonos que la lista esta vacia y no nos deja 
            //eliminar este ingreso.

            if (dgvIngresos.RowCount == 0)
            {
                MessageBox.Show("No hay ningun ingreso para eliminar");
                
            }
            else
            {
                try
                {
                    int.TryParse(dgvIngresos.CurrentRow.Cells[0].Value.ToString(), out int idIngreso);
                    using (SqlConnection conn = new SqlConnection(cadena))
                    {
                        conn.Open();

                        string sql = "DELETE FROM Ingresos WHERE id = @id";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", idIngreso);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Ingreso eliminado correctamente.");
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
                
                Refrescar();
                Limpiar();
            }

        }
    }
}
