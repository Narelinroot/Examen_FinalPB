using System.Globalization;

namespace frmInventario
    {
    public partial class frmInventario : Form
        {
        private string codigoProducto = string.Empty;
        private string nombreProducto = string.Empty;
        private decimal costoProducto;
        private int existencia;
        private int minimo;
        private bool productoRegistrado;

        public frmInventario()
            {
            InitializeComponent();
            AplicarEstiloVisual();

            btnRegistrar.Click += btnRegistrar_Click;
            btnAplicar.Click += btnAplicar_Click;
            btnNuevoProducto.Click += btnNuevoProducto_Click;
            btnSalir.Click += btnSalir_Click;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            txtProducto.TextChanged += txtProducto_TextChanged;
            txtCosto.TextChanged += txtCosto_TextChanged;
            txtExistencia.TextChanged += txtExistencia_TextChanged;
            txtMinimo.TextChanged += txtMinimo_TextChanged;
            txtMovimiento.TextChanged += txtMovimiento_TextChanged;
            rbtEntrada.CheckedChanged += rbtEntrada_CheckedChanged;
            rbtSalida.CheckedChanged += rbtSalida_CheckedChanged;
            FormClosing += frmInventario_FormClosing;
            }

        private void AplicarEstiloVisual()
            {
            BackColor = Color.FromArgb(248, 244, 252);
            ForeColor = Color.FromArgb(67, 49, 82);
            Font = new Font("Times New Roman", 11F, FontStyle.Regular);
            StartPosition = FormStartPosition.CenterScreen;

            foreach (Control control in Controls)
                {
                control.ForeColor = Color.FromArgb(67, 49, 82);
                }

            foreach (TextBox textBox in new[] { txtCodigo, txtProducto, txtCosto, txtExistencia, txtMinimo, txtMovimiento })
                {
                textBox.BackColor = Color.White;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                }

            foreach (Button button in new[] { btnRegistrar, btnAplicar, btnNuevoProducto, btnSalir })
                {
                button.BackColor = Color.FromArgb(226, 214, 240);
                button.ForeColor = Color.FromArgb(78, 52, 105);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Color.FromArgb(181, 155, 207);
                }

            btnSalir.BackColor = Color.FromArgb(213, 197, 232);
            lblExistenciaActual.Font = new Font("Times New Roman", 11F, FontStyle.Italic);
            lblValorInventario.Font = new Font("Times New Roman", 11F, FontStyle.Italic);
            lblEA.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            lblVI.Font = new Font("Times New Roman", 11F, FontStyle.Bold);
            rbtEntrada.ForeColor = Color.FromArgb(105, 75, 135);
            rbtSalida.ForeColor = Color.FromArgb(105, 75, 135);
            }

        private void btnRegistrar_Click(object? sender, EventArgs e)
            {
            if (!ValidarCamposProducto())
                {
                MessageBox.Show("Error: hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                }

            codigoProducto = txtCodigo.Text.Trim();
            nombreProducto = txtProducto.Text.Trim();
            decimal.TryParse(txtCosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out costoProducto);
            int.TryParse(txtExistencia.Text, out existencia);
            int.TryParse(txtMinimo.Text, out minimo);
            productoRegistrado = true;

            txtCodigo.Enabled = false;
            txtProducto.Enabled = false;
            txtCosto.Enabled = false;
            txtExistencia.Enabled = false;
            txtMinimo.Enabled = false;
            btnRegistrar.Enabled = false;

            ActualizarIndicadores();
            MessageBox.Show("Producto registrado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AdvertirReposicion();
            }

        private bool ValidarCamposProducto()
            {
            errorProvider1.Clear();
            bool valido = true;

            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length != 3 || !EsCodigoNumerico(codigo))
                {
                errorProvider1.SetError(txtCodigo, "El código debe contener exactamente 3 dígitos.");
                valido = false;
                }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
                {
                errorProvider1.SetError(txtProducto, "Ingrese el nombre del producto.");
                valido = false;
                }

            if (!decimal.TryParse(txtCosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal costo) || costo <= 0)
                {
                errorProvider1.SetError(txtCosto, "Ingrese un costo decimal mayor que 0.");
                valido = false;
                }

            if (!int.TryParse(txtExistencia.Text, out int cantidad) || cantidad < 0)
                {
                errorProvider1.SetError(txtExistencia, "Ingrese una existencia entera mayor o igual que 0.");
                valido = false;
                }

            if (!int.TryParse(txtMinimo.Text, out int nivelMinimo) || nivelMinimo <= 0)
                {
                errorProvider1.SetError(txtMinimo, "Ingrese un mínimo entero mayor que 0.");
                valido = false;
                }

            if (!string.IsNullOrWhiteSpace(txtMovimiento.Text) &&
                (!int.TryParse(txtMovimiento.Text, out int movimiento) || movimiento <= 0))
                {
                errorProvider1.SetError(txtMovimiento, "Ingrese un movimiento entero mayor que 0.");
                valido = false;
                }

            return valido;
            }

        private static bool EsCodigoNumerico(string codigo)
            {
            foreach (char caracter in codigo)
                {
                if (caracter < '0' || caracter > '9')
                    {
                    return false;
                    }
                }

            return true;
            }

        private void txtCodigo_TextChanged(object? sender, EventArgs e)
            {
            ActualizarErrorSiEstabaMostrado(txtCodigo, txtCodigo.Text.Trim().Length == 3 && EsCodigoNumerico(txtCodigo.Text.Trim()), "El código debe contener exactamente 3 dígitos.");
            }

        private void txtProducto_TextChanged(object? sender, EventArgs e)
            {
            ActualizarErrorSiEstabaMostrado(txtProducto, !string.IsNullOrWhiteSpace(txtProducto.Text), "Ingrese el nombre del producto.");
            }

        private void txtCosto_TextChanged(object? sender, EventArgs e)
            {
            bool valido = decimal.TryParse(txtCosto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal costo) && costo > 0;
            ActualizarErrorSiEstabaMostrado(txtCosto, valido, "Ingrese un costo decimal mayor que 0.");
            }

        private void txtExistencia_TextChanged(object? sender, EventArgs e)
            {
            bool valido = int.TryParse(txtExistencia.Text, out int cantidad) && cantidad >= 0;
            ActualizarErrorSiEstabaMostrado(txtExistencia, valido, "Ingrese una existencia entera mayor o igual que 0.");
            }

        private void txtMinimo_TextChanged(object? sender, EventArgs e)
            {
            bool valido = int.TryParse(txtMinimo.Text, out int nivelMinimo) && nivelMinimo > 0;
            ActualizarErrorSiEstabaMostrado(txtMinimo, valido, "Ingrese un mínimo entero mayor que 0.");
            }

        private void txtMovimiento_TextChanged(object? sender, EventArgs e)
            {
            ActualizarErrorMovimiento();
            }

        private void rbtEntrada_CheckedChanged(object? sender, EventArgs e)
            {
            ActualizarErrorSeleccion();
            ActualizarErrorMovimiento();
            }

        private void rbtSalida_CheckedChanged(object? sender, EventArgs e)
            {
            ActualizarErrorSeleccion();
            ActualizarErrorMovimiento();
            }

        private void ActualizarErrorSeleccion()
            {
            if (rbtEntrada.Checked || rbtSalida.Checked)
                {
                errorProvider1.SetError(rbtEntrada, string.Empty);
                }
            }

        private void ActualizarErrorMovimiento()
            {
            if (string.IsNullOrEmpty(errorProvider1.GetError(txtMovimiento)))
                {
                return;
                }

            if (!int.TryParse(txtMovimiento.Text, out int movimiento) || movimiento <= 0)
                {
                errorProvider1.SetError(txtMovimiento, "Ingrese un movimiento entero mayor que 0.");
                return;
                }

            if (productoRegistrado && rbtSalida.Checked && movimiento > existencia)
                {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia disponible.");
                return;
                }

            errorProvider1.SetError(txtMovimiento, string.Empty);
            }

        private void ActualizarErrorSiEstabaMostrado(Control control, bool campoValido, string mensaje)
            {
            if (!string.IsNullOrEmpty(errorProvider1.GetError(control)))
                {
                errorProvider1.SetError(control, campoValido ? string.Empty : mensaje);
                }
            }

        private void btnAplicar_Click(object? sender, EventArgs e)
            {
            if (!productoRegistrado)
                {
                MessageBox.Show("Primero debe registrar un producto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                }

            errorProvider1.Clear();
            if (!int.TryParse(txtMovimiento.Text, out int movimiento) || movimiento <= 0)
                {
                errorProvider1.SetError(txtMovimiento, "Ingrese un movimiento entero mayor que 0.");
                MessageBox.Show("Error: hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                }

            if (!rbtEntrada.Checked && !rbtSalida.Checked)
                {
                errorProvider1.SetError(rbtEntrada, "Seleccione entrada o salida.");
                MessageBox.Show("Error: hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                }

            if (rbtSalida.Checked && movimiento > existencia)
                {
                errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia disponible.");
                MessageBox.Show("Error: hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                }

            if (rbtSalida.Checked)
                {
                DialogResult respuesta = MessageBox.Show("¿Confirma que desea realizar esta salida?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes)
                    {
                    return;
                    }

                existencia -= movimiento;
                }
            else
                {
                long nuevaExistencia = (long)existencia + movimiento;
                if (nuevaExistencia > int.MaxValue)
                    {
                    errorProvider1.SetError(txtMovimiento, "La existencia resultante excede el límite permitido.");
                    MessageBox.Show("Error: hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                    }

                existencia = (int)nuevaExistencia;
                }

            txtExistencia.Text = existencia.ToString(CultureInfo.CurrentCulture);
            txtMovimiento.Clear();
            rbtEntrada.Checked = false;
            rbtSalida.Checked = false;
            ActualizarIndicadores();
            MessageBox.Show("Movimiento aplicado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AdvertirReposicion();
            }

        private void ActualizarIndicadores()
            {
            lblEA.Text = existencia.ToString(CultureInfo.InvariantCulture);
            decimal valorInventario = existencia * costoProducto;
            lblVI.Text = "RD$" + valorInventario.ToString("#,##0.00", CultureInfo.InvariantCulture);
            }

        private void AdvertirReposicion()
            {
            if (existencia <= minimo)
                {
                MessageBox.Show("El producto está por reponer.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

        private void btnNuevoProducto_Click(object? sender, EventArgs e)
            {
            errorProvider1.Clear();
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            lblEA.Text = string.Empty;
            lblVI.Text = string.Empty;

            txtCodigo.Enabled = true;
            txtProducto.Enabled = true;
            txtCosto.Enabled = true;
            txtExistencia.Enabled = true;
            txtMinimo.Enabled = true;
            btnRegistrar.Enabled = true;
            rbtEntrada.Checked = false;
            rbtSalida.Checked = false;

            codigoProducto = string.Empty;
            nombreProducto = string.Empty;
            costoProducto = 0;
            existencia = 0;
            minimo = 0;
            productoRegistrado = false;
            txtCodigo.Focus();
            }

        private void btnSalir_Click(object? sender, EventArgs e)
            {
            Close();
            }

        private void frmInventario_FormClosing(object? sender, FormClosingEventArgs e)
            {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                {
                e.Cancel = true;
                }
            }
        }
    }
