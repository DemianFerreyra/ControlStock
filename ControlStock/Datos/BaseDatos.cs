using Costify.Datos;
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
        public ConfiguracionEmpresa ConfiguracionEmpresa { get; set; }
        public List<Producto> Productos { get; set; }
        public List<Dependencia> Dependencias { get; set; }
        public List<Cupon> Cupones {  get; set; }
        public List<string> Tags { get; set; }
        public string RutaBase { get; set; }
        

        public BaseDatos() {
            RutaBase = ConfigurationManager.AppSettings["RutaBase"];
            try
            {
                LeerJson(RutaBase);
            }
            catch 
            {

            }
        }
        public static BaseDatos Get() {
            if (_baseDatos == null) _baseDatos = new BaseDatos(); 
            return _baseDatos;
        }

        #region Metodos Publicos
        public void CrearRutas(string ruta, out string error)
        {
            error = "";
            if (Directory.Exists(ruta))
            {
                if (!File.Exists(Path.Combine(ruta, "ConfiguracionEmpresa.json")))
                {
                    File.WriteAllText(Path.Combine(ruta, "ConfiguracionEmpresa.json"), "");
                }
                if (!File.Exists(Path.Combine(ruta, "Productos.json")))
                {
                    File.WriteAllText(Path.Combine(ruta, "Productos.json"), "");
                }
                if (!File.Exists(Path.Combine(ruta, "Dependencias.json")))
                {
                    File.WriteAllText(Path.Combine(ruta, "Dependencias.json"), "");
                }
                if (!File.Exists(Path.Combine(ruta, "Tags.json")))
                {
                    File.WriteAllText(Path.Combine(ruta, "Tags.json"), "");
                }
                if (!File.Exists(Path.Combine(ruta, "Cupones.json")))
                {
                    File.WriteAllText(Path.Combine(ruta, "Cupones.json"), "");
                }
                if (!Directory.Exists(Path.Combine(ruta, "Pedidos")))
                {
                    Directory.CreateDirectory(Path.Combine(ruta, "Pedidos"));
                }
                if (!Directory.Exists(Path.Combine(ruta, "Productos")))
                {
                    Directory.CreateDirectory(Path.Combine(ruta, "Productos"));
                }
            }
            else
            {
                if (string.IsNullOrEmpty(ruta))
                    error = $"La ruta de base de datos no fue configurada. Por favor, agreguela al archivo llamado 'App.Config'.";
                else
                    error = $"La ruta de base de datos [{ruta}] no existe o no se tiene acceso.";
            }
        }
        public void GuardarConfiguracion(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string jsonEmpresa = JsonConvert.SerializeObject(ConfiguracionEmpresa);
                string archivo = Path.Combine(ruta, "ConfiguracionEmpresa.json");
                File.WriteAllText(archivo, jsonEmpresa);
            }
            else throw new Exception(error);
        }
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
        public void GuardarTags(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string jsonTags = JsonConvert.SerializeObject(Tags);
                string archivo = Path.Combine(ruta, "Tags.json");
                File.WriteAllText(archivo, jsonTags);
            }
            else throw new Exception(error);
        }
        public void GuardarPedido(Pedido pedido, string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                ruta = Path.Combine(ruta, "Pedidos");
                List<Pedido> pedidosFecha = new List<Pedido>();

                string archivo = Path.Combine(ruta, $"{DateTime.Now.ToString("yyMMdd")}.json");
                if (File.Exists(archivo))
                {
                    string contenido = File.ReadAllText(archivo);
                    pedidosFecha = JsonConvert.DeserializeObject<List<Pedido>>(contenido);
                }
                pedidosFecha.Add(pedido);
                string jsonPedido = JsonConvert.SerializeObject(pedidosFecha);
                File.WriteAllText(archivo, jsonPedido);
            }
            else throw new Exception(error);
        }
        public void GuardarCupones(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string jsonCupones = JsonConvert.SerializeObject(Cupones);
                string archivo = Path.Combine(ruta, "Cupones.json");
                File.WriteAllText(archivo, jsonCupones);
            }
            else throw new Exception(error);
        }
        public void LeerJson(string ruta)
        {
            string error = ExistenRutas(ruta);
            if (string.IsNullOrWhiteSpace(error))
            {
                string archivoEmpresa = Path.Combine(ruta, "ConfiguracionEmpresa.json");
                string jsonEmpresa = File.ReadAllText(archivoEmpresa);
                ConfiguracionEmpresa = JsonConvert.DeserializeObject<ConfiguracionEmpresa>(jsonEmpresa);
                if (ConfiguracionEmpresa == null) ConfiguracionEmpresa = new ConfiguracionEmpresa();

                string archivo = Path.Combine(ruta, "Productos.json");
                string json = File.ReadAllText(archivo);
                Productos = JsonConvert.DeserializeObject<List<Producto>>(json);
                if (Productos == null) Productos = new List<Producto>();

                string archivoDependencias = Path.Combine(ruta, "Dependencias.json");
                string jsonDependencias = File.ReadAllText(archivoDependencias);
                Dependencias = JsonConvert.DeserializeObject<List<Dependencia>>(jsonDependencias);
                if (Dependencias == null) Dependencias = new List<Dependencia>();

                string archivoTags = Path.Combine(ruta, "Tags.json");
                string jsonTags = File.ReadAllText(archivoTags);
                Tags = JsonConvert.DeserializeObject<List<string>>(jsonTags);
                if (Tags == null) Tags = new List<string>();

                string archivoCupones = Path.Combine(ruta, "Cupones.json");
                string jsonCupones = File.ReadAllText(archivoCupones);
                Cupones = JsonConvert.DeserializeObject<List<Cupon>>(jsonCupones);
                if (Cupones == null) Cupones = new List<Cupon>();
            }
            else throw new Exception(error);
        }
        #endregion
        #region Metodos Privados
        private string ExistenRutas(string ruta)
        {
            string error = "";
            if (Directory.Exists(ruta))
            {
                if (!File.Exists(Path.Combine(ruta, "ConfiguracionEmpresa.json")))
                    error += $"El archivo de configuracion [{ruta + "\\ConfiguracionEmpresa.json"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!File.Exists(Path.Combine(ruta, "Productos.json")))
                    error += $"El archivo de productos [{ruta + "\\Productos.json"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!File.Exists(ruta + "\\Dependencias.json"))
                    error += $"El archivo de dependencias [{ruta + "\\Dependencias.json"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!File.Exists(ruta + "\\Cupones.json"))
                    error += $"El archivo de cupones [{ruta + "\\Cupones.json"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!File.Exists(ruta + "\\Tags.json"))
                    error += $"El archivo de tags [{ruta + "\\Tags.json"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!Directory.Exists(ruta + "\\Pedidos"))
                    error += $"El directorio [{ruta + "\\Pedidos"}] no existe o no se tiene acceso. {Environment.NewLine}";

                if (!Directory.Exists(ruta + "\\Productos"))
                    error += $"El directorio [{ruta + "\\Productos"}] no existe o no se tiene acceso. {Environment.NewLine}";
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
