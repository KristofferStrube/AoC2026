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

int result = 0;

foreach(var line in lines)
{
    int attemptedLength = 1;
    while (true)
    {
        char[] pattern = Enumerable
            .Range(0, attemptedLength)
            .Select(_ => 'u')
            .ToArray();

        bool failed = false;
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] is '?')
            {
                continue;
            }
            if (pattern[i % pattern.Length] is 'u')
            {
                pattern[i % pattern.Length] = line[i];
                continue;
            }
            if (line[i] != pattern[i % pattern.Length])
            {
                failed = true;
                break;
            }
        }

        if (!failed)
        {
            result += attemptedLength;
            break;
        }
        else
        {
            attemptedLength++;
        }
    }
}

Console.WriteLine(result);