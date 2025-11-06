using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppDataGridView
{
    public partial class FormIngresos : Form
    {
        public Paciente paciente { get; set; }
        public List<Ingreso> ingresosPaciente { get; set; }
        public Ingreso ingresoEspecifico { get; set; }

        public FormIngresos()
        {
            InitializeComponent();
        }

        private void RefrescarGrid()
        {
            // Limpia el DGV
            dgvIngresos.DataSource = null;

            // Añade los ingresos del paciente a la variable ingresosPaciente
            ingresosPaciente = paciente.Ingresos;

            // Añade los ingresos al DGV
            dgvIngresos.DataSource = ingresosPaciente;

            // Limpia la seleccion del DGV de Pacientes
            dgvIngresos.CurrentCell = null;

        }

        private void FormIngresos_Load(object sender, EventArgs e)
        {
            RefrescarGrid();
            Limpiar();
        }

        private void Limpiar()
        {
            // Limpia datos de los textBox
            txtFechaAlta.Clear();
            txtFechaIngreso.Clear();
            txtHabitacion.Clear();
            txtEspecialidad.Clear();
            txtMotivo.Clear();

            // Limpia la seleccion del DGV 
            dgvIngresos.CurrentCell = null;
        }
        private void Agregar() {
            // Comprobacion de que todos los datos necesarios han sido introducidos.
            if (txtFechaIngreso.Text == "" || txtHabitacion.Text == "" || txtMotivo.Text == "" || txtEspecialidad.Text == "")
            {
                MessageBox.Show("Por favor, rellena todos los campos necesarios antes de añadir el ingreso.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int idNuevo = 1;

                // Comprueba que haya ingresos en el paciente
                if (ingresosPaciente.Count > 0)
                {
                    // Saca el id del último ingreso y le suma 1
                    // La suma será el id del nuevo ingreso
                    idNuevo = (ingresosPaciente.Last().Id + 1);
                }
                else
                {
                    // Si no hay ingresos el id será 1
                    idNuevo = 1;
                }

                // Declara como opcional la variable
                DateTime? fechaAlta = null;

                // Comprueba que hay datos en el textBox de FechaAlta 
                if (txtFechaAlta.Text == "")
                {
                    // Si no hay datos se declara como nulo y se asigna null al ingreso
                    fechaAlta = null;
                }
                else {
                    // Si hay datos, esos datos se pasan a formato fecha y se añaden al ingreso.
                    fechaAlta = DateTime.Parse(txtFechaAlta.Text);
                }

                // Añade nuevo ingreso 
                Ingreso nuevoIngreso = new Ingreso(idNuevo, DateTime.Parse(txtFechaIngreso.Text), fechaAlta,
                    txtMotivo.Text, txtHabitacion.Text, txtEspecialidad.Text);

                paciente.Ingresos.Add(nuevoIngreso);

                // Limpia los datos seleccionados
                RefrescarGrid();
                Limpiar();
            }
        }
        private void Editar() {
            try
            {
                // Comprueba que hay una fila seleccionada
                if (dgvIngresos.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona una persona para editar.");
                }
                else
                {
                    // Declara como opcional la variable
                    DateTime? fechaAlta = null;

                    // Comprueba que hay datos en el textBox de FechaAlta 
                    if (txtFechaAlta.Text == "")
                    {
                        // Si no hay datos se declara como nulo y se asigna null al ingreso
                        fechaAlta = null;
                    }
                    else
                    {
                        // Si hay datos, esos datos se pasan a formato fecha y se añaden al ingreso.
                        fechaAlta = DateTime.Parse(txtFechaAlta.Text);
                    }

                    // Rellena los atributos del ingreso con la información de los textBox
                    ingresoEspecifico.FechaIngreso = DateTime.Parse(txtFechaIngreso.Text);
                    ingresoEspecifico.FechaAlta = fechaAlta;
                    ingresoEspecifico.Motivo = txtMotivo.Text;
                    ingresoEspecifico.Habitacion = txtHabitacion.Text;
                    ingresoEspecifico.Especialidad = txtEspecialidad.Text;

                    // Limpia los datos seleccionados
                    RefrescarGrid();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                // Mensaje de error
                MessageBox.Show("Error al editar el ingreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Eliminar() {
            try
            {
                if (dgvIngresos.CurrentRow != null)
                {
                    // Mostrar advertencia y guarda la respuesta en la variable "respuesta"
                    DialogResult respuesta = MessageBox.Show("¿Seguro que deseas eliminar este ingreso?",
                        "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (respuesta == DialogResult.Yes)
                    {
                        // Guarda el indice seleccionado de la tabla
                        int indice = dgvIngresos.CurrentRow.Index;

                        // Borra el ingreso que corresponde a ese indice
                        ingresosPaciente.RemoveAt(indice);

                        // Limpia las selecciones y los textBox
                        RefrescarGrid();
                        Limpiar();
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona una persona para eliminar.");
                }
            }
            catch (Exception ex)
            {
                // Mensaje de error
                MessageBox.Show("Error al eliminar el ingreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvIngresos_SelectionChanged(object sender, EventArgs e)
        {
            //A partir de la fila seleccionada rellena los textBox con los datos del ingreso
            if (dgvIngresos.CurrentRow != null)
            {
                int index = dgvIngresos.CurrentRow.Index;
                if (index < ingresosPaciente.Count)
                {
                    ingresoEspecifico = ingresosPaciente[index];

                    txtFechaIngreso.Text = ingresoEspecifico.FechaIngreso.ToString();
                    txtFechaAlta.Text = ingresoEspecifico.FechaAlta.ToString();
                    txtMotivo.Text = ingresoEspecifico.Motivo;
                    txtHabitacion.Text = ingresoEspecifico.Habitacion;
                    txtEspecialidad.Text = ingresoEspecifico.Especialidad;

                }
            }
        }

        private void cmdCargar_Click(object sender, EventArgs e)
        {
            Agregar();
        }

        private void cmdEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void cmdEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void toolAgregar_Click(object sender, EventArgs e)
        {
            Agregar();
        }

        private void toolEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void toolEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void menuEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void menuEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void menuAgregar_Click(object sender, EventArgs e)
        {
            Agregar();
        }
    }
}
