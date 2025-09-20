using McpTodoServer.ContainerApp.Data;
using McpTodoServer.ContainerApp.Helpers;
using McpTodoServer.ContainerApp.Repositories;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connection = new SqliteConnection("Filename=:memory:");
connection.Open();

builder.Services.AddSingleton(connection);

builder.Services.AddDbContext<TodoDbContext>(options => options.UseSqlite(connection));
builder.Services.AddScoped<ITodoRepository, TodoRepository>();

builder.Services.AddMcpServer()
                .WithHttpTransport(o => o.Stateless = true)
                .WithToolsFromAssembly();

var app = builder.Build();

// Initialise the database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.MapMcp("/mcp");

app.Run();

static void DisplayAsciiArt()
{
    var arts = new[]
    {
        "  🐒   ",
        "  🙈   ",
        "  🙉   ",
        "  🙊   "
    };
    var random = new Random();
    Console.WriteLine(arts[random.Next(arts.Length)]);
}

static void MainMenu()
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("Monkey App Menu");
        Console.WriteLine("1. List all monkeys");
        Console.WriteLine("2. Get details for a specific monkey by name");
        Console.WriteLine("3. Get a random monkey");
        Console.WriteLine("4. Exit app");
        Console.Write("Choose an option: ");

        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                Console.Clear();
                foreach (var monkey in MonkeyHelper.GetAllMonkeys())
                {
                    Console.WriteLine($"ID: {monkey.Id}, Name: {monkey.Name}, Age: {monkey.Age}, Species: {monkey.Species}");
                }
                break;
            case "2":
                Console.Clear();
                Console.Write("Enter monkey name: ");
                var name = Console.ReadLine();
                var monkeyByName = MonkeyHelper.FindMonkeyByName(name);
                if (monkeyByName != null)
                {
                    Console.WriteLine($"ID: {monkeyByName.Id}, Name: {monkeyByName.Name}, Age: {monkeyByName.Age}, Species: {monkeyByName.Species}");
                }
                else
                {
                    Console.WriteLine("Monkey not found.");
                }
                break;
            case "3":
                Console.Clear();
                var randomMonkey = MonkeyHelper.GetRandomMonkey();
                Console.WriteLine($"ID: {randomMonkey.Id}, Name: {randomMonkey.Name}, Age: {randomMonkey.Age}, Species: {randomMonkey.Species}");
                DisplayAsciiArt();
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Invalid choice. Try again.");
                break;
        }

        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
    }
}

MainMenu();
