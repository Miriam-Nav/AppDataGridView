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
            txtFechaAlta.Clear();
            txtFechaIngreso.Clear();
            txtHabitacion.Clear();
            txtEspecialidad.Clear();
            txtMotivo.Clear();
            dgvIngresos.CurrentCell = null;
        }
        private void Agregar() {
            if (txtFechaIngreso.Text == "" || txtHabitacion.Text == "" || txtMotivo.Text == "" || txtEspecialidad.Text == "")
            {
                MessageBox.Show("Por favor, rellena todos los campos necesarios antes de añadir el ingreso.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int idNuevo = 1;

                if (ingresosPaciente.Count > 0)
                {
                    idNuevo = (ingresosPaciente.Last().Id + 1);
                }
                else
                {
                    idNuevo = 1;
                }

                DateTime? fechaAlta = null;

                if (txtFechaAlta.Text == "")
                {
                    fechaAlta = null;
                }
                else {
                    fechaAlta = DateTime.Parse(txtFechaAlta.Text);
                }

                 Ingreso nuevoIngreso = new Ingreso(idNuevo, DateTime.Parse(txtFechaIngreso.Text), fechaAlta,
                    txtMotivo.Text, txtHabitacion.Text, txtEspecialidad.Text);

                paciente.Ingresos.Add(nuevoIngreso);

                RefrescarGrid();
                Limpiar();
            }
        }
        private void Editar() {
            try
            {
                //Selecciono una fila
                if (dgvIngresos.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona una persona para editar.");
                }
                else
                {
                    DateTime? fechaAlta = null;

                    if (txtFechaAlta.Text == "")
                    {
                        fechaAlta = null;
                    }
                    else
                    {
                        fechaAlta = DateTime.Parse(txtFechaAlta.Text);
                    }

                    ingresoEspecifico.FechaIngreso = DateTime.Parse(txtFechaIngreso.Text);
                    ingresoEspecifico.FechaAlta = fechaAlta;
                    ingresoEspecifico.Motivo = txtMotivo.Text;
                    ingresoEspecifico.Habitacion = txtHabitacion.Text;
                    ingresoEspecifico.Especialidad = txtEspecialidad.Text;

                    RefrescarGrid();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el ingreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Eliminar() {
            try
            {
                if (dgvIngresos.CurrentRow != null)
                {
                    DialogResult respuesta = MessageBox.Show(
                        "¿Seguro que deseas eliminar este ingreso?",
                        "Confirmar eliminación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (respuesta == DialogResult.Yes)
                    {
                        int indice = dgvIngresos.CurrentRow.Index;
                        ingresosPaciente.RemoveAt(indice);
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
                MessageBox.Show("Error al eliminar el ingreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void dgvIngresos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIngresos.CurrentRow != null)
            {
                int index = dgvIngresos.CurrentRow.Index;
                if (index < ingresosPaciente.Count) { 
                    ingresoEspecifico = ingresosPaciente[index];

                    txtFechaIngreso.Text = ingresoEspecifico.FechaIngreso.ToString();
                    txtFechaAlta.Text = ingresoEspecifico.FechaAlta.ToString();
                    txtMotivo.Text = ingresoEspecifico.Motivo;
                    txtHabitacion.Text = ingresoEspecifico.Habitacion;
                    txtEspecialidad.Text = ingresoEspecifico.Especialidad;

                }
            }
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
