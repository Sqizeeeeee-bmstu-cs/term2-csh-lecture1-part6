using System.Text;

Console.WriteLine("enter path to dir");
string dirPath = Console.ReadLine();

if (!Directory.Exists(dirPath))
{
    Console.WriteLine("dirrectory doesn't exist");
}

string[] files = Directory.GetFiles(dirPath, "*.txt", SearchOption.AllDirectories);

if (files.GetLength(0) != 0)
{
    foreach (var file in files)
    {
        string name = Path.GetFileName(file);
        string dir = Path.GetDirectoryName(file);
        DateTime date = File.GetLastWriteTime(file);

        Console.WriteLine($"name: {name}, dir: {dir}, last write time: {date}");
    }

    Console.WriteLine($"Total files found: {files.Length}");
}
else
{
    Console.WriteLine("No files");
}

// TODO: task 8 continue working with files

string filePath = Path.Combine(Environment.CurrentDirectory, "notes.txt");

if (!File.Exists(filePath))
{
    Console.WriteLine("File do not exist. Creating new");
}

bool exitNotes = false;
while (!exitNotes)
{
    Console.WriteLine("\n--- Меню ---");
    Console.WriteLine("1 - Добавить заметку");
    Console.WriteLine("2 - Показать все заметки");
    Console.WriteLine("3 - Найти по слову");
    Console.WriteLine("4 - Очистить все");
    Console.WriteLine("0 - Выход");

    string input = Console.ReadLine();
    if (!int.TryParse(input, out int choose))
    {
        Console.WriteLine("Введите число!");
        continue;
    }

    switch (choose)
    {
        case 0:
            exitNotes = true;
            break;
        case 1:
            Console.Write("Введите текст заметки: ");
            string text = Console.ReadLine();

            string datePart = $"[{DateTime.Now:dd.MM.yyyy HH:mm}]";
            string fullNote = $"{datePart} {text}";

            File.AppendAllText(filePath, fullNote + Environment.NewLine);
            Console.WriteLine("Заметка добавлена!");
            break;
        case 2:
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл пуст или не существует");
                break;
            }

            var noteLines = File.ReadAllLines(filePath);
            if (noteLines.Length == 0)
            {
                Console.WriteLine("Заметок нет");
                break;
            }

            int counter = 1;
            foreach (var line in noteLines)
            {
                Console.WriteLine($"{counter}. {line}");
                counter++;
            }
            break;
        case 3:
            Console.Write("Введите слово для поиска: ");
            string textToFind = Console.ReadLine();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл пуст или не существует");
                break;
            }

            var searchLines = File.ReadAllLines(filePath);
            if (searchLines.Length == 0)
            {
                Console.WriteLine("Заметок нет");
                break;
            }

            Console.WriteLine($"Результаты поиска по слову '{textToFind}':");
            int foundCounter = 1;
            foreach (var line in searchLines)
            {
                if (line.Contains(textToFind))
                {
                    Console.WriteLine($"{foundCounter}. {line}");
                    foundCounter++;
                }
            }

            if (foundCounter == 1)
            {
                Console.WriteLine("Совпадений не найдено");
            }
            break;

        case 4:
            File.WriteAllText(filePath, string.Empty);
            Console.WriteLine("Все заметки удалены");
            break;
        default:
            Console.WriteLine("Неверный пункт");
            break;
    }
}

// TODO: 9
Console.WriteLine("\n--- Ввод данных для list.txt ---");
Console.WriteLine("Введите строки (пустая строка для завершения):");

StringBuilder sb = new StringBuilder();

int lineCounter = 1;

while (true)
{
    string userInput = Console.ReadLine();
    if (string.IsNullOrEmpty(userInput))
    {
        break;
    }
    DateTime date = DateTime.Now;

    string formattedLine = $"{lineCounter} [{DateTime.Now:dd.MM.yyyy HH:mm}] {userInput}";
    sb.AppendLine(formattedLine);

    lineCounter++;
}

File.WriteAllText("list.txt", sb.ToString());

string[] savedLines = File.ReadAllLines("list.txt");

Console.WriteLine("\n--- Содержимое list.txt ---");
foreach (var line in savedLines)
{
    Console.WriteLine(line);
}

// TODO: task 10: args, kwargs
Console.WriteLine("\n--- Работа с аргументами командной строки ---");

// FIXME: how to run app

// dotnet run generate
// dotnet run generate > grades.csv
// dotnet run generate | dotnet run filter 4
// dotnet run generate | dotnet run filter 4 > good.csv
// dotnet run generate | dotnet run filter 4 > report.txt 2> diag.log

string mode = args.Length > 0 ? args[0] : "";

switch (mode)
{
    case "generate":
        RunGenerate();
        break;
    case "filter":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Ошибка: для режима filter нужен второй аргумент (оценка)");
            return;
        }
        if (!int.TryParse(args[1], out int minGrade))
        {
            Console.Error.WriteLine("Ошибка: оценка должна быть числом");
            return;
        }
        RunFilter(minGrade);
        break;
    default:
        if (args.Length > 0)
        {
            Console.Error.WriteLine("Использование: program.exe generate|filter [оценка]");
        }
        break;
}

static void RunGenerate()
{
    Console.Error.WriteLine("Генерация данных...");

    string[] lastNames = { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов" };
    string[] subjects = { "Математика", "Физика", "Информатика" };
    Random random = new Random();

    for (int i = 0; i < 20; i++)
    {
        string lastName = lastNames[random.Next(lastNames.Length)];
        string subject = subjects[random.Next(subjects.Length)];
        int grade = random.Next(2, 6);

        Console.WriteLine($"{lastName};{subject};{grade}");
    }

    Console.Error.WriteLine("Генерация завершена");
}

static void RunFilter(int minGrade)
{
    Console.Error.WriteLine($"Фильтрация: оценка >= {minGrade}");

    string line;
    while ((line = Console.ReadLine()) != null)
    {
        string[] parts = line.Split(';');
        if (parts.Length == 3)
        {
            if (int.TryParse(parts[2], out int grade))
            {
                if (grade >= minGrade)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }

    Console.Error.WriteLine("Фильтрация завершена");
}
