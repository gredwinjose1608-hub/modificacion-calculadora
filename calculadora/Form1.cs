namespace calculadora
{
    public partial class Form1 : Form
    {
        long primerNumero = 0;
        string operacion = "";
        int baseActual = 10;
        bool nuevoNumero = true;

        public Form1()
        {
            InitializeComponent();

            // Seleccionar sistemas numericos
            btnDecimal.Click += Decimal_Click;
            btnBIN.Click += Binario_Click;
            btbHEX.Click += Hex_Click;
            btnOctal.Click += Octal_Click;

            // Operaciones matematicas
            btnSumar.Click += Operacion_Click;
            btnRestar.Click += Operacion_Click;
            btnMultiplicar.Click += Operacion_Click;
            btnDividir.Click += Operacion_Click;

            // Botones de control
            btnIgual.Click += Igual_Click;
            btnClear.Click += Clear_Click;
            btnBackspace.Click += Backspace_Click;

            // Apariencia de los selectores
            btnDecimal.UseVisualStyleBackColor = false;
            btnBIN.UseVisualStyleBackColor = false;
            btbHEX.UseVisualStyleBackColor = false;
            btnOctal.UseVisualStyleBackColor = false;

            // Configurar panel
            flpTeclado.AutoScroll = true;
            flpTeclado.WrapContents = true;
            flpTeclado.FlowDirection =
                FlowDirection.LeftToRight;

            // Iniciar en decimal
            CambiarModo(10);
        }

        // Cambiar sistema numerico
        private void CambiarModo(int nuevaBase)
        {
            baseActual = nuevaBase;

            primerNumero = 0;
            operacion = "";

            textBotxtpantalla.Text = "0";
            nuevoNumero = true;

            // Restaurar colores
            btnDecimal.BackColor = SystemColors.Control;
            btnBIN.BackColor = SystemColors.Control;
            btbHEX.BackColor = SystemColors.Control;
            btnOctal.BackColor = SystemColors.Control;

            // Resaltar boton seleccionado
            if (baseActual == 10)
                btnDecimal.BackColor = Color.LightGreen;

            else if (baseActual == 2)
                btnBIN.BackColor = Color.LightGreen;

            else if (baseActual == 16)
                btbHEX.BackColor = Color.LightGreen;

            else if (baseActual == 8)
                btnOctal.BackColor = Color.LightGreen;

            CrearTeclado();
        }

        // Crear teclado automaticamente
        private void CrearTeclado()
        {
            flpTeclado.Controls.Clear();

            string digitos = "";

            if (baseActual == 10)
                digitos = "0123456789";

            else if (baseActual == 2)
                digitos = "01";

            else if (baseActual == 16)
                digitos = "0123456789ABCDEF";

            else if (baseActual == 8)
                digitos = "01234567";

            // Crear botones
            foreach (char digito in digitos)
            {
                Button boton = new Button();

                boton.Text = digito.ToString();
                boton.Width = 65;
                boton.Height = 55;

                boton.Font = new Font(
                    "Arial", 14, FontStyle.Bold);

                boton.Margin = new Padding(5);

                boton.Click += Numero_Click;

                flpTeclado.Controls.Add(boton);
            }
        }

        // Seleccionar decimal
        private void Decimal_Click(object sender, EventArgs e)
        {
            CambiarModo(10);
        }

        // Seleccionar binario
        private void Binario_Click(object sender, EventArgs e)
        {
            CambiarModo(2);
        }

        // Seleccionar hexadecimal
        private void Hex_Click(object sender, EventArgs e)
        {
            CambiarModo(16);
        }

        // Seleccionar octal
        private void Octal_Click(object sender, EventArgs e)
        {
            CambiarModo(8);
        }

        // Introducir numeros
        private void Numero_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevoNumero || textBotxtpantalla.Text == "0")
            {
                textBotxtpantalla.Text = boton.Text;
                nuevoNumero = false;
            }
            else
            {
                textBotxtpantalla.Text += boton.Text;
            }
        }

        // Seleccionar operacion
        private void Operacion_Click(object sender, EventArgs e)
        {
            try
            {
                primerNumero = Convert.ToInt64(
                    textBotxtpantalla.Text, baseActual);
            }
            catch
            {
                MessageBox.Show("Numero no valido.");
                return;
            }

            Button boton = (Button)sender;

            if (boton.Name == "btnSumar")
                operacion = "+";

            else if (boton.Name == "btnRestar")
                operacion = "-";

            else if (boton.Name == "btnMultiplicar")
                operacion = "*";

            else if (boton.Name == "btnDividir")
                operacion = "/";

            nuevoNumero = true;
        }

        // Calcular resultado
        private void Igual_Click(object sender, EventArgs e)
        {
            long segundoNumero;
            long resultado = 0;

            try
            {
                segundoNumero = Convert.ToInt64(
                    textBotxtpantalla.Text, baseActual);
            }
            catch
            {
                MessageBox.Show("Numero no valido.");
                return;
            }

            if (operacion == "+")
                resultado = primerNumero + segundoNumero;

            else if (operacion == "-")
                resultado = primerNumero - segundoNumero;

            else if (operacion == "*")
                resultado = primerNumero * segundoNumero;

            else if (operacion == "/")
            {
                if (segundoNumero == 0)
                {
                    MessageBox.Show(
                        "No se puede dividir entre cero.");
                    return;
                }

                resultado = primerNumero / segundoNumero;
            }
            else
            {
                return;
            }

            // Mostrar resultado en la base seleccionada
            if (resultado < 0)
            {
                textBotxtpantalla.Text = "-" +
                    Convert.ToString(-resultado, baseActual).ToUpper();
            }
            else
            {
                textBotxtpantalla.Text =
                    Convert.ToString(resultado, baseActual).ToUpper();
            }

            operacion = "";
            nuevoNumero = true;
        }

        // Limpiar pantalla
        private void Clear_Click(object sender, EventArgs e)
        {
            textBotxtpantalla.Text = "0";

            primerNumero = 0;
            operacion = "";

            nuevoNumero = true;
        }

        // Borrar ultimo caracter
        private void Backspace_Click(object sender, EventArgs e)
        {
            if (textBotxtpantalla.Text.Length > 1)
            {
                textBotxtpantalla.Text =
                    textBotxtpantalla.Text.Substring(
                    0, textBotxtpantalla.Text.Length - 1);
            }
            else
            {
                textBotxtpantalla.Text = "0";
            }
        }

        // Eventos anteriores del diseñador
        private void btbHEX_Click(object sender, EventArgs e) { }
        private void btnHEX_Click(object sender, EventArgs e) { }
        private void button14_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }

        private void textBotxtpantalla_TextChanged(
            object sender, EventArgs e)
        { }

        private void flpTeclado_Paint(
            object sender, PaintEventArgs e)
        { }
    }
}