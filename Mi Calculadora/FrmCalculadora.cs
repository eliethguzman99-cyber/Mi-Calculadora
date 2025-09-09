namespace Mi_Calculadora
{
    public partial class FrmCalculadora : Form
    {
        string operador = "";
        double num1 = 0;
        double num2 = 0;

        double storedNumber = 0;

        public FrmCalculadora()
        {
            InitializeComponent();
        }

        private void VisualizarNumero(string s)
        {
            if (ctPantalla.Text == "0")
                ctPantalla.Text = "";

            ctPantalla.Text += s;
        }

        private void Operar(string op)
        {
            operador = op;
            num1 = double.Parse(ctPantalla.Text);
            ctPantalla.Text = "0";
        }

        private void btReset_Click(object sender, EventArgs e)
        {
            ctPantalla.Text = "0";
            num1 = 0;
            num2 = 0;
            operador = "";
        }

        private void btBackspace_Click(object sender, EventArgs e)
        {
            if (ctPantalla.Text.Length == 1)
                ctPantalla.Text = "0";
            else
                ctPantalla.Text = ctPantalla.Text.Substring(0, ctPantalla.Text.Length - 1);
        }

        private void btNum1_Click(object sender, EventArgs e) => VisualizarNumero("1");
        private void btNum2_Click(object sender, EventArgs e) => VisualizarNumero("2");
        private void btNum3_Click(object sender, EventArgs e) => VisualizarNumero("3");
        private void btNum4_Click(object sender, EventArgs e) => VisualizarNumero("4");
        private void btNum5_Click(object sender, EventArgs e) => VisualizarNumero("5");
        private void btNum6_Click(object sender, EventArgs e) => VisualizarNumero("6");
        private void btNum7_Click(object sender, EventArgs e) => VisualizarNumero("7");
        private void btNum8_Click(object sender, EventArgs e) => VisualizarNumero("8");
        private void btNum9_Click(object sender, EventArgs e) => VisualizarNumero("9");

        private void btNum0_Click(object sender, EventArgs e)
        {
            if (ctPantalla.Text != "0")
                ctPantalla.Text += "0";
        }

        private void btPunto_Click(object sender, EventArgs e)
        {
            if (!ctPantalla.Text.Contains("."))
                ctPantalla.Text += ".";
        }

        private void btMas_Click(object sender, EventArgs e) => Operar("+");
        private void btMenos_Click(object sender, EventArgs e) => Operar("-");
        private void btMultiplicacion_Click(object sender, EventArgs e) => Operar("*");
        private void btDivision_Click(object sender, EventArgs e) => Operar("/");

        private void btIgual_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(ctPantalla.Text);

            switch (operador)
            {
                case "+":
                    ctPantalla.Text = (num1 + num2).ToString();
                    break;
                case "-":
                    ctPantalla.Text = (num1 - num2).ToString();
                    break;
                case "*":
                    ctPantalla.Text = (num1 * num2).ToString();
                    break;
                case "/":
                    ctPantalla.Text = (num1 / num2).ToString();
                    break;
                case "^y": // x^y
                    ctPantalla.Text = Math.Pow(num1, num2).ToString();
                    break;
                case "^": // botón de exponente directo
                    ctPantalla.Text = Math.Pow(num1, num2).ToString();
                    break;
                default:
                    break;
            }
        }

        private void FrmCalculadora_Load(object sender, EventArgs e)
        {

        }

        private void btExponencial_Click(object sender, EventArgs e)
        {
            Operar("^y");
        }

        private void btXCuadrado_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(ctPantalla.Text);
            ctPantalla.Text = (num1 * num1).ToString();
        }

        private void btUnoSobreX_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(ctPantalla.Text);
            ctPantalla.Text = (1 / num1).ToString();
        }

        private void btRaizCuadrada_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(ctPantalla.Text);
            ctPantalla.Text = Math.Sqrt(num1).ToString();
        }

        // ---- MEMORIA ----
        private void btMemoryStore_Click(object sender, EventArgs e)
        {
            storedNumber = Math.PI; // Se asigna valor de pi al botón π
            ctPantalla.Text = storedNumber.ToString();
        }

        private void btMemoryRecall_Click(object sender, EventArgs e)
        {
            ctPantalla.Text = storedNumber.ToString();
        }

        private void btMemoryClear_Click(object sender, EventArgs e)
        {
            storedNumber = 0;
        }

        private void btMemoryAdd_Click(object sender, EventArgs e)
        {
            storedNumber += double.Parse(ctPantalla.Text);
        }

        private void btMemorySubstract_Click(object sender, EventArgs e)
        {
            storedNumber -= double.Parse(ctPantalla.Text);
        }

        // ---- BOTÓN ^ (exponente directo) ----
        private void btexpo_Click(object sender, EventArgs e)
        {
            Operar("^");
        }

        // ---- BOTÓN LOG ----
        private void log_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(ctPantalla.Text);
            ctPantalla.Text = Math.Log10(num1).ToString(); // log base 10
        }
    }
}
