string input = Console.ReadLine()!;

string[] buttons = input
    .Split(' ')
    .Select(b => b[1..^1])
    .ToArray();

HashSet<long> uniqueNumbers = [];

void CalculateCombinations(int depth, long number)
{
    if (depth == 0) return;

    foreach(var button in buttons)
    {
        var newNumber = button switch
        {
            ['*', .. string multipla] =>
                number * long.Parse(multipla),
            ['/', .. string divider] =>
                number / long.Parse(divider),
            [char from, '-', '>', char to] =>
                long.Parse($"{number}".Replace(from, to)),
            "oct" =>
                long.Parse(Convert.ToString(number, toBase: 8)),
            "bksp" =>
                number <= 9 ? 0 : long.Parse($"{number}"[..^1]),
            var justANumber =>
                number == 0 ? long.Parse(justANumber) : long.Parse($"{number}{justANumber}")
        };
        uniqueNumbers.Add(newNumber);
        CalculateCombinations(depth - 1, newNumber);
    }
}

CalculateCombinations(3, 0);

Console.WriteLine(uniqueNumbers.Sum());