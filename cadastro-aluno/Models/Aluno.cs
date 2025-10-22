using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cadastro_aluno.Models
{
    public class Aluno
    {
        public int idAluno { get; set; }
        public String nomeAluno { get; set; }
        public String emailAluno { get; set; }
        public DateTime dataCadastro { get; set; }


        public Aluno(int idAluno, string nomeAluno, string emailAluno, DateTime dataCadastro)
        {
            this.idAluno = idAluno;
            this.nomeAluno = nomeAluno;
            this.emailAluno = emailAluno;
            this.dataCadastro = dataCadastro;
        }
    }
}
