using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppDataGridView
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public int Edad { get; set; }
        public List<Ingreso> Ingresos { get; set; } = new List<Ingreso>();

        public Paciente(int id, string nombre, string apellidos, int edad, Ingreso ingresos) { 
            this.Id = id;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
            this.Edad = edad;
            Ingresos.Add(ingresos);
        }

        public Paciente() { }

        public void mostrarIngresos() { 
            
        }
    }
}
