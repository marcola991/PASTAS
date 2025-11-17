namespace API_VIACEP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_sai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exe_busca()
        {
            if (!int.TryParse(txt_cep.Text, out int cep))
            {
                MessageBox.Show("Tem erro nesse CEP aí irmão",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            BuscaCEP busca = BuscaCEP.Buscar(cep);

            if (busca != null)
            {
                txt_rua.Text = busca.Rua;
                txt_bair.Text = busca.Bairro;
                txt_cid.Text = busca.Cidade;
                txt_estad.Text = busca.Estado;
                txt_ddd.Text = busca.Ddd;
            }

            else
            {
                limpar();
                MessageBox.Show("Após uma busca detalhada, foi deduzido que eu não encontrei as informações do CEP solicitado.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        public void limpar()
        {
            txt_rua.Text = "";
            txt_bair.Text = "";
            txt_cid.Text = "";
            txt_estad.Text = "";
            txt_ddd.Text = "";
        }

        private void btn_bus_Click(object sender, EventArgs e)
        {
            exe_busca();
        }

        private void txt_cep_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                exe_busca();
                e.SuppressKeyPress = true;
            }
        }
    }
}