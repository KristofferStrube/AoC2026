using System.Runtime.InteropServices;

List<string> lines = [];

while (true)
{
    var input = Console.ReadLine();
    if (input == "")
    {
        break;
    }
    lines.Add(input!);
}

Dictionary<string, List<string>> neighbours = [];

foreach(var line in lines)
{
    string[] parts = line.Split('-');
    string from = parts[0];
    string[] toList = parts[1].Split(',');
    ref var fromNeighBours = ref CollectionsMarshal.GetValueRefOrAddDefault(neighbours, from, out _);
    fromNeighBours ??= [];
    foreach(string to in toList)
    {
        ref var toNeighBours = ref CollectionsMarshal.GetValueRefOrAddDefault(neighbours, to, out _);
        toNeighBours ??= [];
        fromNeighBours.Add(to);
        toNeighBours.Add(from);
    }
}

int height = (int)Math.Sqrt(neighbours.Count);

string[,] grid = new string[height, height];

string aCorner = neighbours.First(kvp => kvp.Value.Count == 2).Key;

grid[0, 0] = aCorner;

HashSet<string> placedLights = [aCorner];

for (int i = 0; i < height - 1; i++)
{
    string light = grid[i, 0];
    string nextLight = neighbours[light]
        .Where(neighbour => !placedLights.Contains(neighbour))
        .MinBy(neighbour => neighbours[neighbour].Count)!;
    grid[i + 1, 0] = nextLight;
    placedLights.Add(nextLight);
}

for (int i = 0; i < height - 1; i++)
{
    string light = grid[0, i];
    string nextLight = neighbours[light]
        .Where(neighbour => !placedLights.Contains(neighbour))
        .MinBy(neighbour => neighbours[neighbour].Count)!;
    grid[0, i + 1] = nextLight;
    placedLights.Add(nextLight);
}

for (int i = 1; i < height; i++)
{
    for (int j = 1; j < height; j++)
    {
        string light = neighbours[grid[i - 1, j]]
            .Intersect(neighbours[grid[i, j - 1]])
            .First(light => !placedLights.Contains(light));
        grid[i, j] = light;
        placedLights.Add(light);
    }
}

Console.WriteLine(grid[height / 2, height / 2]);