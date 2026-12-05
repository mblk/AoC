Console.WriteLine("Hello, World!");

var input = File.ReadAllLines("input");
if (input.Length != 1) throw new Exception($"invalid input ({input.Length} lines)");
var program = input[0];

const string pattern = "roygbv";

// part1
Console.WriteLine($"test1: {Run("obbvb")}");
Console.WriteLine($"test2: {Run("roygbv")}");
Console.WriteLine($"test3: {Run("vbgyor")}");
Console.WriteLine($"test4: {Run("vvvvvv")}");
Console.WriteLine($"part1: {Run(program)}");
Console.WriteLine();

// part2
Console.WriteLine($"test5: {Rearrange("rybryb")}");
Console.WriteLine($"test6: {Rearrange("vrvbvg")}");
Console.WriteLine($"test7: {Rearrange("groovyyoyo")}");
Console.WriteLine($"test7: {Rearrange("roygbvroygbvroygbv")}");
Console.WriteLine($"part2: {Rearrange(program)}");

static int Rearrange(string program)
{
    int[] remain = new int[pattern.Length];

    foreach (var waypoint in program) {
        remain[GetPatternIndex(waypoint)]++;
    }

    int pos = 0;

    while (true) {
        int farthestIndex = PickFarthest(remain, pos);
        if (farthestIndex == -1) break;

        remain[farthestIndex]--;
        pos += GetDistanceToNextWaypoint(pos, pattern[farthestIndex]);
    }

    return pos;
}

static int PickFarthest(int[] remain, int currentPosition)
{
    int maxDist = 0;
    int maxIndex = -1;

    for (int i=0; i<remain.Length; i++) {
        if (remain[i] < 1) continue;

        int dist = GetDistanceToNextWaypoint(currentPosition, pattern[i]);
        if (dist > maxDist) {
            maxDist = dist;
            maxIndex = i;
        }
    }

    if (maxIndex == -1)
        return -1;

    return maxIndex;
}

static int GetPatternIndex(char waypoint)
{
    return waypoint switch {
        'r' => 0, 'o' => 1, 'y' => 2, 'g' => 3, 'b' => 4, 'v' => 5,
        _ => throw new Exception($"invalid waypoint '{waypoint}'"),
    };
}

static int Run(string program)
{
    int pos = 0;
    foreach (char instr in program) {
        pos += GetDistanceToNextWaypoint(pos, instr);
    }
    return pos;
}

static char GetWaypointAtPosition(int position)
{
    return pattern[position % pattern.Length];
}

static int GetDistanceToNextWaypoint(int currentPosition, char waypoint)
{
    int dist;
    for (dist = 1; GetWaypointAtPosition(currentPosition + dist) != waypoint; dist++);
    return dist;
}

