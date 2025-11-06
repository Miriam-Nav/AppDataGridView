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
    public partial class FormPaciente : Form
    {
        public List<Paciente> pacientes { get; set; }
        public Paciente pacienteSeleccionado { get; set; }
        public FormPaciente()
        {
            InitializeComponent();
        }

        private void RefrescarGrid()
        {
            // Limpia el DGV
            dgvPacientes.DataSource = null;

            // Añade los pacientes al DGV
            dgvPacientes.DataSource = pacientes;

            // Limpia la seleccion del DGV de Pacientes
            dgvPacientes.CurrentCell = null;
        }

        private void Limpiar()
        {
            // Limpia datos de los textBox
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();

            // Limpia la seleccion del DGV 
            dgvPacientes.CurrentCell = null;
        }

        private void FormPaciente_Load(object sender, EventArgs e)
        {
            RefrescarGrid();
            Limpiar();
        }

        private void EditarIngresos() {

            // Comprueba que un paciente se ha seleccionado
            if (dgvPacientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un paciente para editar sus ingresos.");
            }
            else
            {
                // Guarda el indice de la fila deleccionada.
                int index = dgvPacientes.CurrentRow.Index;

                // Llama al formulario de Ingresos
                var frm = new FormIngresos();
                // Pasa el paciente seleccionado por el indice al formulario de Ingresos
                frm.paciente = pacientes[index];
                // Muestra el formulario llamado
                frm.ShowDialog();
                // Refresca este formulario cuando el que se ha abierto se cierra 
                RefrescarGrid();
                Limpiar();
            }
        }

        private void Editar() {

            try
            {
                // Comprueba que hay una fila seleccionada
                if (dgvPacientes.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona una persona para editar.");
                }
                else
                {
                    // Guarda el indice seleccionado de la tabla
                    int index = dgvPacientes.CurrentRow.Index;

                    // Extrae el paciente que corresponde al indice seleccionado
                    pacienteSeleccionado = pacientes[index];

                    // Rellena los atributos del paciente con la información de los textBox
                    pacienteSeleccionado.Nombre = txtNombre.Text;
                    pacienteSeleccionado.Apellidos = txtApellidos.Text;
                    pacienteSeleccionado.Edad = int.Parse(txtEdad.Text);

                    // Limpia los datos seleccionados
                    RefrescarGrid();
                    Limpiar();
                }

            }
            catch (Exception ex)
            {
                // Mensaje de error
                MessageBox.Show("Error al editar el formulario de ingresos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            //A partir de la fila seleccionada rellena los textBox con los datos del paciente
            if (dgvPacientes.CurrentRow != null)
            {
                int index = dgvPacientes.CurrentRow.Index;
                if (index < pacientes.Count)
                {
                    pacienteSeleccionado = pacientes[index];
                    txtNombre.Text = pacienteSeleccionado.Nombre;
                    txtApellidos.Text = pacienteSeleccionado.Apellidos;
                    txtEdad.Text = pacienteSeleccionado.Edad.ToString();

                }
            }
        }
    
        private void cmdEditarIngresos_Click(object sender, EventArgs e)
        {
            EditarIngresos();
        }

        private void cmdEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void cmdLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar(); 
        }

        private void toolLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void toolEditarIngresos_Click(object sender, EventArgs e)
        {
            EditarIngresos();
        }

        private void toolEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void editarIngresosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EditarIngresos();
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void limpiarStripMenuItem_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
