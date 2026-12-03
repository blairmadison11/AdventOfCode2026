var wp = "roygbv";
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
var prog = File.ReadAllText("input.txt").Trim();
char prev = 'r';
int totalDist = 0;
for (int i = 0; i < prog.Length; ++i)
{
    totalDist += table[(prev, prog[i])];
    prev = prog[i];
}
Console.WriteLine(totalDist);
