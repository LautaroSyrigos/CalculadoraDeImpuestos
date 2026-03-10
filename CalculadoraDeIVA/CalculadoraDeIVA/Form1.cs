using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using BL;

namespace CalculadoraDeIVA
{
    public partial class Form1 : Form
    {
        LogicaCalculadora logica = new LogicaCalculadora();
        // Definimos la cultura que usa punto para miles y coma para decimales
        CultureInfo culture = new CultureInfo("es-AR");

        public Form1()
        {
            InitializeComponent();

            /*
            // Configuración de eventos de entrada
            Cf_TextBox.KeyPress += SoloNumeros_KeyPress;
            Retenciones1_TextBox.KeyPress += SoloNumeros_KeyPress;
            Retenciones2_TextBox.KeyPress += SoloNumeros_KeyPress;
            Map_TextBox.KeyPress += SoloNumeros_KeyPress;

            Cf_TextBox.Leave += FormatearEntrada_Leave;
            Retenciones1_TextBox.Leave += FormatearEntrada_Leave;
            Retenciones2_TextBox.Leave += FormatearEntrada_Leave;
            Map_TextBox.Leave += FormatearEntrada_Leave;

            // Configuración de eventos de salida (Copiado)
            Df_TextBox.ReadOnly = true;
            Vt_TextBox.ReadOnly = true;
            Cfdf_TextBox.ReadOnly = true;

            Df_TextBox.Click += Resultado_Click;
            Vt_TextBox.Click += Resultado_Click;
            Cfdf_TextBox.Click += Resultado_Click;
            */

            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            // Entradas: KeyPress, Leave
            TextBox[] entradas = { Cf_TextBox, Retenciones1_TextBox, Retenciones2_TextBox, Map_TextBox };
            foreach (var txt in entradas)
            {
                txt.KeyPress += SoloNumeros_KeyPress;
                txt.Leave += FormatearEntrada_Leave;
            }

            // Salidas: Click para copiar
            Df_TextBox.Click += Resultado_Click;
            Vt_TextBox.Click += Resultado_Click;
            Cfdf_TextBox.Click += Resultado_Click;
        }

        private void Calcular_Boton_Click(object sender, EventArgs e)
        {
            try
            {
                decimal cf = ObtenerValor(Cf_TextBox);
                decimal ret1 = ObtenerValor(Retenciones1_TextBox);
                decimal ret2 = ObtenerValor(Retenciones2_TextBox);
                decimal map = ObtenerValor(Map_TextBox);

                decimal debitoFiscal = logica.CalcularDebitoFiscal(cf, ret1, ret2, map);
                decimal ventaTotal = logica.CalcularVentaTotal(debitoFiscal);
                decimal diferencia = logica.CalcularDiferencia(debitoFiscal, cf);

                // Mostramos resultados con formato 0.000.000,00
                Df_TextBox.Text = debitoFiscal.ToString("N2", culture);
                Vt_TextBox.Text = ventaTotal.ToString("N2", culture);
                Cfdf_TextBox.Text = diferencia.ToString("N2", culture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private decimal ObtenerValor(TextBox txt)
        {
            string entrada = txt.Text.Trim();
            if (string.IsNullOrWhiteSpace(entrada)) return 0;

            // Si el usuario escribió algo como "1.234.567,89" o "1,234,567.89"
            // Paso 1: Identificar cuál es el separador decimal (el último signo)
            int ultimaComa = entrada.LastIndexOf(',');
            int ultimoPunto = entrada.LastIndexOf('.');

            if (ultimaComa > ultimoPunto)
            {
                // Formato Latino: 1.234,56 -> Quitamos puntos, cambiamos coma por punto
                entrada = entrada.Replace(".", "").Replace(",", ".");
            }
            else if (ultimoPunto > ultimaComa)
            {
                // Formato Americano: 1,234.56 -> Quitamos comas
                entrada = entrada.Replace(",", "");
            }
            else
            {
                // No hay signos o solo uno, limpiamos cualquier cosa que no sea el punto decimal
                // Si solo hay coma (1234,56), la pasamos a punto
                entrada = entrada.Replace(",", ".");
            }

            if (decimal.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal resultado))
            {
                return resultado;
            }
            return 0;
        }

        private void FormatearEntrada_Leave(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (string.IsNullOrWhiteSpace(txt.Text)) return;

            decimal valor = ObtenerValor(txt);

            // Solo formateamos si el valor es distinto de cero o si el texto no era simplemente "0"
            // Esto evita que se borre el contenido si hubo un error de interpretación
            txt.Text = valor.ToString("N2", culture);
        }

        private void Resultado_Click(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null && !string.IsNullOrWhiteSpace(txt.Text))
            {
                // 1. Seleccionamos visualmente todo el texto como antes
                txt.SelectAll();

                string textoACopiar = txt.Text;

                // 2. Lógica especial: Si es el TextBox de Venta Total (Vt_TextBox)
                // Solo para el portapapeles, quitamos los puntos de miles
                if (txt.Name == "Vt_TextBox")
                {
                    // "1.234.567,89" -> "1234567,89"
                    textoACopiar = textoACopiar.Replace(".", "");
                }

                // 3. Enviamos al portapapeles la versión deseada
                Clipboard.SetText(textoACopiar);

                // Feedback visual (opcional: cambia de color un instante)
                txt.BackColor = System.Drawing.Color.LightGreen;
                Timer t = new Timer { Interval = 300 };
                t.Tick += (s, ev) => { txt.BackColor = System.Drawing.SystemColors.Window; t.Stop(); };
                t.Start();
            }
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Bloquea cualquier cosa que no sea número, borrar, coma o punto
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.') && (e.KeyChar != ','))
            {
                e.Handled = true;
            }
            // Evita duplicar separadores
            if ((e.KeyChar == '.' || e.KeyChar == ',') && ((sender as TextBox).Text.Contains(".") || (sender as TextBox).Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

        private void Limpiar_Boton_Click(object sender, EventArgs e)
        {
            // Limpiamos los campos de entrada
            Cf_TextBox.Clear();
            Retenciones1_TextBox.Clear();
            Retenciones2_TextBox.Clear();
            Map_TextBox.Clear();

            // Limpiamos los campos de resultados
            Df_TextBox.Clear();
            Vt_TextBox.Clear();
            Cfdf_TextBox.Clear();

            // Opcional: poner el foco en el primer cuadro de texto
            Cf_TextBox.Focus();
        }
    }
}
