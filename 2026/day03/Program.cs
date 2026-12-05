Console.WriteLine("Hello, World!");

if (args.Length != 1) throw new Exception("invalid args");

bool[,] map = ReadMap(args[0]);

Console.WriteLine($"part1: {FindSquares(map)}");
Console.WriteLine($"part2: {FindSquaresWithRotation(map)}");

static bool[,] ReadMap(string filename) {
    string[] lines = File.ReadAllLines(filename);

    int height = lines.Length;
    int width = lines[0].Length;

    if (lines.Any(line => line.Length != width)) throw new Exception("invalid input");

    bool[,] map = new bool[width, height];

    for (int y = 0; y < height; y++) {
        for (int x = 0; x < width; x++) {
            map[x, y] = lines[y][x] switch
            {
                '.' => false,
                '#' => true,
                _ => throw new Exception("invalid input 2"),
            };
        }
    }

    return map;
}

static int FindSquares(bool[,] map) {
    int count = 0;

    int width = map.GetLength(0);
    int height = map.GetLength(1);

    for (int y = 0; y < height - 1; y++) {
        for (int x = 0; x < width - 1; x++) {
            if (!map[x, y]) continue;

            for (int offset = 1; offset < Math.Min(width - x, height - y); offset++) {
                if (map[x + offset, y] && map[x, y + offset] && map[x + offset, y + offset]) {
                    //Console.WriteLine($"square at x={x} y={y} offset={offset}");
                    count++;
                }
            }
        }
    }

    return count;
}

static int FindSquaresWithRotation(bool[,] map) {
    int count = 0;

    int width = map.GetLength(0);
    int height = map.GetLength(1);

    for (int y = 0; y < height - 1; y++) {
        for (int x = 0; x < width - 1; x++) {

            int maxOffset = Math.Min(width - x, height - y) - 1;

            for (int rot = 0; rot < maxOffset; rot++) {
                for (int offset = 1; offset <= maxOffset; offset++) {

                    if (rot >= offset) continue;

                    if (map[x + rot, y] &&
                        map[x + offset, y + rot] && 
                        map[x, y + offset - rot] && 
                        map[x + offset - rot, y + offset]) {
                        //Console.WriteLine($"square at x={x} y={y} offset={offset} rot={rot}");
                        count++;
                    }
                }
            }
        }
    }

    return count;
}

