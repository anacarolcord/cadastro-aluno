using cadastro_aluno.Controller;
using cadastro_aluno.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace cadastro_aluno
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AlunoController alunoController;
        public MainWindow()
        {
            InitializeComponent();

            alunoController = new AlunoController(this);
        }

        private void BtnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            alunoController.adicionarAluno(txtNome.Text, txtEmail.Text);

            txtNome.Clear();
            txtEmail.Clear();
            txtNome.Focus();
        }

        public void atualizarListaAlunos(List<Aluno> alunos)
        {
            dgAlunos.ItemsSource = null;
            dgAlunos.ItemsSource = alunos;
        }
    }
}
