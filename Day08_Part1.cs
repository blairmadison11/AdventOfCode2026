using System.Text.RegularExpressions;

var lines = File.ReadAllLines("input.txt");
foreach (var line in lines)
{
    if (line.Contains(" is at "))
    {
        var name = line[..line.IndexOf(" ")];
        var nums = Regex.Match(line, @"([-+]?\d+),([-+]?\d+)").Groups.Values.Skip(1).Select(x => int.Parse(x.Value)).ToArray();
        Relation.Add(name, new AbsoluteRelation(nums[0], nums[1]));
    }
    else if (line.Contains("from"))
    {
        var name1 = line[..line.IndexOf(" ")];
        var name2 = line[(line.LastIndexOf(" ") + 1)..];
        var nums = Regex.Match(line, @"([-+]?\d+),([-+]?\d+)").Groups.Values.Skip(1).Select(x => int.Parse(x.Value)).ToArray();
        Relation.Add(name1, new OffsetRelation(name2, nums[0], nums[1]));
        Relation.Add(name2, new OffsetRelation(name1, -nums[0], -nums[1]));
    }
    else if (line.Contains("between"))
    {
        var initialNode = line[..line.IndexOf(" ")];
        var relNodes = Regex.Match(line, @"([A-Z]+) and ([A-Z]+)").Groups.Values.Skip(1).Select(x => x.Value).ToArray();
        Relation.Add(initialNode, new BisectRelation(relNodes[0], relNodes[1]));
    }
}
Console.WriteLine(Relation.GetCoords("SHOVEL", new List<Relation>()));

abstract class Relation
{
    public static Dictionary<string, List<Relation>> dependencies = new Dictionary<string, List<Relation>>();
    public static void Add(string name, Relation r)
    {
        if (!dependencies.ContainsKey(name))
        {
            dependencies.Add(name, new List<Relation>() { r });
        }
        else
        {
            dependencies[name].Add(r);
        }
    }

    public static Coordinates GetCoords(string node, List<Relation> visited)
    {
        var c = new Coordinates();
        if (dependencies.ContainsKey(node))
        {
            foreach (var r in dependencies[node])
            {
                if (!visited.Contains(r))
                {
                    c = r.GetCoords(visited);
                    if (!c.IsUndefined)
                    {
                        break;
                    }
                }
            }
        }
        return c;
    }

    protected List<string> nodes = new List<string>();
    protected abstract Coordinates GetCoords(List<Relation> visited);
}

class AbsoluteRelation : Relation
{
    private Coordinates absCoords;

    public AbsoluteRelation(int x, int y)
    {
        
        absCoords = new Coordinates(x, y);
    }

    protected override Coordinates GetCoords(List<Relation> visited)
    {
        return absCoords;
    }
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

    protected override Coordinates GetCoords(List<Relation> visited)
    {
        visited.Add(this);
        var coords = new Coordinates();
        var relCoords = Relation.GetCoords(relativeNode, visited);
        if (!relCoords.IsUndefined)
        {
            coords.Set(relCoords.X + x, relCoords.Y + y);
        }
        return coords;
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

    protected override Coordinates GetCoords(List<Relation> visited)
    {
        visited.Add(this);
        var coords = new Coordinates();
        var relCoords1 = Relation.GetCoords(relNode1, visited);
        var relCoords2 = Relation.GetCoords(relNode2, visited);
        if (!relCoords1.IsUndefined && !relCoords2.IsUndefined)
        {
            coords.Set((relCoords1.X + relCoords2.X) / 2, (relCoords1.Y + relCoords2.Y) / 2);
        }
        return coords;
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

    public override string ToString()
    {
        return string.Format("{0},{1}", X, Y);
    }
}
