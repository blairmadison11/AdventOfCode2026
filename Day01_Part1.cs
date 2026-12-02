var nums = File.ReadAllLines("input.txt").Select(l => int.Parse(l)).ToArray();
var pq = new PriorityQueue<int, int>(Comparer<int>.Create((x, y) => y.CompareTo(x)));
foreach (var num in nums.Distinct())
{
    pq.Enqueue(num, nums.Count(num));
}
Console.WriteLine(Enumerable.Range(0, 3).Aggregate(1, (a, c) => a *= pq.Dequeue()));
