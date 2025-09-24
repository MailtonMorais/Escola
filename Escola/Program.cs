/* 
 * Cria um programa(método) para gravar uma lista de provas. ok
Prova deve ter o nome do aluno, nota da prova e matéria. = ok
Aluno tem nome e idade = ok
Criar um programa que receberá uma lista de provas e retorna o nome do aluno,
total das notas, media e a situação do aluno(se foi aprovado etc..)
*/

using Escola;
using Escola.Model;

var aluno1 = new Aluno() {Nome = "Mailton", Idade = 30};
var aluno2 = new Aluno() { Nome = "Marcelo", Idade = 38 };

var prova1 = new Prova() { Aluno = aluno1, Materia = "Matemática", Nota = 7.0 };
var prova2 = new Prova() { Aluno = aluno1, Materia = "Português", Nota = 6.0 };

var prova3 = new Prova() { Aluno = aluno2, Materia = "Matemática", Nota = 8.0 };
var prova4 = new Prova() { Aluno = aluno2, Materia = "Português", Nota = 9.0 };

var servico = new Servico();
servico.AdicionarProva(prova1);
servico.AdicionarProva(prova2);
servico.AdicionarProva(prova3);
servico.AdicionarProva(prova4);

servico.CriaRelatorios();
servico.ImprimeRelatorios();
