using System;
using System.IO;
using QRCoder;

var generator = new QRCodeGenerator();
var currDirectory = Directory.GetCurrentDirectory();

var dataDir = Path.Combine(currDirectory, "Data");
Directory.CreateDirectory(dataDir);
int i=1;

var logsDirect = Path.Combine(dataDir, "Log");
Directory.CreateDirectory(logsDirect);
var logFile = Path.Combine(logsDirect, "Log.txt");
if (!File.Exists(logFile)) File.Create(logFile).Dispose();

while (true)
{
    Console.WriteLine("=== MENU ===");
    Console.WriteLine("1 - Создать папку Data");
    Console.WriteLine("2 - Создать папку QRCode");
    Console.WriteLine("3 - Создать папку Input");
    Console.WriteLine("4 - Создать папку Output");
    Console.WriteLine("5 - Создать папку Archive");
    Console.WriteLine("6 - Создать файл file1.txt");
    Console.WriteLine("7 - Создать файл file2.txt");
    Console.WriteLine("8 - Создать файл file3.txt");
    Console.WriteLine("9 - Записать текст в файл");
    Console.WriteLine("10 - Прочитать файл");
    Console.WriteLine("11 - Обработать файлы (копия в Output, перенос в Archive)");
    Console.WriteLine("0 - Выход");
    Console.Write("Выбор: ");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": CreateDir(dataDir); break;
        case "2": CreateDir(Path.Combine(dataDir, "QRCode")); break;   
        case "3": CreateDir(Path.Combine(dataDir, "Input")); break;
        case "4": CreateDir(Path.Combine(dataDir, "Output")); break;
        case "5": CreateDir(Path.Combine(dataDir, "Archive")); break;
        case "6": CreateFile("file1.txt"); break;
        case "7": CreateFile("file2.txt"); break;
        case "8": CreateFile("file3.txt"); break;
        case "9": WriteTextToFile(); break;
        case "10": ReadFile(); break;
        case "11": ProcessFiles(); break;
        case "0": return;
        default: Console.WriteLine("Неизвестная команда"); break;
    }
}

void LogAction(string message)
{
    File.AppendAllText(logFile, $"{DateTime.Now}: {message}{Environment.NewLine}");
}

void QRCodeLogAction(string message)
{
    var qrDir = Path.Combine(dataDir, "QRCode");   
    Directory.CreateDirectory(qrDir);             

    var dataString = $"Processed: {message}, Timestamp: {DateTime.Now}";
    var data = generator.CreateQrCode(dataString, QRCodeGenerator.ECCLevel.Q);
    var pngQr = new PngByteQRCode(data);
    byte[] qrBytes = pngQr.GetGraphic(20);

    string outputPath = Path.Combine(qrDir, $"File_{i}.png"); 
    i++;

    File.WriteAllBytes(outputPath, qrBytes);
    LogAction($"Создан QRCode с данными: {dataString}");
}


void CreateDir(string path)
{
    Directory.CreateDirectory(path);
    Console.WriteLine($"Папка {path} создана.");
    LogAction($"Создана папка {path}");
    QRCodeLogAction(path);
}

void CreateFile(string fileName)
{
    var inputDir = Path.Combine(dataDir, "Input");
    if (!Directory.Exists(inputDir))
    {
        Console.WriteLine("Сначала создай папку Input!");
        return;
    }
    var path = Path.Combine(inputDir, fileName);
    if (!File.Exists(path))
    {
        File.Create(path).Dispose();
        Console.WriteLine($"{fileName} создан.");
        LogAction($"{fileName} создан в Input");
        QRCodeLogAction(fileName);
    }
    else
    {
        Console.WriteLine($"{fileName} уже существует.");
    }
}

void WriteTextToFile()
{
    var inputDir = Path.Combine(dataDir, "Input");
    Console.WriteLine("Введите имя файла (file1.txt, file2.txt, file3.txt):");
    var fileName = Console.ReadLine();
    var path = Path.Combine(inputDir, fileName ?? "");
    if (!File.Exists(path))
    {
        Console.WriteLine("Файл не найден!");
        return;
    }
    Console.WriteLine($"Введите текст для {fileName}:");
    var text = Console.ReadLine();
    File.WriteAllText(path, text ?? "");
    Console.WriteLine("Текст записан.");
    LogAction($"Текст записан в {fileName}");
    QRCodeLogAction($"{fileName} Write");
}

void ReadFile()
{
    var inputDir = Path.Combine(dataDir, "Input");
    Console.WriteLine("Введите имя файла для чтения:");
    var fileName = Console.ReadLine();
    var path = Path.Combine(inputDir, fileName ?? "");
    if (!File.Exists(path))
    {
        Console.WriteLine("Файл не найден!");
        return;
    }
    var content = File.ReadAllText(path);
    Console.WriteLine($"Содержимое {fileName}: {content}");
    LogAction($"Прочитан файл {fileName}");
    QRCodeLogAction($"{fileName} Read");
}

void ProcessFiles()
{
    var inputDir = Path.Combine(dataDir, "Input");
    var outputDir = Path.Combine(dataDir, "Output");
    var archiveDir = Path.Combine(dataDir, "Archive");

    string[] files = { "file1.txt", "file2.txt", "file3.txt" };
    foreach (var f in files)
    {
        var source = Path.Combine(inputDir, f);
        if (!File.Exists(source))
        {
            Console.WriteLine($"{f} отсутствует в Input.");
            continue;
        }
        var output = Path.Combine(outputDir, f);
        var archive = Path.Combine(archiveDir, f);

        File.Copy(source, output, true);
        File.Move(source, archive);

        Console.WriteLine($"{f} обработан.");
        LogAction($"{f} скопирован в Output и перемещён в Archive");
        QRCodeLogAction($"{f} Copy to Output and Move to Arhive");
    }
}
