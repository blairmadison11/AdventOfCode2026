var wp = "roygbv";
var wpr = "rvbgyo";
var table = new Dictionary<(char, char), int>();
for (int i = 0; i < wp.Length; ++i)
{
    table[(wp[i], wp[i])] = wp.Length;
    int dist = 1;
    for (int j = (i + 1) % wp.Length; j != i; j = (j + 1) % wp.Length)
    {
        table[(wp[i], wp[j])] = dist;
        ++dist;
    }
}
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
            totalDist += table[(prev, loc.Value)];
            prev = loc.Value;
            prog.Remove(loc);
            break;
        }
    }
}
Console.WriteLine(totalDist);
