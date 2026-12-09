namespace CadastroCliente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Verificação se o campo txtNome está vazio
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                //Mensagem de aviso ao usuário (janela de alerta)
                MessageBox.Show("ô seu animal, preenche o campo de nome", "ALERTA");

                //Limpar os campos
                txtNome.Clear();

                // Focar no erro (coloca o cursor piscando onde está errado)
                txtNome.Focus();

                //Parar a execução do código, para não continuar
                return;
            }
            if (string.IsNullOrWhiteSpace(txtIdade.Text))
            {
                //Mensagem de aviso ao usuário (janela de alerta)
                MessageBox.Show("ô seu animal, preenche o campo de idade", "ALERTA");

                //Limpar os campos
                txtIdade.Clear();

                // Focar no erro (coloca o cursor piscando onde está errado)
                txtIdade.Focus();

                //Parar a execução do código, para não continuar
                return;
            }
            else
            {
                //Mensagem caso os dois campos sejam preenchidos
                MessageBox.Show("BOA! PARABÉNS PELO MÍNIMO", "SUCESSO");

                //Resetar os campos
                txtNome.Clear();
                txtIdade.Clear();
                txtNome.Focus();

            }
        }
    }
}
