using System.Numerics;

if (args.Length != 1)
    throw new Exception("missing input");

var input = ReadInput(args[0]);
var grid = CreateGrid(input);

// part1
{
    int middle = input.GridSize / 2;
    Console.WriteLine($"part1: {grid.Ids[middle,middle]}");
}

// part2
{
    var coords = grid.Coords;
    var (x1, y1) = coords[1];
    var (x2, y2) = coords[2];
    var (x3, y3) = coords[3];
    var (x2026, y2026) = coords[2026];

    var a1 = new Vector2(x1, y1);
    var b1 = new Vector2(x2, y2);
    var c1 = new Vector2(x3, y3);
    var p1 = new Vector2(x2026, y2026);

    var a2 = new Vector2(47, 30);
    var b2 = new Vector2(29, 59);
    var c2 = new Vector2(56, 35);

    // affine transformation
    var u = b1 - a1;
    var v = c1 - a1;
    var d = p1 - a1;

    var D = u.X * v.Y - u.Y * v.X;
    var s = (d.X * v.Y - d.Y * v.X) / D;
    var t = (u.X * d.Y - u.Y * d.X) / D;

    var p2 = a2 + s * (b2 - a2) + t * (c2 - a2);

    Console.WriteLine($"part2: {Math.Round(p2.X)},{Math.Round(p2.Y)}");
}

static Grid CreateGrid(Input input) {
    var gridSize = input.GridSize;
    var edges = input.Edges;
    var corners = input.Corners;

    var grid = new int[input.GridSize, input.GridSize];
    var usedIds = new HashSet<int>();
    var coords = new Dictionary<int, (int,int)>();

    for (int y=0; y<input.GridSize; y++) {
        for (int x=0; x<input.GridSize; x++) {

            int cellId = FindCell(input, grid, usedIds, x, y);

            if (usedIds.Contains(cellId))
                throw new Exception($"Cell id {cellId} already used");

            grid[x, y] = cellId;
            usedIds.Add(cellId);
            coords.Add(cellId, (x, y));
        }
    }

    return new Grid(grid, coords);

}

static int FindCell(Input input, int[,] grid, IReadOnlySet<int> usedIds, int x, int y) {
    var gridSize = input.GridSize;
    var edges = input.Edges;
    var corners = input.Corners;

    int reqEdges = 4;
    if (x == 0 || x == gridSize - 1) reqEdges--;
    if (y == 0 || y == gridSize - 1) reqEdges--;

    if (y == 0) {
        // top left
        if (x == 0)
            return corners.First();

        // top row
        int leftId = grid[x - 1, y];
        return edges[leftId].Where(id => !usedIds.Contains(id)).First(id => edges[id].Count == reqEdges);
    }

    // left column
    if (x == 0) {
        int aboveId = grid[x, y - 1];
        return edges[aboveId].Where(id => !usedIds.Contains(id)).First(id => edges[id].Count == reqEdges);
    }

    // regular case
    {
        int leftId = grid[x - 1, y];
        int aboveId = grid[x, y - 1];

        var candidates1 = edges[leftId].Where(id => !usedIds.Contains(id)).Where(id => edges[id].Count == reqEdges).ToArray();
        var candidates2 = edges[aboveId].Where(id => !usedIds.Contains(id)).Where(id => edges[id].Count == reqEdges).ToArray();

        return candidates1.Intersect(candidates2).First();
    }
}

static Input ReadInput(string filename) {
    string[] lines = File.ReadAllLines(filename);

    var edges = new Dictionary<int, HashSet<int>>();

    void AddEdge(int a, int b) {
        if (!edges.TryGetValue(a, out var x))
            edges.Add(a, x = []);
        x.Add(b);
    }

    foreach (var line in lines) {
        string[] parts = line.Split('-');
        if (parts.Length != 2) throw new Exception("invalid line");

        int id1 = int.Parse(parts[0]);

        int[] otherIds = parts[1].Split(',').Select(int.Parse).ToArray();

        foreach (int otherId in otherIds) {
            AddEdge(id1, otherId);
            AddEdge(otherId, id1);
        }
    }

    int[] corners = edges.Where(x => x.Value.Count == 2).Select(x => x.Key).ToArray();
    int[] outers = edges.Where(x => x.Value.Count == 3).Select(x => x.Key).ToArray();
    int[] inners = edges.Where(x => x.Value.Count == 4).Select(x => x.Key).ToArray();

    if (corners.Length != 4) throw new Exception("can't find 4 corners");
    if ((outers.Length & 3) != 0) throw new Exception("invalid count of outers");

    int gridSize = outers.Length / 4 + 2;
    if ((gridSize - 2) * (gridSize - 2) != inners.Length) throw new Exception("invalid count of inners");

    return new Input(
            edges.ToDictionary(x => x.Key, x => (IReadOnlySet<int>)x.Value),
            gridSize,
            corners.ToHashSet());
}

record Input(IReadOnlyDictionary<int, IReadOnlySet<int>> Edges,
             int GridSize,
             IReadOnlySet<int> Corners);

record Grid(int[,] Ids,
            IReadOnlyDictionary<int, (int, int)> Coords);
