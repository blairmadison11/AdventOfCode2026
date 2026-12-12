using System.Text.RegularExpressions;

var lines = File.ReadAllLines("input.txt");
long acc = 2026;
foreach (var line in lines)
{
    var exec = true;
    var cond = Regex.Match(line, @"if acc ([<>]) (-?\d+)");
    if (cond.Success)
    {
        exec = cond.Groups[1].Value == "<" ? acc < long.Parse(cond.Groups[2].Value) : acc > long.Parse(cond.Groups[2].Value);
    }
    if (exec)
    {
        var inst = Regex.Match(line, @"= (acc|-?\d+) ([+-]) (acc|-?\d+)");
        var op1 = inst.Groups[1].Value == "acc" ? acc : long.Parse(inst.Groups[1].Value);
        var op2 = inst.Groups[3].Value == "acc" ? acc : long.Parse(inst.Groups[3].Value);
        acc = inst.Groups[2].Value == "+" ? op1 + op2 : op1 - op2;
    }
}
Console.WriteLine(acc);
