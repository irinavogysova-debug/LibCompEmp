using libCompEmp;

namespace CEConsole;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Инициализация контекста, репозитория и фабрики
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать компании");
            Console.WriteLine("3. Добавить сотрудника");
            Console.WriteLine("4. Показать сотрудников компании");
            Console.WriteLine("0. Выход");
            Console.Write("Выбор: ");

            var choice = Console.ReadLine();
            if (choice == "0") break;

            switch (choice)
            {
                case "1":
                    Console.Write("Название компании: ");
                    var cName = Console.ReadLine();
                    var c = repo.AddCompany(cName!);
                    Console.WriteLine(c != null ? $"Добавлена компания [{c.Id}] {c.Name}" : "Ошибка");
                    break;

                case "2":
                    Console.WriteLine("=== Компании ===");
                    foreach (var comp in repo.GetCompanies())
                        Console.WriteLine($"[{comp.Id}] {comp.Name} — сотрудников: {comp.Employees.Count}");
                    break;

                case "3":
                    Console.Write("ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int cid)) break;
                    Console.Write("Имя сотрудника: ");
                    var eName = Console.ReadLine();
                    var e = repo.AddEmployee(eName!, cid);
                    Console.WriteLine(e != null ? $"Добавлен сотрудник [{e.Id}] {e.Name}" : "Компания не найдена");
                    break;

                case "4":
                    Console.Write("ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int viewCid)) break;
                    var targetComp = repo.GetCompany(viewCid);
                    if (targetComp == null) { Console.WriteLine("Компания не найдена"); break; }
                    Console.WriteLine($"=== Сотрудники [{targetComp.Id}] {targetComp.Name} ===");
                    foreach (var emp in repo.GetEmployees(targetComp))
                        Console.WriteLine($"[{emp.Id}] {emp.Name}");
                    break;
            }
        }
    }
}