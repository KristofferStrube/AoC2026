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

int squares = 0;

for (int i = 0; i < lines.Count; i++)
{
    for (int j = 0; j < lines[0].Length; j++)
    {
        if (lines[i][j] != '#')
        {
            continue;
        }
        for (int width = 1; width < Math.Min(lines.Count - i, lines[0].Length - j); width++)
        {
            if (lines[i+width][j] == '#' && lines[i][j+width] == '#' && lines[i+width][j+width] == '#')
            {
                squares++;
            }
        }
    }
}

Console.WriteLine(squares);