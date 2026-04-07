using Microsoft.EntityFrameworkCore;

var connectionString = "Server=localhost,1433;Database=CrudDentistas;User Id=sa;Password=Senha@1234;TrustServerCertificate=True";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer(connectionString)
    .Options;

var context = new AppDbContext(options);

while(true)
{
    Console.WriteLine("\n=== CRUD DENTISTAS ===");
    Console.WriteLine("1 - Listar dentistas");
    Console.WriteLine("2 - Cadastrar dentista");
    Console.WriteLine("3 - Atualizar dentista");
    Console.WriteLine("4 - Deletar dentista");
    Console.WriteLine("0 - Sair");
    Console.Write("\nEscolha uma opção: ");

    var opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            var dentistas = await context.Dentistas.ToListAsync();
            if (dentistas.Count == 0)
            {
                Console.WriteLine("Nenhum dentista cadastrado.");
            }
            else
            {
                foreach (var d in dentistas)
                {
                    Console.WriteLine($"\nId: {d.Id} | Nome: {d.Nome} | CRO: {d.CRO} | Especialidade: {d.Especialidade} | Telefone: {d.Telefone}");
                }
            }
            break;
        
        case "2":
            Console.Write("Nome: ");
            var nome = Console.ReadLine();

            Console.Write("CRO: ");
            var cro = Console.ReadLine();

            Console.Write("Especialidade: ");
            var especialidade = Console.ReadLine();

            Console.Write("Telefone: ");
            var telefone = Console.ReadLine();

            var novoDentista = new Dentista
            {
                Nome = nome ?? "",
                CRO = cro ?? "",
                Especialidade = especialidade ?? "",
                Telefone = telefone ?? ""
            };

            context.Dentistas.Add(novoDentista);
            await context.SaveChangesAsync();
            Console.WriteLine("Dentista cadastrado com sucesso!");
            break;

        case "3":
            Console.Write("Número do id do dentista que deseja atualizar: ");
            var idAtualizar = int.Parse(Console.ReadLine() ?? "");

            var dentistaAtualizar = await context.Dentistas.FindAsync(idAtualizar);
            if (dentistaAtualizar == null)
            {
                Console.WriteLine("Dentista não encontrado.");
                break;
            }

            Console.Write($"Nome ({dentistaAtualizar.Nome}): ");
            var novoNome = Console.ReadLine();
            if (!string.IsNullOrEmpty(novoNome))
                dentistaAtualizar.Nome = novoNome;

            Console.Write($"CRO ({dentistaAtualizar.CRO}): ");
            var novoCro = Console.ReadLine();
            if (!string.IsNullOrEmpty(novoCro))
                dentistaAtualizar.CRO = novoCro;

            Console.Write($"Especialidade ({dentistaAtualizar.Especialidade}): ");
            var novaEspecialidade = Console.ReadLine();
            if (!string.IsNullOrEmpty(novaEspecialidade))
                dentistaAtualizar.Especialidade = novaEspecialidade;

            Console.Write($"Telefone ({dentistaAtualizar.Telefone}): ");
            var novoTelefone = Console.ReadLine();
            if (!string.IsNullOrEmpty(novoTelefone))
                dentistaAtualizar.Telefone = novoTelefone;

            await context.SaveChangesAsync();
            Console.WriteLine("Dentista atualizado com sucesso!");
            break;

        case "4":
            Console.WriteLine("Digite o número do id do dentista que deseja excluir: ");
            var idDeletar = int.Parse(Console.ReadLine() ?? "0");
            var dentistaDeletar = await context.Dentistas.FindAsync(idDeletar);
            if (dentistaDeletar == null)
            {
                Console.WriteLine("Dentista não encontrado.");
                break;
            }

            context.Dentistas.Remove(dentistaDeletar);
            await context.SaveChangesAsync();
            Console.WriteLine("Dentista deletado com sucesso!");
            break;
        
        case "0":
            Console.WriteLine("Saindo...");
            return;

        default:
            Console.WriteLine("Opção inválida.");
            break;
        
    }
}

public class Dentista
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string CRO { get; set; } = string.Empty;
    public string Especialidade { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Dentista> Dentistas { get; set; }
}