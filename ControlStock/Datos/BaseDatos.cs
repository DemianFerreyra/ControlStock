using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ControlStock.Datos
{
    public class BaseDatos
    {
        private static BaseDatos _baseDatos { get; set; }
        public List<Producto> Productos { get; set; }
        public List<Dependencia> Dependencias { get; set; }
        public List<string> Tags { get; set; }
        public string RutaBase { get; set; }
        

        public BaseDatos() {
            RutaBase = ConfigurationManager.AppSettings["RutaBase"];
            LeerJson(RutaBase);
        }
        public static BaseDatos Get() {
            if (_baseDatos == null) _baseDatos = new BaseDatos(); 
            return _baseDatos;
        }

        #region Metodos Publicos
        public void GuardarProductos(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string jsonProductos = JsonConvert.SerializeObject(Productos);
                string archivo = Path.Combine(ruta, "Productos.json");
                File.WriteAllText(archivo, jsonProductos);
            }
            else throw new Exception(error);
        }
        public void GuardarDependencias(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string jsonDependencias = JsonConvert.SerializeObject(Dependencias);
                string archivo = Path.Combine(ruta, "Dependencias.json");
                File.WriteAllText(archivo, jsonDependencias);
            }
            else throw new Exception(error);
        }
        #endregion
        #region Metodos Privados
        private void LeerJson(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string archivo = Path.Combine(ruta, "Productos.json");
                string json = File.ReadAllText(archivo);
                Productos = JsonConvert.DeserializeObject<List<Producto>>(json);
                if (Productos == null) Productos = new List<Producto>();

                string archivoDependencias = Path.Combine(ruta, "Dependencias.json");
                string jsonDependencias = File.ReadAllText(archivoDependencias);
                Dependencias = JsonConvert.DeserializeObject<List<Dependencia>>(jsonDependencias);
                if (Dependencias == null) Dependencias = new List<Dependencia>();
            }
            else throw new Exception(error);
        }

        private string ExistenRutas(string ruta)
        {
            string error = "";
            if (Directory.Exists(ruta))
            {
                if (!File.Exists(Path.Combine(ruta, "Productos.json")))
                    error = $"El archivo de productos [{ruta + "\\Productos.json"}] no existe o no se tiene acceso.";


                if (!File.Exists(ruta + "\\Dependencias.json"))
                    error = $"El archivo de dependencias [{ruta + "\\Dependencias.json"}] no existe o no se tiene acceso.";
            }
            else
            {
                if (string.IsNullOrEmpty(ruta))
                    error = $"La ruta de base de datos no fue configurada. Por favor, agreguela al archivo llamado 'App.Config'.";
                else
                    error = $"La ruta de base de datos [{ruta}] no existe o no se tiene acceso.";
            }
            return error;
        }
        #endregion
    }
}
