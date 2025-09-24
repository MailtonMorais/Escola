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

       List<Relatorio>  relatorios = new List<Relatorio>();

        public void AdicionarProva(Prova prova)
        { 
          provas.Add(prova);
        }


        public void CriaRelatorios()
        {
            var relatorio = new Relatorio();

            var totalNotas = 0.0;
            var media = 0.0;

            foreach (var prova in provas)
            {
                switch (prova.Aluno.Nome)
                {
                    case "Mailton":
                        totalNotas += prova.Nota;
                        relatorio.NomeAluno = prova.Aluno.Nome;
                        relatorio.TotalNotas = totalNotas;
                        relatorio.Media = media;
                        if (media >= 7)
                        {
                            relatorio.Situacao = "Aprovado";
                        }
                        else if (media >= 5 && media < 7)
                        {
                            relatorio.Situacao = "Recuperação";
                        }
                        else
                        {
                            relatorio.Situacao = "Reprovado";
                        }
                        relatorios.Add(relatorio);
                        break;

                }
                   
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
