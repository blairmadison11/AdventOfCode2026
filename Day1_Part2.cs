var nums = File.ReadAllLines("input.txt").Select(l => int.Parse(l)).ToArray();
var pq = new PriorityQueue<int, int>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
foreach (var num in nums.Distinct())
{
    pq.Enqueue(num, nums.Count(num));
}
var ans = 1;
for (var i = 0; i < 3; ++i)
{
    ans *= pq.Dequeue();
}
Console.WriteLine(ans);
