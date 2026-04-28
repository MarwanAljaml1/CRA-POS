using Muslim.Domain.LoggerService;

namespace Muslim.Domain;

public static class ListExtensions
{
    private static readonly Random _random = new();

    public static List<int> Flatten(this List<List<int>> nestedList)
    {
        return nestedList.SelectMany(subList => subList).ToList();
    }



    public static List<int> GetRandom(this List<List<int>> list)
    {
        try
        {
            lock (_random)
            {
                return list[_random.Next(list.Count)];
            }
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            return [];
        }
    }


    public static List<int> GetRandom(this List<int> list)
    {
        try
        {
            return [list[new Random().Next(list.Count)]];
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            return [];
        }
    }



}
