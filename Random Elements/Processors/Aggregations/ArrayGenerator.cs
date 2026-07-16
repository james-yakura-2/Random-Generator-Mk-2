using Random_Elements.Generators;
namespace Random_Elements.Processors.Aggregations
{
    /// <summary>
    /// Translates an array-type Generator into an elementary Aggregation.
    /// </summary>
    /// <typeparam name="T">The type of results to generate.</typeparam>
    public class ArrayGenerator<T>:Aggregation<T>
    {
        public Generator<T[]> Input { get; private set; }

        public ArrayGenerator(Generator<T[]> input)
        {
            Input = input;
        }

        public override T[] peekLogic()
        {
            T[] result = Input.Peek();
            return result;
        }
    }
}