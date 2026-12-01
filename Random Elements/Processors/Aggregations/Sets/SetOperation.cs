namespace Random_Elements.Processors.Aggregations.Sets;
///<summary>
/// An operation between multiple sets.
///</summary>
public abstract class SetOperation<T>:Aggregation<T>
{
    public T LeftInput {get; set;}
    public T RightInput {get; set;}
    
    public abstract T[] OperateLeft();
    public abstract T[] OperateRight();
    
    public override peekLogic(){
        List<T> result=new List<T>();
        result.Add(OperateLeft());
        result.Add(OperateRight());
        return result.ToArray();
    }
}