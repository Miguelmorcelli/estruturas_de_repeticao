namespace ProjetoEstruturasEmAcao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            for (int i = 1; i <= 100; i++)
            {
                int quadrado = i * i;

                listBox1.Items.Add(i + "² = " + quadrado);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            int numero = int.Parse(txtValor1.Text);

            for (int i = 1; i <= 10; i++)
            {
                listBox1.Items.Add($"{numero} x {i} = {numero * i}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            int numero = int.Parse(txtValor1.Text);
            long fatorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                fatorial *= i;
            }

            listBox1.Items.Add($"O fatorial de {numero} é {fatorial}");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            double valor = double.Parse(txtValor1.Text);
            double porcentagem = double.Parse(txtValor2.Text);

            double resultado = valor * porcentagem / 100;

            listBox1.Items.Add($"{porcentagem}% de {valor} = {resultado}");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            string senha = txtValor2.Text;

            if (senha == "1234")
            {
                listBox1.Items.Add("Acesso permitido.");
            }
            else
            {
                listBox1.Items.Add("Senha incorreta.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            int limite = int.Parse(txtValor1.Text);

            for (int numero = 2; numero <= limite; numero++)
            {
                bool primo = true;

                for (int i = 2; i < numero; i++)
                {
                    if (numero % i == 0)
                    {
                        primo = false;
                        break;
                    }
                }

                if (primo)
                {
                    listBox1.Items.Add(numero);
                }
            }
        }
    }
}
