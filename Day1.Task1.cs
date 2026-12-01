
List<string> lines = [];

while(true)
{
    var input = Console.ReadLine();
    if (input == "")
    {
        break;
    }
    lines.Add(input!);
}

Dictionary<string, int> ids = new();

foreach(var id in lines)
{
    if (ids.ContainsKey(id))
    {
        ids[id]++;
    }
    else
    {
        ids[id] = 1;
    }
}

PriorityQueue<string, int> mostCommon = new();

foreach((string id, int count) in ids)
{
    mostCommon.Enqueue(id, -count);
}

long result = 1;

for (int i = 0; i < 3; i++)
{
    string commonId = mostCommon.Dequeue();
    result *= long.Parse(commonId);
}

Console.WriteLine(result);