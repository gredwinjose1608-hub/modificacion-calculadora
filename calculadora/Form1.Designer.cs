namespace calculadora
{
    partial class Form1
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
            textBox2 = new TextBox();
            textBotxtpantalla = new TextBox();
            textBox1 = new TextBox();
            btnDividir = new Button();
            btnMultiplicar = new Button();
            btnRestar = new Button();
            btnIgual = new Button();
            btnSumar = new Button();
            btnClear = new Button();
            btnBackspace = new Button();
            flpTeclado = new FlowLayoutPanel();
            btnDecimal = new Button();
            btnOctal = new Button();
            btnBIN = new Button();
            btbHEX = new Button();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(0, 0);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 31);
            textBox2.TabIndex = 1;
            // 
            // textBotxtpantalla
            // 
            textBotxtpantalla.Location = new Point(8, 8);
            textBotxtpantalla.Name = "textBotxtpantalla";
            textBotxtpantalla.ReadOnly = true;
            textBotxtpantalla.Size = new Size(380, 31);
            textBotxtpantalla.TabIndex = 2;
            textBotxtpantalla.Text = "0";
            textBotxtpantalla.TextAlign = HorizontalAlignment.Right;
            textBotxtpantalla.TextChanged += textBotxtpantalla_TextChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(419, 131);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 3;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(150, 404);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(112, 34);
            btnDividir.TabIndex = 8;
            btnDividir.Text = "/";
            btnDividir.UseVisualStyleBackColor = true;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(150, 324);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(112, 34);
            btnMultiplicar.TabIndex = 12;
            btnMultiplicar.Text = " *";
            btnMultiplicar.UseVisualStyleBackColor = true;
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(32, 367);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(112, 34);
            btnRestar.TabIndex = 16;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = true;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(150, 364);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(112, 34);
            btnIgual.TabIndex = 18;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(268, 364);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(112, 34);
            btnSumar.TabIndex = 19;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(282, 429);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 20;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += button14_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.Location = new Point(23, 429);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(112, 34);
            btnBackspace.TabIndex = 21;
            btnBackspace.Text = "🔙";
            btnBackspace.UseVisualStyleBackColor = true;
            // 
            // flpTeclado
            // 
            flpTeclado.AutoScroll = true;
            flpTeclado.Location = new Point(39, 68);
            flpTeclado.Name = "flpTeclado";
            flpTeclado.Size = new Size(341, 250);
            flpTeclado.TabIndex = 24;
            flpTeclado.Paint += flpTeclado_Paint;
            // 
            // btnDecimal
            // 
            btnDecimal.Location = new Point(36, 474);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(84, 34);
            btnDecimal.TabIndex = 25;
            btnDecimal.Text = "DEC";
            btnDecimal.UseVisualStyleBackColor = true;
            // 
            // btnOctal
            // 
            btnOctal.Location = new Point(126, 474);
            btnOctal.Name = "btnOctal";
            btnOctal.Size = new Size(82, 34);
            btnOctal.TabIndex = 26;
            btnOctal.Text = "OCT";
            btnOctal.UseVisualStyleBackColor = true;
            // 
            // btnBIN
            // 
            btnBIN.Location = new Point(214, 474);
            btnBIN.Name = "btnBIN";
            btnBIN.Size = new Size(84, 34);
            btnBIN.TabIndex = 27;
            btnBIN.Text = "BIN";
            btnBIN.UseVisualStyleBackColor = true;
            // 
            // btbHEX
            // 
            btbHEX.Location = new Point(304, 474);
            btbHEX.Name = "btbHEX";
            btbHEX.Size = new Size(84, 34);
            btbHEX.TabIndex = 26;
            btbHEX.Text = "HEX";
            btbHEX.UseVisualStyleBackColor = true;
            btbHEX.Click += btbHEX_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 544);
            Controls.Add(btnDecimal);
            Controls.Add(flpTeclado);
            Controls.Add(btnOctal);
            Controls.Add(btnBIN);
            Controls.Add(btbHEX);
            Controls.Add(btnBackspace);
            Controls.Add(btnClear);
            Controls.Add(btnSumar);
            Controls.Add(btnIgual);
            Controls.Add(btnRestar);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnDividir);
            Controls.Add(textBox1);
            Controls.Add(textBotxtpantalla);
            Controls.Add(textBox2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "calculadora";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox2;
        private TextBox textBotxtpantalla;
        private TextBox textBox1;
        private Button btnDividir;
        private Button btnMultiplicar;
        private Button btnRestar;
        private Button btnIgual;
        private Button btnSumar;
        private Button btnClear;
        private Button btnBackspace;
        private FlowLayoutPanel flpTeclado;
        private Button btnDecimal;
        private Button btnOctal;
        private Button btnBIN;
        private Button btbHEX;
    }
}
