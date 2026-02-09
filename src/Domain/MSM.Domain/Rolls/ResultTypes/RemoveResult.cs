namespace MSM.Domain.Rolls.ResultTypes;


public abstract record RemoveResult
{
    private RemoveResult() {}

    public sealed record Success : RemoveResult;

    public sealed record Failure(string Error) : RemoveResult;
}