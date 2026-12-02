namespace Random_Elements.Processors.Aggregations.Sets;

public class Union<T>:SetOperation<T>
{
    public override T[] OperateLeft()
    {
        return LeftInput.Peek();
    }

    public override T[] OperateRight()
    {
        return RightInput.Peek();
    }
}