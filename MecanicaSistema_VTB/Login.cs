namespace MecanicaSistema_VTB
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        //private void btnEntrar_Click(object sander, EventArgs e)
        //{
        //    if (txtLogin.Text == "Jorge" && txtSenha.Text == "Richard")
        //    {
        //        Telainicial inicio = new Telainicial();
        //        inicio.ShowDialog();
        //        this.Hide();
        //    }
        //}

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            if (txtLogin.Text == "Victor" && txtSenha.Text == "1203")
            {
                Telainicial inicio = new Telainicial();
                
                this.Hide();

                inicio.ShowDialog();
            }
        }
    }
}
