namespace Formulario_Dados_Pessoais
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Impede que o usuário redimensione o formulário arrastando as bordas
            this.MaximizeBox = false; // Desativa o botão de maximizar no canto superior direito da janela.
            this.MinimizeBox = false; // Desativa o botão de minimizar
            this.SizeGripStyle = SizeGripStyle.Hide; // Esconde o botão de redimensionamento no canto inferior direito
        }



        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text; // Obtém o texto do TextBox de nome
            string idade = txtIdade.Text; // Obtém o texto do TextBox de idade
            string genero = cmbGenero.SelectedItem?.ToString() ?? "Não especificado"; // Obtém o item selecionado no ComboBox de gênero, ou "Não especificado" se nada estiver selecionado

            lblMostraDados.Text = $"Nome: {nome}\nIdade: {idade}\nGênero: {genero}"; // Exibe os dados na Label

            if (cmbGenero.SelectedItem != null) // Verifica se um gênero foi selecionado
            {
                string caminhoImagem = ""; // Inicializa a variável para o caminho da imagem

                switch (genero) // Verifica o gênero selecionado
                {
                    case "Masculino": 
                        caminhoImagem = @"C:\Users\Usuario\OneDrive - SENAC em Minas - EDU\Exercicio c#\Formulario Dados Pessoais\imagens\homem.jpeg"; 
                        picImagem.SizeMode = PictureBoxSizeMode.StretchImage; // Define o modo de exibição da imagem
                        break;
                    case "Feminino":
                        caminhoImagem = @"C:\Users\Usuario\OneDrive - SENAC em Minas - EDU\Exercicio c#\Formulario Dados Pessoais\imagens\mulher.jpeg";
                        picImagem.SizeMode = PictureBoxSizeMode.StretchImage;
                        break;
                    default:
                        picImagem.Image = null; // Se o gênero não for masculino ou feminino, não exibe imagem
                        return; // Sai do método
                }

                if (File.Exists(caminhoImagem)) // Verifica se o arquivo de imagem existe
                {
                    picImagem.Image = Image.FromFile(caminhoImagem); // Carrega a imagem do arquivo
                }
                else
                {
                    MessageBox.Show("Imagem não encontrada no caminho especificado."); // Exibe mensagem de erro se a imagem não for encontrada
                    picImagem.Image = null; // Limpa a imagem exibida
                }

            }
        }
    }
}
