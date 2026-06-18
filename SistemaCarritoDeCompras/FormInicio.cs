using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace SistemaCarritoCompras.WF
{
    public partial class FormInicio : Form
    {
        // Colección dinámica para almacenar los productos
        private List<Producto> carrito = new List<Producto>();

        public FormInicio()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0; // Seleccionar el primero por defecto
        }

        // Cambio de etiquetas según el tipo seleccionado
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem?.ToString() == "Perecedero")
            {
                lblExtra.Text = "Días Caduc.:";
            }
            else
            {
                lblExtra.Text = "Tasa Aduana:";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación simple de campos vacíos
                if (string.IsNullOrEmpty(txtCodigo.Text) || 
                    string.IsNullOrEmpty(txtDescripcion.Text) || 
                    string.IsNullOrEmpty(txtPrecioBase.Text) || 
                    string.IsNullOrEmpty(txtExtra.Text))
                {
                    MessageBox.Show("Por favor, llene todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string codigo = txtCodigo.Text;
                string descripcion = txtDescripcion.Text;
                double precioBase = Convert.ToDouble(txtPrecioBase.Text);

                if (cmbTipo.SelectedItem?.ToString() == "Perecedero")
                {
                    int dias = Convert.ToInt32(txtExtra.Text);
                    ProductoPerecedero p = new ProductoPerecedero(codigo, descripcion, precioBase, dias);
                    carrito.Add(p);
                }
                else
                {
                    double tasa = Convert.ToDouble(txtExtra.Text);
                    ProductoImportado p = new ProductoImportado(codigo, descripcion, precioBase, tasa);
                    carrito.Add(p);
                }

                ActualizarLista();
                LimpiarCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Error: Verifique que los campos numéricos tengan el formato correcto.", "Error de Formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAplicarCupon_Click(object sender, EventArgs e)
        {
            if (lstCarrito.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto de la lista primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Polimorfismo de Interfaz: Tratamos al objeto como IPromocionable
            Producto productoSeleccionado = carrito[lstCarrito.SelectedIndex];
            IPromocionable promocionable = productoSeleccionado;

            promocionable.AplicarCupon(txtCupon.Text);
            
            ActualizarLista();
            MessageBox.Show("Cupón procesado para: " + productoSeleccionado.Descripcion);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("carrito.txt"))
                {
                    foreach (Producto p in carrito)
                    {
                        string tipo = (p is ProductoPerecedero) ? "P" : "I";
                        string extra = (p is ProductoPerecedero) ? 
                            ((ProductoPerecedero)p).DiasParaCaducar.ToString() : 
                            ((ProductoImportado)p).TasaAduana.ToString();

                        // Guardar datos separados por comas
                        sw.WriteLine($"{tipo},{p.Codigo},{p.Descripcion},{p.PrecioBase},{extra}");
                    }
                }
                MessageBox.Show("Carrito guardado exitosamente en carrito.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (!File.Exists("carrito.txt"))
            {
                MessageBox.Show("No se encontró el archivo carrito.txt");
                return;
            }

            try
            {
                carrito.Clear();
                using (StreamReader sr = new StreamReader("carrito.txt"))
                {
                    string? linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        string[] datos = linea.Split(',');
                        string tipo = datos[0];
                        string codigo = datos[1];
                        string descripcion = datos[2];
                        double precio = Convert.ToDouble(datos[3]);
                        string extra = datos[4];

                        if (tipo == "P")
                        {
                            carrito.Add(new ProductoPerecedero(codigo, descripcion, precio, Convert.ToInt32(extra)));
                        }
                        else
                        {
                            carrito.Add(new ProductoImportado(codigo, descripcion, precio, Convert.ToDouble(extra)));
                        }
                    }
                }
                ActualizarLista();
                MessageBox.Show("Carrito cargado exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void ActualizarLista()
        {
            lstCarrito.Items.Clear();
            foreach (Producto p in carrito)
            {
                lstCarrito.Items.Add(p.ToString());
            }
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtDescripcion.Clear();
            txtPrecioBase.Clear();
            txtExtra.Clear();
            txtCodigo.Focus();
        }
    }
}
