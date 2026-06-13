using System;

namespace Veterinaria.Modelos
{
    public class Mascota
    {
        // se utilizan propiedades publicas
        // para acceder a los datos desde otros archivos
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public int Edad { get; set; }
        public string Propietario { get; set; }
        public double Peso { get; set; }
    }
}