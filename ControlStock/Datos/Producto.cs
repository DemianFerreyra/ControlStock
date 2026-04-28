using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class DependenciaUso
    {
        public int Id { get ; set; }
        public decimal Gasto { get; set; }
        public Unidad Unidad { get; set; }
    }
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsDigital { get; set; }
        public string RutaArchivo { get; set; }
        public List<string> RutasImagenes { get; set; }
        public Unidad Unidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Multiplicador { get; set; }
        public int CodigoInterno { get; set; }
        public List<string> Tags { get; set; }
        public List<DependenciaUso> Dependencias { get; set; }
        public List<Producto> Variantes { get; set; }
        [JsonIgnore]
        public Producto Padre { get; set; }


        public Producto Clonar(bool esVariante = false)
        {
            Producto copia = new Producto
            {
                Id = Id,
                Nombre = Nombre,
                Descripcion = Descripcion,
                EsDigital = EsDigital,
                RutaArchivo = RutaArchivo,
                RutasImagenes = RutasImagenes?.ToList(),
                Unidad = Unidad,
                Precio = Precio,
                Multiplicador = Multiplicador,
                CodigoInterno = CodigoInterno,
                Tags = Tags?.ToList(),
                Dependencias = Dependencias?.ToList(),
                Variantes = esVariante == false ? Variantes?.ToList() : new List<Producto>()
                //Padre = Padre
            };
            return copia;
        }
        public Producto()
        {
            Id = 0;
            Nombre = "";
            Descripcion = "";
            EsDigital = false;
            RutaArchivo = "";
            RutasImagenes = new List<string>();
            Unidad = Unidad.Unidad;
            Precio = 0m;
            Multiplicador = 2m;
            Tags = new List<string>();
            Dependencias = new List<DependenciaUso>();
            Variantes = new List<Producto>();
        }
        public decimal ObtenerGasto()
        {
            decimal gasto = 0m;
            if(Dependencias != null)
            { 
                foreach (DependenciaUso dep in Dependencias)
                {
                    Dependencia dependencia = BaseDatos.Get().Dependencias.FirstOrDefault(d => d.Id == dep.Id);
                    gasto += Unidades.CalcularGastoPorUnidad(dep.Unidad, dependencia.Unidad, dependencia.Precio, dep.Gasto);
                }
            }
            return gasto;
        }
    }
}
