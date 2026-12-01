namespace Random_Elements.Processors.Aggregations.Sets;
/// <summary>
/// Returns unique results, such that the output contains no duplicates.
/// </summary>
/// <typeparam name="T"></typeparam>
public class Distinct<T>:Filter<T>
{
    public Distinct(Aggregation<T> inputs) : base(inputs)
    {
    }

    public override T[] RunFilter(T[] inputs)
    {
        List<T> result = new List<T>();
        foreach (T x in inputs)
        {
            if (!result.Contains(x))
            {
                result.Add(x);
            }
        }
        return result.ToArray();
    }
}