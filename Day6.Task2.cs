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
Dictionary<string, (int x, int y)> coordinates = [];

string aCorner = neighbours.First(kvp => kvp.Value.Count == 2).Key;

grid[0, 0] = aCorner;
coordinates[aCorner] = (0, 0);

HashSet<string> placedLights = [aCorner];

for (int i = 0; i < height - 1; i++)
{
    string light = grid[i, 0];
    string nextLight = neighbours[light]
        .Where(neighbour => !placedLights.Contains(neighbour))
        .MinBy(neighbour => neighbours[neighbour].Count)!;
    grid[i + 1, 0] = nextLight;
    placedLights.Add(nextLight);
    coordinates[nextLight] = (i + 1, 0);
}

for (int i = 0; i < height - 1; i++)
{
    string light = grid[0, i];
    string nextLight = neighbours[light]
        .Where(neighbour => !placedLights.Contains(neighbour))
        .MinBy(neighbour => neighbours[neighbour].Count)!;
    grid[0, i + 1] = nextLight;
    placedLights.Add(nextLight);
    coordinates[nextLight] = (0, i + 1);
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
        coordinates[light] = (i, j);
    }
}

var light1 = coordinates["1"];
var light2 = coordinates["2"];
var light3 = coordinates["3"];

(int x, int y) light1Target = (47, 30);
(int x, int y) light2Target = (29, 59);
(int x, int y) light3Target = (56, 35);

bool xFlip = false;
bool yFlip = false;
bool axisFlip = false;

int light1and2XDiff = light1Target.x - light2Target.x;
int light1and2YDiff = light1Target.y - light2Target.y;

int currLight1and2XDiff = light1.x - light2.x;
int currLight1and2YDiff = light1.y - light2.y;

if (light1and2XDiff == currLight1and2XDiff && light1and2YDiff == currLight1and2YDiff)
{
    xFlip = false;
    yFlip = false;
    axisFlip = false;
}
else if (light1and2XDiff == -currLight1and2XDiff && light1and2YDiff == currLight1and2YDiff)
{
    xFlip = true;
    yFlip = false;
    axisFlip = false;
}
else if (light1and2XDiff == currLight1and2XDiff && light1and2YDiff == -currLight1and2YDiff)
{
    xFlip = false;
    yFlip = true;
    axisFlip = false;
}
else if (light1and2XDiff == -currLight1and2XDiff && light1and2YDiff == -currLight1and2YDiff)
{
    xFlip = true;
    yFlip = true;
    axisFlip = false;
}
else if (light1and2XDiff == currLight1and2YDiff && light1and2YDiff == currLight1and2XDiff)
{
    xFlip = false;
    yFlip = false;
    axisFlip = true;
}
else if (light1and2XDiff == -currLight1and2YDiff && light1and2YDiff == currLight1and2XDiff)
{
    xFlip = false;
    yFlip = true;
    axisFlip = true;
}
else if (light1and2XDiff == currLight1and2YDiff && light1and2YDiff == -currLight1and2XDiff)
{
    xFlip = true;
    yFlip = false;
    axisFlip = true;
}
else if (light1and2XDiff == -currLight1and2YDiff && light1and2YDiff == -currLight1and2XDiff)
{
    xFlip = true;
    yFlip = true;
    axisFlip = true;
}

var flippedLightToFind = FlipCoordinate(coordinates["2026"]);
var flippedLight1Coordinate = FlipCoordinate(coordinates["1"]);

int xOffset = light1Target.x - flippedLight1Coordinate.x;
int yOffset = light1Target.y - flippedLight1Coordinate.y;

Console.WriteLine($"{flippedLightToFind.x + xOffset},{flippedLightToFind.y + yOffset}");

(int x, int y) FlipCoordinate((int x, int y) coordinate)
{
    int x = xFlip ? height - coordinate.x : coordinate.x;
    int y = yFlip ? height - coordinate.y : coordinate.y;
    return axisFlip ? (y, x) : (x, y);
}