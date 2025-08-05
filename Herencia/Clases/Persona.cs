using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia.Clases
{
    public  class Persona
    {
        int id;
        private string cedula;
        private string nombre;
        private string apellido;
        private int edad;
        private string color;

        public Persona(int id, string cedula, string nombre, string apellido, int edad, string color)
        {
            this.id = id;
            this.cedula = cedula;
            this.nombre = nombre;
            this.apellido = apellido;
            this.edad = edad;
            this.color = color;
        }

        public int Id { get => id;  }
        public string Cedula { get => cedula; }
        public string Nombre { get => nombre;  }
        public string Apellido { get => apellido;  }
        public int Edad { get => edad;  }
        public string Color { get => color;  }
    }
}
