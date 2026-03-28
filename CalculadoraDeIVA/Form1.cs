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

            // Evento para disparo instantáneo
            DosPvs_checkBox.CheckedChanged += DosPvs_checkBox_CheckedChanged;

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
            ProcesarCalculos();
        }

        // Evento instantáneo del CheckBox
        private void DosPvs_checkBox_CheckedChanged(object sender, EventArgs e)
        {
            // Solo procesa si ya hay valores ingresados (ej. si Venta Total no está vacío)
            if (!string.IsNullOrEmpty(Vt_label.Text))
            {
                ProcesarCalculos();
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

        // Este método se encargará de toda la ejecución
        private void ProcesarCalculos()
        {
            try
            {
                // 1. Cálculos base de IVA
                decimal cf = ObtenerValor(Cf_TextBox);
                decimal ret1 = ObtenerValor(Retenciones1_TextBox);
                decimal ret2 = ObtenerValor(Retenciones2_TextBox);
                decimal map = ObtenerValor(Map_TextBox);

                decimal debitoFiscal = logica.CalcularDebitoFiscal(cf, ret1, ret2, map);
                decimal ventaTotal = logica.CalcularVentaTotal(debitoFiscal);
                decimal diferencia = logica.CalcularDiferencia(debitoFiscal, cf);

                // Mostrar resultados principales
                ResultadoDF_label.Text = debitoFiscal.ToString("N2", culture);
                Vt_label.Text = ventaTotal.ToString("N2", culture);
                DfCf_label.Text = diferencia.ToString("N2", culture);

                // 2. Cálculos de Punto de Venta (Enteros)
                int pvValor = 0, pvMes = 0;
                int.TryParse(PvValor_textBox.Text.Replace(".", "").Replace(",", ""), out pvValor);
                int.TryParse(PvMes_textBox.Text.Replace(".", "").Replace(",", ""), out pvMes);
                PvResultado_label.Text = logica.CalcularPuntoVenta(pvValor, pvMes).ToString();

                // 3. Lógica de División Aleatoria (La que quieres instantánea)
                if (DosPvs_checkBox.Checked && ventaTotal > 0)
                {
                    decimal pMas, rMas, pMenor, rMenor;
                    logica.CalcularDivisionVenta(ventaTotal, out pMas, out rMas, out pMenor, out rMenor);

                    PvMas_label.Text = pMas.ToString("F2", culture) + "%";
                    PvMasResultado_label.Text = rMas.ToString("N2", culture);
                    PvMenor_label.Text = pMenor.ToString("F2", culture) + "%";
                    PvMenorResultado_label.Text = rMenor.ToString("N2", culture);
                }
                else
                {
                    LimpiarLabelsDivision();
                }
            }
            catch (Exception ex)
            {
                // Solo mostramos error si realmente hay un fallo crítico
                Console.WriteLine("Error en cálculo: " + ex.Message);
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
            // Ejecutamos la limpieza parcial
            LimpiarCampos(conservarMes: true);

            // El foco vuelve al primer campo para agilizar
            Cf_TextBox.Focus();
        }

        private void LimpiarTodo_Boton_Click(object sender, EventArgs e)
        {
            // Ejecutamos la limpieza total
            LimpiarCampos(conservarMes: false);

            Cf_TextBox.Focus();
        }

        // Método centralizado de limpieza para evitar repetir código
        private void LimpiarCampos(bool conservarMes)
        {
            // 1. Limpiar TextBoxes de IVA
            Cf_TextBox.Clear();
            Retenciones1_TextBox.Clear();
            Retenciones2_TextBox.Clear();
            Map_TextBox.Clear();

            // 2. Limpiar Punto de Venta
            PvValor_textBox.Clear();

            if (!conservarMes)
            {
                PvMes_textBox.Clear();
            }

            // 3. Limpiar Labels de resultados principales
            ResultadoDF_label.Text = string.Empty;
            Vt_label.Text = string.Empty;
            DfCf_label.Text = string.Empty;
            PvResultado_label.Text = string.Empty;

            // 4. Resetear CheckBox y sus labels (esto dispara el evento instantáneo)
            DosPvs_checkBox.Checked = false;
            LimpiarLabelsDivision();
        }
    }
}
