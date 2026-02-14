using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class Unidades
    {
        private static readonly Dictionary<Unidad, decimal> Factores =
    new Dictionary<Unidad, decimal>()
{
    { Unidad.Kilogramo, 1000m },
    { Unidad.Gramo, 1m },
    { Unidad.Miligramo, 0.001m },

    { Unidad.Litro, 1000m },
    { Unidad.Mililitro, 1m }
};
        public static decimal CalcularGastoPorUnidad(
    Unidad unidadProducto,      // unidad del gasto
    Unidad unidadDependencia,   // unidad del precio
    decimal precio,
    decimal gasto)
        {
            if (unidadDependencia == Unidad.Porcentaje || unidadProducto == Unidad.Porcentaje)
                return precio * (gasto / 100m);

            if (unidadDependencia == Unidad.Unidad || unidadProducto == Unidad.Unidad)
                return precio * gasto;

            decimal gastoConvertido =
                gasto * (Factores[unidadProducto] / Factores[unidadDependencia]);

            return precio * gastoConvertido;
        }
    }
    public enum Unidad
    {
        Unidad,
        Kilogramo,
        Gramo,
        Miligramo,
        Litro,
        Mililitro,
        Porcentaje
    }
}
