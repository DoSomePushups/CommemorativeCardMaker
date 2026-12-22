namespace ApplicationLayer;

public sealed class MappingException(string context, Exception inner)
    : Exception($"Failed to map {context}", inner);