using System.Text.RegularExpressions;

var lines = File.ReadAllLines("input.txt");
long acc = 2026;
foreach (var line in lines)
{
    var exec = true;
    var cond = Regex.Match(line, @"if acc ([<>]) (-?\d+)");
    if (cond.Success)
    {
        if (cond.Groups[1].Value == "<")
        {
            exec = acc < long.Parse(cond.Groups[2].Value);
        }
        else
        {
            exec = acc > long.Parse(cond.Groups[2].Value);
        }
    }
    if (exec)
    {
        var inst = Regex.Match(line, @"= (acc|-?\d+) ([+-]) (acc|-?\d+)");
        var operand1 = inst.Groups[1].Value == "acc" ? acc : long.Parse(inst.Groups[1].Value);
        var operand2 = inst.Groups[3].Value == "acc" ? acc : long.Parse(inst.Groups[3].Value);
        if (inst.Groups[2].Value == "+")
        {
            acc = operand1 + operand2;
        }
        else
        {
            acc = operand1 - operand2;
        }
    }
}
Console.WriteLine(acc);
