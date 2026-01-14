
using System.Text.Json;
using System.Text.Json.Serialization;

Console.WriteLine("Введите путь к папке со скриншотами:");
var screenshootDirectory = Console.ReadLine();

var db = await Load();

var root = new DirectoryInfo(screenshootDirectory);
foreach (var game in root.GetDirectories())
{
    foreach (var screenshot in game.GetFiles())
    {
        var gameId = screenshot.Name.Split('-', '.')[1];
        db[gameId] = game.Name;
        break;
    }
}

foreach (var year in root.GetDirectories())
{
    foreach (var month in year.GetDirectories())
    {
        foreach (var day in month.GetDirectories())
        {
            foreach (var file in day.GetFiles())
            {
                // 2025091718391000-C46BE5741BFDE75BA1110C84E61676BA
                var gameId = file.Name.Split('-', '.')[1];
                var destDir = root.FullName + "\\" + gameId;
                if (db.TryGetValue(gameId, out var gameTitle))
                {
                    destDir = root.FullName + "\\" + gameTitle;
                }
                else
                {
                    db[gameId] = gameId;
                }
                CreateDirectoryIfNotExists(destDir);

                var destFileName = destDir + "\\" + file.Name;
                if (!File.Exists(destFileName))
                {
                    File.Copy(file.FullName, destFileName);
                }
            }
        }
    }
}

await Save();

void CreateDirectoryIfNotExists(string path)
{
    if (!Directory.Exists(path))
    {
        Directory.CreateDirectory(path);
        Console.WriteLine(path);
    }
}

async Task<Dictionary<string, string>> Load()
{
    var path = Path.Combine(screenshootDirectory, "db.json");
    if (File.Exists(path))
    {
        var data = await File.ReadAllBytesAsync(path);
        return JsonSerializer.Deserialize<Dictionary<string, string>>(data);
    }
    
    return new();
}

async Task Save()
{
    var path = Path.Combine(screenshootDirectory, "db.json");
    var json = JsonSerializer.Serialize(db);
    await File.WriteAllTextAsync(path, json);
}