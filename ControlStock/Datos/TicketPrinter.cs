using ControlStock.Datos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Documents;
using System.Windows.Forms;

public class TicketPrinter
{
    private Pedido _pedido;
    private Font fontNormal = new Font("Consolas", 9);
    private Font fontTitulo = new Font("Consolas", 12, FontStyle.Bold);

    public TicketPrinter(Pedido pedido)
    {
        _pedido = pedido;
    }

    public void Imprimir(string nombreImpresora = "")
    {
        PrintDocument pd = new PrintDocument();

        if (!string.IsNullOrWhiteSpace(nombreImpresora))
            pd.PrinterSettings.PrinterName = nombreImpresora;

        pd.PrintPage += PrintPage;
        pd.Print();
    }

    public void Preview()
    {
        PrintDocument pd = new PrintDocument();
        pd.PrintPage += PrintPage;

        PrintPreviewDialog preview = new PrintPreviewDialog();
        preview.Document = pd;
        preview.Width = 800;
        preview.Height = 600;

        preview.ShowDialog();
    }

    private void PrintPage(object sender, PrintPageEventArgs e)
    {
        float y = 10;
        float left = 5;

        
        e.Graphics.DrawString(BaseDatos.Get().ConfiguracionEmpresa.Nombre, fontTitulo, Brushes.Black, left, y);
        y += 25;

        e.Graphics.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontNormal, Brushes.Black, left, y);
        y += 20;

        e.Graphics.DrawString("--------------------------------", fontNormal, Brushes.Black, left, y);
        y += 20;


        List<Producto> productos = BaseDatos.Get().Productos;
        foreach (KeyValuePair<int, int> pedido in _pedido.Productos)
        {
            Producto producto = productos.FirstOrDefault(p => p.Id == pedido.Key);
            if (producto != null)
            {
                string linea = $"{producto.Nombre}";
                e.Graphics.DrawString(linea, fontNormal, Brushes.Black, left, y);
                y += 18;

                string detalle = $"{pedido.Value} x {producto.Precio:C} = {(pedido.Value * producto.Precio):C}";
                e.Graphics.DrawString(detalle, fontNormal, Brushes.Black, left + 10, y);
                y += 20;
            }
            
        }

        e.Graphics.DrawString("--------------------------------", fontNormal, Brushes.Black, left, y);
        y += 20;

        e.Graphics.DrawString($"TOTAL: {_pedido.Precio:C}", fontTitulo, Brushes.Black, left, y);
        y += 30;

        e.Graphics.DrawString("Gracias por su compra!", fontNormal, Brushes.Black, left, y);
    }
}
