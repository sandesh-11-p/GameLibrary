using GameLibrary.App.Models;
namespace GameLibrary.App.Patterns;
// STRATEGY PATTERN: different sorting methods behind one interface.
public interface ISortStrategy
{
    string Name { get; }
    List<Player> Sort(IEnumerable<Player> players, Comparison<Player> compare);
}
// Manual algorithm. 
public class BubbleSortStrategy : ISortStrategy
{
    public string Name => "Bubble sort (manual)";
    public List<Player> Sort(IEnumerable<Player> players, Comparison<Player> compare)
    {
        var list = players.ToList(); 
        for (int pass = 0; pass < list.Count - 1; pass++)
        {
            bool swapped = false;
            for (int i = 0; i < list.Count - 1 - pass; i++)
            {
                if (compare(list[i], list[i + 1]) > 0)
                {
                    (list[i], list[i + 1]) = (list[i + 1], list[i]);
                    swapped = true;
                }
            }
            if (!swapped) break; 
        }
        return list;
    }
}