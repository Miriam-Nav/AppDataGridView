using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppDataGridView
{
    public partial class FormPrincipal : Form
    {
        private List<Paciente> pacientes = new List<Paciente>();
        private int contadorId = 1;

        public FormPrincipal()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            // Acciones al cargar el formulario.
            AgregarIngresos();
            RefrescarGrid();
            Limpiar();
        }
       
        private void AgregarIngresos()
        {
            // Crear pacientes de ejemplo
            pacientes.Add(new Paciente { Id = contadorId++, Nombre = "Antonio", Apellidos = "García", Edad = 18 });
            pacientes.Add(new Paciente { Id = contadorId++, Nombre = "Juan", Apellidos = "Martínez", Edad = 19 });
            pacientes.Add(new Paciente { Id = contadorId++, Nombre = "Rosa", Apellidos = "López", Edad = 17 });
            pacientes.Add(new Paciente { Id = contadorId++, Nombre = "Maria", Apellidos = "Fernández", Edad = 20 });

            // Crear ingresos de ejemplo
            var ingreso1 = new Ingreso(1, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(-5), "Dolor abdominal", "101A", "Gastroenterología");
            var ingreso2 = new Ingreso(1, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-15), "Fractura de brazo", "202B", "Traumatología");
            var ingreso3 = new Ingreso(1, DateTime.Today.AddDays(-7), DateTime.Today.AddDays(-2), "Fiebre alta", "303C", "Pediatría");

            pacientes[0].Ingresos.Add(ingreso1);
            pacientes[1].Ingresos.Add(ingreso2);
            pacientes[2].Ingresos.Add(ingreso3);
        }

        private void RefrescarGrid()
        {
            // Limpia el DGV 
            dgvPersonas.DataSource = null;

            // Añade los pacientes al DGV
            dgvPersonas.DataSource = pacientes;

            // Limpia la seleccion del DGV de Pacientes
            dgvPersonas.CurrentCell = null;

            // Limpia el DGV de Ingresos
            dgvIngresos.DataSource = null;
        }
        
        private void Limpiar() {
            // Limpia datos de los textBox  
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEdad.Clear();

            // Limpia la seleccion del DGV 
            dgvPersonas.CurrentCell = null;
        }

        private void Agregar() {
            try { 
                // Comprobacion de que todos los datos necesarios han sido introducidos.
                if (txtNombre.Text == "" || txtApellidos.Text == "" || txtEdad.Text == "")
                {
                    MessageBox.Show("Por favor, rellena todos los campos correctamente antes de añadir el paciente.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // Crea un Paciente con los datos de los textBox y lo añade a una lista
                    pacientes.Add(new Paciente { Id = contadorId++, Nombre = txtNombre.Text, Apellidos = txtApellidos.Text, Edad = int.Parse(txtEdad.Text) });
                    RefrescarGrid();
                
                    Limpiar();
                }
            }
            catch (Exception e)
            {
                // Mensaje de error
                MessageBox.Show("Error al agregar el paciente: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void Eliminar() {
            try { 
                if (dgvPersonas.CurrentRow != null)
                {
                    // Mostrar advertencia y guarda la respuesta en la variable "respuesta"
                    DialogResult respuesta = MessageBox.Show( "¿Seguro que deseas eliminar este paciente?",
                        "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (respuesta == DialogResult.Yes)
                    {
                        // Guarda el indice seleccionado de la tabla
                        int indice = dgvPersonas.CurrentRow.Index;

                        // Borra el paciente que corresponde a ese indice
                        pacientes.RemoveAt(indice);

                        // Limpia las selecciones y los textBox
                        RefrescarGrid();
                        Limpiar();
                    }
                }
                else
                {
                    // Mensaje que salta cuando no hay persona seleccionada
                    MessageBox.Show("Selecciona una persona para eliminar.");
                }
            }
            catch (Exception e)
            {
                // Mensaje de error
                MessageBox.Show("Error al eliminar el paciente: " + e.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void Editar() {
            
            // Llama al formulario de Pacientes
            var frm = new FormPaciente();
            // Pasa la lista de los pacientes por parametros
            frm.pacientes = pacientes;
            // Muestra el formulario llamado
            frm.ShowDialog();
            // Refresca este formulario cuando el que se ha abierto se cierra 
            RefrescarGrid();
            Limpiar();
        }

        private void dgvPersonas_SelectionChanged(object sender, EventArgs e)
        {
            // Comprueba si hay fila seleccionada
            if (dgvPersonas.CurrentRow != null)
            {
                // Guarda el indice de la fila.
                int index = dgvPersonas.CurrentRow.Index;

                // Comprueba que el indice esté dentro no sea mayor a la cantidad de pacientes
                if (index < pacientes.Count)
                {
                    // Extrae el paciente que corresponde al indice seleccionado
                    Paciente pacienteSel = pacientes[index];

                    // Rellena los textBox con los campos del paciente
                    txtNombre.Text = pacienteSel.Nombre;
                    txtApellidos.Text = pacienteSel.Apellidos;
                    txtEdad.Text = pacienteSel.Edad.ToString();

                    // Muestra los ingresos del paciente en el dgvIngresos
                    dgvIngresos.DataSource = null;
                    dgvIngresos.DataSource = pacienteSel.Ingresos;
                }
            }
        }

        private void cmdEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        private void cmdEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void cmdCargar_Click(object sender, EventArgs e)
        {
            Agregar();
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Agregar();
        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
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
    }
}
