using System.Text.RegularExpressions;

var lines = File.ReadAllLines("input.txt");
foreach (var line in lines)
{
    var baseNode = line[..line.IndexOf(" ")];
    if (line.Contains(" is at "))
    {
        var nums = Regex.Match(line, @"([-+]?\d+),([-+]?\d+)").Groups.Values.Skip(1).Select(x => int.Parse(x.Value)).ToArray();
        Relation.Add(baseNode, new AbsoluteRelation(nums[0], nums[1]));
    }
    else if (line.Contains("from"))
    {
        var node2 = line[(line.LastIndexOf(" ") + 1)..];
        var nums = Regex.Match(line, @"([-+]?\d+),([-+]?\d+)").Groups.Values.Skip(1).Select(x => int.Parse(x.Value)).ToArray();
        Relation.Add(baseNode, new OffsetRelation(node2, nums[0], nums[1]));
        Relation.Add(node2, new OffsetRelation(baseNode, -nums[0], -nums[1]));
    }
    else if (line.Contains("between"))
    {
        var relNodes = Regex.Match(line, @"([A-Z]+) and ([A-Z]+)").Groups.Values.Skip(1).Select(x => x.Value).ToArray();
        Relation.Add(baseNode, new BisectRelation(relNodes[0], relNodes[1]));
    }
}
Console.WriteLine(Relation.GetCoords("SHOVEL"));

abstract class Relation
{
    public static Dictionary<string, List<Relation>> allRelations = new Dictionary<string, List<Relation>>();
    public static HashSet<string> Visited = new HashSet<string>(); 
    public static void Add(string name, Relation r)
    {
        if (allRelations.ContainsKey(name))
        {
            allRelations[name].Add(r);
        }
        else
        {
            allRelations.Add(name, new List<Relation>() { r });
        }
    }

    public static Coordinates GetCoords(string node) => GetCoords(node, new HashSet<string>());
    public static Coordinates GetCoords(string node, HashSet<string> visited)
    {
        if (!allRelations.ContainsKey(node))
        {
            throw new Exception("Encountered unknown node [" + node + "]!");
        }
        var c = new Coordinates();
        if (!visited.Contains(node))
        {
            var nextVisited = new HashSet<string>(visited) { node };
            foreach (var r in allRelations[node])
            {
                if (!Visited.Contains(node))
                {
                    c = r.GetCoords(nextVisited);
                    if (!c.IsUndefined)
                    {
                        break;
                    }
                }
            }
        }
        return c;
    }

    protected bool IsSolved => !solvedCoords.IsUndefined;
    protected Coordinates solvedCoords = new Coordinates();
    protected abstract Coordinates GetCoords(HashSet<string> visited);
}

class AbsoluteRelation : Relation
{
    public AbsoluteRelation(int x, int y) => solvedCoords.Set(x, y);
    protected override Coordinates GetCoords(HashSet<string> visited) => solvedCoords;
}

class OffsetRelation : Relation
{
    public string relativeNode;
    public int x, y;

    public OffsetRelation(string node, int xOffset, int yOffset)
    {
        relativeNode = node;
        x = xOffset;
        y = yOffset;
    }

    protected override Coordinates GetCoords(HashSet<string> visited)
    {
        if (!IsSolved)
        {
            var relCoords = Relation.GetCoords(relativeNode, visited);
            if (!relCoords.IsUndefined)
            {
                solvedCoords.Set(relCoords.X + x, relCoords.Y + y);
            }
        }
        return solvedCoords;
    }
}

class BisectRelation : Relation
{
    private string relNode1, relNode2;

    public BisectRelation(string relNode1, string relNode2)
    {
        this.relNode1 = relNode1;
        this.relNode2 = relNode2;
    }

    protected override Coordinates GetCoords(HashSet<string> visited)
    {
        if (!IsSolved)
        {
            var relCoords1 = Relation.GetCoords(relNode1, visited);
            var relCoords2 = Relation.GetCoords(relNode2, visited);
            if (!relCoords1.IsUndefined && !relCoords2.IsUndefined)
            {
                solvedCoords.Set((relCoords1.X + relCoords2.X) / 2, (relCoords1.Y + relCoords2.Y) / 2);
            }
        }
        return solvedCoords;
    }
}

class Coordinates
{
    public bool IsUndefined = true;
    public int X, Y;

    public Coordinates() { }

    public Coordinates(int x, int y) => Set(x, y);

    public void Set(int x, int y)
    {
        this.X = x;
        this.Y = y;
        IsUndefined = false;
    }

    public override string ToString() => string.Format("{0},{1}", X, Y);
}
