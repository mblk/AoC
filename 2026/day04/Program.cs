using System.Text;

const string pattern = "roygbv";

if (args.Length != 1) throw new Exception("Missing input");

string[] input = File.ReadAllLines(args[0]);

// Part1
{
    int cost = 0;

    foreach (var line in input) {
        cost += FindCheapest(line);
    }

    Console.WriteLine($"Part1: {cost}");
}

// Part2
{
    string joined = string.Join("", input);

    int cost = FindFirstPattern(joined);

    Console.WriteLine($"Part2: {cost}");
}

static int FindFirstPattern(string rawBarcode) {

    for (int i=0; i<rawBarcode.Length; i++) {

        string cand = rawBarcode[..(i + 1)];

        if (cand.ToCharArray().All(c => c == '?')) continue;

        string gen = Generate(cand, rawBarcode.Length);

        if (Matches(rawBarcode, gen)) {
            return cand.Length;
        }
    }

    throw new Exception("No solution");
}

static int FindCheapest(string rawBarcode) {

    var prefixes = new List<string>()
    {
        ""
    };

    for (int i=0; i<rawBarcode.Length; i++) {

        char c = rawBarcode[i];

        var newPrefixes = new List<string>();

        foreach (var prefix in prefixes) {
            if (c == '?') {
                foreach (char p in pattern) {
                    string candidate = $"{prefix}{p}";
                    if (Matches(rawBarcode[..candidate.Length], candidate)) {
                        newPrefixes.Add(candidate);
                    }
                }
            } else {
                newPrefixes.Add($"{prefix}{c}");
            }
        }
        prefixes = newPrefixes;

        foreach (var prefix in prefixes) {
            string gen = Generate(prefix, rawBarcode.Length);
            if (Matches(rawBarcode, gen)) {
                return prefix.Length;
            }
        }
    }

    throw new Exception("No solution found");
}

static string Generate(string instructions, int length) {
    var sb = new StringBuilder(length);
    for (int i=0; i<length; i++) {
        sb.Append(instructions[i % instructions.Length]);
    }
    return sb.ToString();
}

static bool Matches(string barcode1, string barcode2) {

    if (string.IsNullOrEmpty(barcode1) || string.IsNullOrEmpty(barcode2))
        throw new Exception("Empty strings passed");
    if (barcode1.Length != barcode2.Length)
        throw new Exception($"Length does not match ({barcode1},{barcode2})");

    for (int i=0; i<barcode1.Length; i++) {
        char c1 = barcode1[i];
        char c2 = barcode2[i];

        if (c1 != '?' && c2 != '?' && c1 != c2)
            return false;
    }

    return true;
}
