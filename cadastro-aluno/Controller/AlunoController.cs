using cadastro_aluno.Models;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace cadastro_aluno.Controller
{
    public class AlunoController
    {
        private readonly MainWindow view;

        private List<Aluno> alunos;


        private int proximoId = 1;

        public AlunoController(MainWindow view)
        {
            this.view = view;
            this.alunos = new List<Aluno>();

        }

        public void adicionarAluno(string nome, string email)
        {
            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email))
            {
                System.Windows.MessageBox.Show("Nome e Email são obrigatórios.", "Erro de validação");
                return;
            }

            var novoAluno = new Aluno(proximoId++, nome, email, DateTime.Now );

            alunos.Add(novoAluno);

            view.atualizarListaAlunos(alunos);

        }
    }
}
