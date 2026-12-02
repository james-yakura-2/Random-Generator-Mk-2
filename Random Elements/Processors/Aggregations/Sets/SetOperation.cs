
namespace Random_Elements.Processors.Aggregations.Sets{

    ///<summary>
    /// An operation between multiple sets.
    ///</summary>
    /// <typeparam name="T">The type of results to pass.</typeparam>TThe type of results to pass.
    public abstract class SetOperation<T>:Aggregation<T>
    {
        /// <summary>
        /// The left side of the set operation.
        /// </summary>
        public Aggregation<T> LeftInput {get; set;}
        /// <summary>
        /// The right side of the set operation.
        /// </summary>
        public Aggregation<T> RightInput {get; set;}
        /// <summary>
        /// Whether to produce a multiset containing multiple copies of certain results.
        /// </summary>
        public bool ProduceMultiset {get; set;}
    
        /// <summary>
        /// Collect elements from the left side of the operation.
        /// </summary>
        public abstract T[] OperateLeft();
        /// <summary>
        /// Collect elements from the right side of the operation.
        /// </summary>
        /// <returns>Qualifying elements from the right side of the operation.</returns>
        public abstract T[] OperateRight();
    
        public override T[] peekLogic()
        {
            List<T> result=new List<T>();
            result.AddRange(OperateLeft());
            result.AddRange(OperateRight());
            if(ProduceMultiset){
                return result.ToArray();
            }
            else
            {
                List<T> result2 = new List<T>();
                foreach(T x in result)
                {
                    if(!result2.Contains(x))
                    {
                        result2.Add(x);
                    }
                }
                return result2.ToArray();
            }
        }
    }
}