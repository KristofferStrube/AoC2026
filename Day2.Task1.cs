
string map = "roygbv";

string program = Console.ReadLine()!;

int distance = 0;

int previousIndex = 0;

foreach(char instruction in program)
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
