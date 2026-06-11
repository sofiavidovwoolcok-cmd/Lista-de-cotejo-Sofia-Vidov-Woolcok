using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;          // Necesario para File.ReadAllText
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private const string V = "Nombre";
        private List<Transporte> listaTransportes;
        private object lblResultado;
        private object nudDias;
        private readonly object nudPresupuesto;

        public object chkAlmuerzo { get; private set; }

        public Form1()
        {
            // Deja que Windows Forms maneje esto automáticamente, no crees este método a mano abajo.
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e, object nudDias)
        {
            try
            {
                // Lee el archivo JSON con los datos de transporte
                string json = File.ReadAllText("transportes.json");
                listaTransportes = NewMethod2();

                // Configura el ComboBox
                cmbTransporte.DataSource = listaTransportes;
                cmbTransporte.DisplayMember = V;
            }

            // Configura los límites de los NumericUpDown

            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Transporte> NewMethod2()
        {
            throw new NotImplementedException();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            btnCalcular_Click(sender, e, chkAlmuerzo);
        }

        private void btnCalcular_Click(object sender, EventArgs e, object chkAlmuerzo1)
        {
            // Obtiene el objeto de transporte seleccionado
            Transporte transporte = (Transporte)cmbTransporte.SelectedItem;

            if (transporte == null) return;

            decimal pasajeDiario = transporte.Precio;
            int dias = (int)GetValue();
            decimal presupuesto = (decimal)GetPresupuesto();

            // Calcula el gasto de transporte ida y vuelta
            decimal gastoTransporte = (pasajeDiario * 2) * dias;
            decimal gastoColacion = 0;

            // Si NO está marcado el almuerzo, se suma el gasto de colación
            if (!chkAlmuerzo.Checked)
            {
            }
            else
            {
                gastoColacion = 3000 * dias;
            }

            // Calcula el total general
            decimal gastoTotal = gastoTransporte + gastoColacion;

            // Muestra el resultado formateado
            lblResultado = $"Gasto Total: ${gastoTotal:N0}";

            // Calcula el porcentaje para la barra de progreso
            int porcentaje = 0;
            if (presupuesto > 0)
            {
                porcentaje = (int)((gastoTotal / presupuesto) * 100);
            }

            // Evita que la barra de progreso falle si supera el 100%
            if (porcentaje > 100)
            {
                porcentaje = 100;
            }

            progressBar1.Value = porcentaje;

            // Alerta visual si se supera el presupuesto permitido
            if (gastoTotal > presupuesto)
            {
                lblResultado = Color.Red;

                MessageBox.Show(
                    "¡Ha superado el presupuesto!",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else
            {
                NewMethod();
            }
        }

        private object GetPresupuesto() => GetValue1();

        private object GetValue1() => nudPresupuesto;

        private void NewMethod() => lblResultado = NewMethod1();

        private static Color NewMethod1()
        {
            return GetGreen();
        }

        private static Color GetGreen()

        {
            return Color.Green;
        }

        private object GetValue() => GetValue2();

        private object GetValue2() => nudDias;

        private class progressBar1
        {
            internal static int Value;
        }
    }

    public class Transporte
    {
        // Corregido: Quitamos el "sender;" que causaba error de sintaxis
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}