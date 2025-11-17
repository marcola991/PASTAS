namespace CadastroDeAluno_Omar
{
    public partial class Form1 : Form
    {
        Aluno aluno = new Aluno();
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            inserir_dados();
        }

        private void btn_exi_Click(object sender, EventArgs e)
        {
            exibir_dados();
        }

        public void exibir_dados()
        {
            MessageBox.Show($"Curso: {aluno.Curso}\n" +
                            $"Aluno: {aluno.Alunoo}\n" +
                            $"CPF: {aluno.Cpf}\n" +
                            $"Idade: {aluno.Idade}",
                            "Informação",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        public void inserir_dados()
        {
            aluno.Curso = txt_cur.Text;
            aluno.Alunoo = txt_alu.Text;
            aluno.Cpf = msk_cpf.Text;
            aluno.Idade = int.Parse(txt_idad.Text);

            MessageBox.Show($"Cadastro Concluído ",
                            "Informação",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}