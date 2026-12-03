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
        var next = prog.Find(prio[prev][i]);
        if (next != null)
        {
            totalDist += (wpr.Length - i);
            prev = next.Value;
            prog.Remove(next);
            break;
        }
    }
}
Console.WriteLine(totalDist);
