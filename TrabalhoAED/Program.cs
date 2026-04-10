namespace SistemaAcademico
{
    //CLASSE BASE (Herança)
    public abstract class Entidade
    {
        private int _id;
        private string _nome;

        // Propriedades para acessar os atributos privados
        public int Id { get => _id; set => _id = value; }
        public string Nome { get => _nome; set => _nome = value; }
    }

    //classe filhas
    public class Aluno : Entidade
    {
        private int _idade;
        public int Idade { get => _idade; set => _idade = value; }
        public override string ToString() => $"{Id};{Nome};{Idade}";
    }

    public class Disciplina : Entidade
    {
        private double _notaMinima;
        public double NotaMinima { get => _notaMinima; set => _notaMinima = value; }
        public override string ToString() => $"{Id};{Nome};{NotaMinima}";
    }

    public class Matricula
    {
        private int _numMat;
        private int _codDisc;
        private double _nota1;
        private double _nota2;

        public int NumMat { get => _numMat; set => _numMat = value; }
        public int CodDisc { get => _codDisc; set => _codDisc = value; }
        public double Nota1 { get => _nota1; set => _nota1 = value; }
        public double Nota2 { get => _nota2; set => _nota2 = value; }
        public override string ToString() => $"{NumMat};{CodDisc};{Nota1};{Nota2}";
    }

    class Program
    {
        // Vetores em memória (Listas)
        static List<Aluno> listaAlunos = new List<Aluno>();
        static List<Disciplina> listaDisciplinas = new List<Disciplina>();
        static List<Matricula> listaMatriculas = new List<Matricula>();

        static void Main(string[] args)
        {
            // Tenta carregar os dados assim que o programa inicia
            CarregarDados();

            int opcao = 0;
            while (opcao != 4)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTÃO ACADÊMICA ===");
                Console.WriteLine("1 - Consultas");
                Console.WriteLine("2 - Cadastros (Alunos, Disciplinas, Notas)");
                Console.WriteLine("3 - Salvar Dados (Gravar nos arquivos .dat)");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha uma opção: ");

                if (int.TryParse(Console.ReadLine(), out opcao))
                {
                    switch (opcao)
                    {
                        case 1: MenuConsultas(); break;
                        case 2: MenuCadastros(); break;
                        case 3: SalvarDados(); break;
                        case 4: Console.WriteLine("Encerrando..."); break;
                    }
                }
            }
        }

        // Cadastros e Validações
        static void MenuCadastros()
        {
            Console.Clear();
            Console.WriteLine("1- Novo Aluno | 2- Nova Disciplina | 3- Matricular | 4- Lançar Notas | 5- Remover");
            string op = Console.ReadLine();

            try
            {
                if (op == "1")
                {
                    Console.Write("Matrícula: "); int id = int.Parse(Console.ReadLine());
                    if (listaAlunos.Any(x => x.Id == id)) throw new Exception("Esta matrícula já existe.");

                    Aluno a = new Aluno { Id = id };
                    Console.Write("Nome: "); a.Nome = Console.ReadLine();
                    Console.Write("Idade: "); a.Idade = int.Parse(Console.ReadLine());
                    listaAlunos.Add(a);
                }
                else if (op == "2")
                {
                    Console.Write("Código: "); int cod = int.Parse(Console.ReadLine());
                    if (listaDisciplinas.Any(x => x.Id == cod)) throw new Exception("Este código já existe.");

                    Disciplina d = new Disciplina { Id = cod };
                    Console.Write("Nome: "); d.Nome = Console.ReadLine();
                    Console.Write("Nota Mínima: "); d.NotaMinima = double.Parse(Console.ReadLine());
                    listaDisciplinas.Add(d);
                }
                else if (op == "3")
                {
                    Console.Write("Matrícula do Aluno: "); int m = int.Parse(Console.ReadLine());
                    Console.Write("Cód. Disciplina: "); int c = int.Parse(Console.ReadLine());

                    if (listaMatriculas.Any(x => x.NumMat == m && x.CodDisc == c)) throw new Exception("Vínculo já existe.");
                    if (!listaAlunos.Any(x => x.Id == m) || !listaDisciplinas.Any(x => x.Id == c)) throw new Exception("Aluno ou Disciplina inexistente.");

                    listaMatriculas.Add(new Matricula { NumMat = m, CodDisc = c });
                }
                else if (op == "4")
                {
                    Console.Write("Matrícula: "); int m = int.Parse(Console.ReadLine());
                    Console.Write("Cód. Disciplina: "); int c = int.Parse(Console.ReadLine());
                    var item = listaMatriculas.Find(x => x.NumMat == m && x.CodDisc == c);
                    if (item == null) throw new Exception("Matrícula não localizada.");

                    Console.Write("Nota 1: "); item.Nota1 = double.Parse(Console.ReadLine());
                    Console.Write("Nota 2: "); item.Nota2 = double.Parse(Console.ReadLine());
                }
                else if (op == "5") // Remover
                {
                    Console.WriteLine("1- Remover Aluno | 2- Remover Disciplina");
                    string sub = Console.ReadLine();
                    if (sub == "1")
                    {
                        Console.Write("Matrícula: "); int id = int.Parse(Console.ReadLine());
                        listaAlunos.RemoveAll(x => x.Id == id);
                        listaMatriculas.RemoveAll(x => x.NumMat == id);
                    }
                    else
                    {
                        Console.Write("Código: "); int cod = int.Parse(Console.ReadLine());
                        listaDisciplinas.RemoveAll(x => x.Id == cod);
                        listaMatriculas.RemoveAll(x => x.CodDisc == cod);
                    }
                }
                Console.WriteLine("Sucesso!");
            }
            catch (Exception ex) { Console.WriteLine("Erro: " + ex.Message); }
            Console.ReadKey();
        }

        // Consultas
        static void MenuConsultas()
        {
            Console.Clear();
            Console.WriteLine("1- Listar Alunos | 2- Listar Disciplinas | 3- Alunos de uma Disciplina | 4- Disciplinas de um Aluno");
            string op = Console.ReadLine();

            if (op == "1")
                listaAlunos.ForEach(a => Console.WriteLine(a.ToString()));
            else if (op == "2")
                listaDisciplinas.ForEach(d => Console.WriteLine(d.ToString()));
            else if (op == "3")
            {
                Console.Write("Código da Disciplina: "); int c = int.Parse(Console.ReadLine());
                var d = listaDisciplinas.Find(x => x.Id == c);
                if (d != null)
                {
                    Console.WriteLine($"\n--- Alunos em {d.Nome} ---");
                    var res = from m in listaMatriculas
                              join a in listaAlunos on m.NumMat equals a.Id
                              where m.CodDisc == c
                              select new { a.Nome, m.Nota1, m.Nota2 };
                    foreach (var x in res) Console.WriteLine($"- {x.Nome} (N1: {x.Nota1}, N2: {x.Nota2})");
                }
            }
            else if (op == "4")
            {
                Console.Write("Matrícula do Aluno: "); int ma = int.Parse(Console.ReadLine());
                var a = listaAlunos.Find(x => x.Id == ma);
                if (a != null)
                {
                    Console.WriteLine($"\n--- Disciplinas de {a.Nome} ---");
                    var res = from m in listaMatriculas
                              join d in listaDisciplinas on m.CodDisc equals d.Id
                              where m.NumMat == ma
                              select d.Nome;
                    foreach (var n in res) Console.WriteLine($"- {n}");
                }
            }
            Console.ReadKey();
        }

        // Salvar dados, como .dat
        static void SalvarDados()
        {
            try
            {
                // File.WriteAllLines cria o arquivo se não existir e sobrescreve com os dados novos
                File.WriteAllLines("aluno.dat", listaAlunos.Select(x => x.ToString()));
                File.WriteAllLines("disciplina.dat", listaDisciplinas.Select(x => x.ToString()));
                File.WriteAllLines("matricula.dat", listaMatriculas.Select(x => x.ToString()));
                Console.WriteLine("Os arquivos .dat foram atualizados com sucesso!");
            }
            catch (Exception ex) { Console.WriteLine("Erro ao salvar arquivos: " + ex.Message); }
            Console.ReadKey();
        }

        // Carregamento automático ao abrir o programa
        static void CarregarDados()
        {
            if (File.Exists("aluno.dat"))
                foreach (var l in File.ReadAllLines("aluno.dat"))
                {
                    var p = l.Split(';');
                    listaAlunos.Add(new Aluno { Id = int.Parse(p[0]), Nome = p[1], Idade = int.Parse(p[2]) });
                }

            if (File.Exists("disciplina.dat"))
                foreach (var l in File.ReadAllLines("disciplina.dat"))
                {
                    var p = l.Split(';');
                    listaDisciplinas.Add(new Disciplina { Id = int.Parse(p[0]), Nome = p[1], NotaMinima = double.Parse(p[2]) });
                }

            if (File.Exists("matricula.dat"))
                foreach (var l in File.ReadAllLines("matricula.dat"))
                {
                    var p = l.Split(';');
                    listaMatriculas.Add(new Matricula { NumMat = int.Parse(p[0]), CodDisc = int.Parse(p[1]), Nota1 = double.Parse(p[2]), Nota2 = double.Parse(p[3]) });
                }
        }
    }
}