namespace ApplicationLayer;

internal static class MappingGuard
{
    public static TResult Run<TResult>(string context, Func<TResult> map)
    {
        try
        {
            return map();
        }
        catch (Exception exception)
        {
            throw new MappingException(context, exception);
        }
    }
}