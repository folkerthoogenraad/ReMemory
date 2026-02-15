namespace ReMemory.Query;

public record QueryToken(QueryTokenKind Type, string Value, int StartIndex, int EndIndex)
{
}