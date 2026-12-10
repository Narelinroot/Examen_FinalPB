namespace frmInventario
    {
    partial class frmInventario
        {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
            {
            if (disposing && (components != null))
                {
                components.Dispose();
                }
            base.Dispose(disposing);
            }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
            {
            txtCodigo = new TextBox();
            lblCodigo = new Label();
            lblCosto = new Label();
            txtCosto = new TextBox();
            lblMovimiento = new Label();
            txtMovimiento = new TextBox();
            lblProducto = new Label();
            txtProducto = new TextBox();
            lblExistencia = new Label();
            txtExistencia = new TextBox();
            lblMinimo = new Label();
            label1 = new Label();
            txtMinimo = new TextBox();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevoProducto = new Button();
            btnSalir = new Button();
            lblExistenciaActual = new Label();
            lblValorInventario = new Label();
            lblEA = new Label();
            lblVI = new Label();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(79, 49);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 0;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 52);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(61, 20);
            lblCodigo.TabIndex = 1;
            lblCodigo.Text = "Codigo:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(12, 91);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(50, 20);
            lblCosto.TabIndex = 2;
            lblCosto.Text = "Costo:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(88, 91);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(125, 27);
            txtCosto.TabIndex = 3;
            // 
            // lblMovimiento
            // 
            lblMovimiento.AutoSize = true;
            lblMovimiento.Location = new Point(12, 133);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(92, 20);
            lblMovimiento.TabIndex = 4;
            lblMovimiento.Text = "Movimiento:";
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(110, 130);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(125, 27);
            txtMovimiento.TabIndex = 5;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(305, 56);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(72, 20);
            lblProducto.TabIndex = 6;
            lblProducto.Text = "Producto:";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(383, 53);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(266, 27);
            txtProducto.TabIndex = 7;
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Location = new Point(305, 98);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(77, 20);
            lblExistencia.TabIndex = 8;
            lblExistencia.Text = "Existencia:";
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(388, 98);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(100, 27);
            txtExistencia.TabIndex = 9;
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(513, 101);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(63, 20);
            lblMinimo.TabIndex = 10;
            lblMinimo.Text = "Minimo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(362, 215);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 11;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(582, 98);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(100, 27);
            txtMinimo.TabIndex = 12;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(30, 266);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(159, 46);
            btnRegistrar.TabIndex = 13;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(250, 266);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(159, 46);
            btnAplicar.TabIndex = 14;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Location = new Point(448, 266);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(159, 46);
            btnNuevoProducto.TabIndex = 15;
            btnNuevoProducto.Text = "Nuevo Producto";
            btnNuevoProducto.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(629, 381);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(159, 46);
            btnSalir.TabIndex = 16;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // lblExistenciaActual
            // 
            lblExistenciaActual.AutoSize = true;
            lblExistenciaActual.Location = new Point(30, 226);
            lblExistenciaActual.Name = "lblExistenciaActual";
            lblExistenciaActual.Size = new Size(123, 20);
            lblExistenciaActual.TabIndex = 17;
            lblExistenciaActual.Text = "Existencia Actual:";
            // 
            // lblValorInventario
            // 
            lblValorInventario.AutoSize = true;
            lblValorInventario.Location = new Point(236, 226);
            lblValorInventario.Name = "lblValorInventario";
            lblValorInventario.Size = new Size(141, 20);
            lblValorInventario.TabIndex = 18;
            lblValorInventario.Text = "Valor del Inventario:";
            // 
            // lblEA
            // 
            lblEA.AutoSize = true;
            lblEA.Location = new Point(163, 226);
            lblEA.Name = "lblEA";
            lblEA.Size = new Size(0, 20);
            lblEA.TabIndex = 19;
            // 
            // lblVI
            // 
            lblVI.AutoSize = true;
            lblVI.Location = new Point(388, 226);
            lblVI.Name = "lblVI";
            lblVI.Size = new Size(0, 20);
            lblVI.TabIndex = 20;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(270, 132);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(85, 24);
            rbtEntrada.TabIndex = 21;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(370, 132);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(70, 24);
            rbtSalida.TabIndex = 22;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 244, 252);
            ForeColor = Color.FromArgb(67, 49, 82);
            Font = new Font("Times New Roman", 11F, FontStyle.Regular);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(800, 450);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(lblVI);
            Controls.Add(lblEA);
            Controls.Add(lblValorInventario);
            Controls.Add(lblExistenciaActual);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevoProducto);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtMinimo);
            Controls.Add(label1);
            Controls.Add(lblMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(lblExistencia);
            Controls.Add(txtProducto);
            Controls.Add(lblProducto);
            Controls.Add(txtMovimiento);
            Controls.Add(lblMovimiento);
            Controls.Add(txtCosto);
            Controls.Add(lblCosto);
            Controls.Add(lblCodigo);
            Controls.Add(txtCodigo);
            Name = "frmInventario";
            Text = "Almacén La Economía - Inventario";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
            }

        #endregion

        private TextBox txtCodigo;
        private Label lblCodigo;
        private Label lblCosto;
        private TextBox txtCosto;
        private Label lblMovimiento;
        private TextBox txtMovimiento;
        private Label lblProducto;
        private TextBox txtProducto;
        private Label lblExistencia;
        private TextBox txtExistencia;
        private Label lblMinimo;
        private Label label1;
        private TextBox txtMinimo;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevoProducto;
        private Button btnSalir;
        private Label lblExistenciaActual;
        private Label lblValorInventario;
        private Label lblEA;
        private Label lblVI;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private ErrorProvider errorProvider1;
        }
    }
