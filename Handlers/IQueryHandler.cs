// generic interface for handling queries with generic placeholders for query and result types
public interface IQueryHandler<TQuery, TResult>
{
    Task<TResult?> HandleAsync(TQuery query);
}