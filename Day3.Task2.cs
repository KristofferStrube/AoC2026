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
        for (int width = 1; width < Math.Min(lines.Count - i, lines[0].Length - j); width++)
        {
            for (int rotation = 0; rotation < width; rotation++)
            {
                if (lines[i][j + rotation] == '#'
                    && lines[i+width - rotation][j] == '#'
                    && lines[i + rotation][j+width] == '#'
                    && lines[i+width][j+width - rotation] == '#')
                {
                    squares++;
                }
            }
        }
    }
}

Console.WriteLine(squares);