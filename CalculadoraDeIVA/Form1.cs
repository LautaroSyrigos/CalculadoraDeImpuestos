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

            // Salidas: Ahora son Labels
            // Asegúrate de que en el diseñador tengan habilitado AutoSize = False 
            // y BorderStyle = FixedSingle para que parezcan campos de resultado.
            ResultadoDF_label.Click += ResultadoLabel_Click;
            Vt_label.Click += ResultadoLabel_Click;
            DfCf_label.Click += ResultadoLabel_Click;

            // Nuevos Textbox de Punto de Venta (Solo enteros)
            PvValor_textBox.KeyPress += SoloEnteros_KeyPress;
            PvMes_textBox.KeyPress += SoloEnteros_KeyPress;

            // Nuevo Label de resultado
            PvResultado_label.Click += ResultadoLabel_Click;

            PvMasResultado_label.Click += ResultadoLabel_Click;
            PvMenorResultado_label.Click += ResultadoLabel_Click;
        }

        // Validación especial para que solo entren números enteros
        private void SoloEnteros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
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

                // Asignación a Labels con formato 0.000.000,00
                ResultadoDF_label.Text = debitoFiscal.ToString("N2", culture);
                Vt_label.Text = ventaTotal.ToString("N2", culture);
                DfCf_label.Text = diferencia.ToString("N2", culture);

                // --- NUEVO CÁLCULO PUNTO DE VENTA ---
                int pvValor = 0;
                int pvMes = 0;

                // Intentamos convertir a entero, limpiando cualquier punto/coma por si el usuario pega datos
                int.TryParse(PvValor_textBox.Text.Replace(".", "").Replace(",", ""), out pvValor);
                int.TryParse(PvMes_textBox.Text.Replace(".", "").Replace(",", ""), out pvMes);

                int resultadoPV = logica.CalcularPuntoVenta(pvValor, pvMes);

                // Mostramos el resultado (como es entero, no lleva decimales)
                PvResultado_label.Text = resultadoPV.ToString();

                // --- NUEVA LÓGICA DE DIVISIÓN POR CHECKBOX ---
                if (DosPvs_checkBox.Checked)
                {
                    decimal pMas, rMas, pMenor, rMenor;
                    logica.CalcularDivisionVenta(ventaTotal, out pMas, out rMas, out pMenor, out rMenor);

                    // Mostramos los porcentajes (Ej: 62,45%)
                    PvMas_label.Text = pMas.ToString("F2", culture) + "%";
                    PvMenor_label.Text = pMenor.ToString("F2", culture) + "%";

                    // Mostramos los montos resultantes
                    PvMasResultado_label.Text = rMas.ToString("N2", culture);
                    PvMenorResultado_label.Text = rMenor.ToString("N2", culture);
                }
                else
                {
                    // Si no está marcado, limpiamos los labels de división
                    LimpiarLabelsDivision();
                }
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

        // Método auxiliar para no repetir código
        private void LimpiarLabelsDivision()
        {
            PvMas_label.Text = "-";
            PvMasResultado_label.Text = "";
            PvMenor_label.Text = "-";
            PvMenorResultado_label.Text = "";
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

        private void ResultadoLabel_Click(object sender, EventArgs e)
        {
            Label lbl = sender as Label;
            if (lbl != null && !string.IsNullOrWhiteSpace(lbl.Text))
            {
                string textoACopiar = lbl.Text;

                // Lógica especial para Venta Total (Vt_label)
                if (lbl.Name == "Vt_label" || lbl.Name == "PvResultado_label" ||
            lbl.Name == "PvMasResultado_label" || lbl.Name == "PvMenorResultado_label")
                {
                    textoACopiar = textoACopiar.Replace(".", "");
                }

                // Copiar al portapapeles
                Clipboard.SetText(textoACopiar);

                // Feedback visual: Cambiar color de fondo del Label
                Color colorOriginal = lbl.BackColor;
                lbl.BackColor = Color.LightGreen;

                Timer t = new Timer { Interval = 300 };
                t.Tick += (s, ev) =>
                {
                    lbl.BackColor = colorOriginal;
                    t.Stop();
                    t.Dispose();
                };
                t.Start();
            }
        }

        //VERSION ANTERIOR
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
            //Df_TextBox.Clear();
            //Vt_TextBox.Clear();
            //Cfdf_TextBox.Clear();

            // Limpiar Labels
            ResultadoDF_label.Text = string.Empty;
            Vt_label.Text = string.Empty;
            DfCf_label.Text = string.Empty;

            PvValor_textBox.Clear();
            PvMes_textBox.Clear();
            PvResultado_label.Text = string.Empty;

            // Resetear CheckBox
            DosPvs_checkBox.Checked = false;

            // Limpiar Labels de división
            LimpiarLabelsDivision();

            // Opcional: poner el foco en el primer cuadro de texto
            Cf_TextBox.Focus();
        }
    }
}
