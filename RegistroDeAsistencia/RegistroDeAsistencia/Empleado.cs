using System;
using System.Collections.Generic;
using System.Text;

namespace RegistroDeAsistencia
{
    internal class Empleado
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }    
        public int DiasTrabajados { get; set; } 


        public Empleado(string nombre, string apellido, int diasTrabajados)
        {
            Nombre = nombre;
            Apellido = apellido;
            DiasTrabajados = diasTrabajados;
        }

        public void RegistrarDiaTrabajado()
        {
            DiasTrabajados++;
        }

        public string MostrarResumen()
        {
            return $"Empleado:{Nombre}{Apellido}, Días Trabajados: {DiasTrabajados}";
        }
    }
}
