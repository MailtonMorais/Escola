using Escola.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escola
{
    public class Servico
    {

        List<Prova> provas = new List<Prova>();

        List<Relatorio> relatorios = new List<Relatorio>();
   
        public void AdicionarProva(Prova prova)
        { 
          provas.Add(prova);
        }


        public void CriaRelatorios()
        {
            var nomesAlunos = provas.Select(prova => prova.Aluno.Nome).ToHashSet();
            var qtdProvasAluno = 0;
            var totalNotas = 0.0;
            var media = 0.0;
            var situacao = "";


            foreach (var aluno in nomesAlunos)
            {
                totalNotas = provas.Where(p => p.Aluno.Nome.Equals(aluno)).Sum(p => p.Nota);
                qtdProvasAluno = provas.Count(p => p.Aluno.Nome.Equals(aluno));
                media = totalNotas / qtdProvasAluno;

                if (media >= 7.0) situacao = "Aprovado";
                if (media < 7.0) situacao = "Recuperação";
                if(media < 5.0) situacao = "Reprovado";
               
                relatorios.Add(new Relatorio()
                {
                    NomeAluno = aluno,
                    TotalNotas = totalNotas,
                    Media = media,
                    Situacao = situacao
                });

            }
      
        }

        public void ImprimeRelatorios()
        {
           foreach (var relatorio in relatorios)
            {
                Console.WriteLine($"Nome do Aluno: {relatorio.NomeAluno}");
                Console.WriteLine($"Total de Notas: {relatorio.TotalNotas}");
                Console.WriteLine($"Média: {relatorio.Media}");
                Console.WriteLine($"Situação: {relatorio.Situacao}");
                Console.WriteLine("--------------------------------------------------");
            }
        }
    }
}
