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

            //Selecciono una fila
            if (dgvPacientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un paciente para editar sus ingresos.");
            }
            else
            {
                int index = dgvPacientes.CurrentRow.Index;
                // Pasar datos por parametros
                var frm = new FormIngresos();
                frm.paciente = pacientes[index];
                frm.ShowDialog();
            }
        }

        private void Editar() {

            try
            {
                //Selecciono una fila
                if (dgvPacientes.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona una persona para editar.");
                }
                else
                {
                    int index = dgvPacientes.CurrentRow.Index;
                    pacienteSeleccionado = pacientes[index];
                    pacienteSeleccionado.Nombre = txtNombre.Text;
                    pacienteSeleccionado.Apellidos = txtApellidos.Text;
                    pacienteSeleccionado.Edad = int.Parse(txtEdad.Text);
                    RefrescarGrid();
                    Limpiar();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar el formulario de ingresos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            //A partir de la fila seleccionada rellena los textbox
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
