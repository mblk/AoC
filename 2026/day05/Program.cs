if (args.Length != 1)
    throw new Exception("Missing input");

string[] input = File.ReadAllLines(args[0]);

if (input.Length != 1)
    throw new Exception("Invalid input");

Key[] keys = ParseKeys(input[0]);

// Part1
{
    var allValues = new HashSet<int>();
    PressKeys(keys, allValues, 3);
    Console.WriteLine($"Part1: {allValues.Sum()}");
}

// Part2
{
    var allValues = new HashSet<int>();
    FindAllValues(keys, allValues);
    Console.WriteLine($"Part2: {allValues.Sum()}");
}

static void FindAllValues(IReadOnlyList<Key> keys, HashSet<int> allValues) {
    if (allValues.Count == 0)
        allValues.Add(0);

    while (true) {
        bool foundNewValue = false;

        foreach (var key in keys) {
            foreach (var value in allValues.ToArray()) {
                int newValue = PressKey(key, value);
                if (newValue > 9999) continue;

                foundNewValue |= allValues.Add(newValue);
            }
        }

        if (!foundNewValue) break;
    }
}

static void PressKeys(IReadOnlyList<Key> keys, HashSet<int> allValues, int count, int prevValue = 0) {
    foreach (var key in keys) {
        int newValue = PressKey(key, prevValue);
        allValues.Add(newValue);
        if (count > 1) {
            PressKeys(keys, allValues, count - 1, newValue);
        }
    }
}

static int PressKey(Key key, int prevValue) {
    return key switch
    {
        Digit digit => prevValue * 10 + digit.Value,
        Multiply multiply => prevValue * multiply.Value,
        Divide divide => prevValue / divide.Value,
        Replace replace => int.Parse(prevValue.ToString().Replace(replace.Old.ToString(), replace.New.ToString())),
        Octal octal => int.Parse(Convert.ToString(prevValue, 8)),
        Backspace backspace => prevValue / 10,
        _ => throw new NotImplementedException(),
    };
}

static Key[] ParseKeys(string keysLine) {
    string[] parts = keysLine.Split(' ');
    return parts.Select(ParseKey).ToArray();
}

static Key ParseKey(string s) {
    if (s[0] != '[' || s[^1] != ']')
        throw new Exception("Missing brackets");

    string inner = s[1..^1];
    switch (inner) {
        case "oct": return new Octal();
        case "bksp": return new Backspace();

        case string when inner.StartsWith('*'):
            return new Multiply(int.Parse(inner[1..]));

        case string when inner.StartsWith('/'):
            return new Divide(int.Parse(inner[1..]));

        case string when inner.Contains("->"):
            {
                string[] parts = inner.Split("->");
                if (parts.Length != 2) throw new Exception("Invalid replace key");
                return new Replace(int.Parse(parts[0]), int.Parse(parts[1]));
            }

        default:
            return new Digit(int.Parse(inner));
    }
}

abstract record Key();
record Digit(int Value) : Key;
record Multiply(int Value) : Key;
record Divide(int Value) : Key;
record Replace(int Old, int New) : Key;
record Octal : Key;
record Backspace : Key;

