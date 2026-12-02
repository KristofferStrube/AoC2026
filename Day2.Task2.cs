
string map = "roygbv";

string program = Console.ReadLine()!;

char[] programOrdered = program
    .OrderByDescending(color => (map.IndexOf(color) - 1 + map.Length) % map.Length)
    .ToArray();

int distance = 0;

int previousIndex = 0;

foreach(char instruction in programOrdered)
{
    int index = map.IndexOf(instruction);

    int delta = (index - previousIndex + map.Length) % map.Length;

    if (delta == 0)
    {
        delta = map.Length;
    }

    distance += delta;

    previousIndex = index;
}

Console.WriteLine(distance);
