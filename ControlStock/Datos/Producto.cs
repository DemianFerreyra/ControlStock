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
        public decimal GastoPrecio { get; set; }
        public DateTime Fecha { get; set; } 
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
        public bool EsVariante { get; set; }
        [JsonIgnore]
        public string Mensaje { get; set; }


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
                Dependencias = Dependencias?
    .Select(d => new DependenciaUso
    {
        Id = d.Id,
        Gasto = d.Gasto,
        Unidad = d.Unidad,
        GastoPrecio = d.GastoPrecio,
        Fecha = d.Fecha
    })
    .ToList(),
                Variantes = esVariante == false
    ? Variantes?.Select(v => v.Clonar(true)).ToList()
    : new List<Producto>(),
                EsVariante = esVariante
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
            EsVariante = false;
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
        public void ObtenerDiferenciasPrecios()
        {
            List<Dependencia> dependencias = BaseDatos.Get().Dependencias;

            foreach (Dependencia dependencia in dependencias)
            {
                bool cargada = Dependencias.Any(d => d.Id == dependencia.Id);
                if (cargada && Dependencias.First(d => d.Id == dependencia.Id).Fecha != DateTime.MinValue && dependencia.Fecha != DateTime.MinValue && Dependencias.First(d => d.Id == dependencia.Id).Fecha < dependencia.Fecha)
                {
                    Mensaje += $"La dependencia {dependencia.Nombre} cambio de precio. Revisar {Environment.NewLine}";
                }
            }
        }
        public void ActualizarPrecios(out string mensaje)
        {
            mensaje = "";
            List<Dependencia> dependencias = BaseDatos.Get().Dependencias;

            decimal diferencia = 0m;
            foreach (Producto variante in Variantes)
            {
                decimal gastoActualizado = 0m;

                foreach (DependenciaUso dependenciaVariante in variante.Dependencias)
                {
                    Dependencia dep = dependencias.FirstOrDefault(d => d.Id == dependenciaVariante.Id);

                    if (dep != null
                        && dep.Fecha != DateTime.MinValue
                        && dependenciaVariante.Fecha != DateTime.MinValue
                        && dep.Fecha > dependenciaVariante.Fecha)
                    {
                        decimal gastoNuevo = Unidades.CalcularGastoPorUnidad(
                            dependenciaVariante.Unidad,
                            dep.Unidad,
                            dep.Precio,
                            dependenciaVariante.Gasto
                        );

                        decimal gastoAnterior = dependenciaVariante.GastoPrecio;
                        decimal diff = gastoNuevo - gastoAnterior;
                        if (diff != 0)
                            mensaje += $"Variante [{variante.Nombre}] - {dep.Nombre} antes: [{gastoAnterior.ToString("N2")}] - ahora: [{gastoNuevo.ToString("N2")}] {Environment.NewLine}";
                        
                        diferencia += diff;

                        dependenciaVariante.GastoPrecio = gastoNuevo;
                        dependenciaVariante.Fecha = DateTime.Now;

                        gastoActualizado += diff;
                    }
                    else
                    {
                        //gastoActualizado += dependenciaVariante.GastoPrecio;
                    }
                }

                variante.Precio += gastoActualizado;
            }



            decimal gastoActualizadoProducto = 0m;
            foreach (DependenciaUso dependenciaProducto in Dependencias)
            {

                Dependencia dep = dependencias.FirstOrDefault(d => d.Id == dependenciaProducto.Id);
                if (dep != null
                        && dep.Fecha != DateTime.MinValue
                        && dependenciaProducto.Fecha != DateTime.MinValue
                        && dep.Fecha > dependenciaProducto.Fecha)
                {
                    decimal gastoNuevo = Unidades.CalcularGastoPorUnidad(
                        dependenciaProducto.Unidad,
                        dep.Unidad,
                        dep.Precio,
                        dependenciaProducto.Gasto
                    );

                    decimal gastoAnterior = dependenciaProducto.GastoPrecio;
                    decimal diff = gastoNuevo - gastoAnterior;
                    diferencia += diff;
                    if (diff != 0)
                        mensaje += $"Producto principal - {dep.Nombre} antes: [{gastoAnterior.ToString("N2")}] - ahora: [{gastoNuevo.ToString("N2")}] {Environment.NewLine}";

                    dependenciaProducto.GastoPrecio = gastoNuevo;
                    dependenciaProducto.Fecha = DateTime.Now;

                    gastoActualizadoProducto += diff;
                }
                else
                {
                    //gastoActualizadoProducto += dependenciaProducto.GastoPrecio;
                }
            }
            Precio += gastoActualizadoProducto;
        }
    }
}
