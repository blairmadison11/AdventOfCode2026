var wpr = "rvbgyo";
var dist = new Dictionary<char, string>();
for (int i = 0; i < wpr.Length; ++i)
{
    dist[wpr[i]] = wpr[i..] + wpr[..i];
}
var prog = File.ReadAllText("input.txt").Trim();
char prev = 'r';
int totalDist = 0;
for (int i = 0; i < prog.Length; ++i)
{
    totalDist += 6 - dist[prev].IndexOf(prog[i]);
    prev = prog[i];
}
Console.WriteLine(totalDist);
