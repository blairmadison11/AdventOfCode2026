var wpr = "rvbgyo";
var prio = new Dictionary<char, string>();
for (int i = 0; i < wpr.Length; ++i)
{
    prio[wpr[i]] = wpr[i..] + wpr[..i];
}
var prog = new LinkedList<char>(File.ReadAllText("input.txt").Trim().ToCharArray());
char prev = 'r';
int totalDist = 0;
while (prog.Count != 0)
{
    for (int i = 0; i < wpr.Length; ++i)
    {
        var loc = prog.Find(prio[prev][i]);
        if (loc != null)
        {
            totalDist += (wpr.Length - i);
            prev = loc.Value;
            prog.Remove(loc);
            break;
        }
    }
}
Console.WriteLine(totalDist);
