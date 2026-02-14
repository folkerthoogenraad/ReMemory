namespace ReMemory.Query;

public enum QueryTokenKind
{
    Unknown,
    
    Tag,
    Variable,
    
    Identifier,
    Number,
    String,
    
    OperatorAdd,
    OperatorSubtract,
    OperatorMultiply,
    OperatorDivide,
    OperatorModulo,

    BracketOpen,
    BracketClose,
    Comma,
}

public static class QueryTokenKindExtensions
{
    extension(QueryTokenKind kind)
    {
        public bool IsOperator()
        {
            return kind == QueryTokenKind.OperatorAdd
                   || kind == QueryTokenKind.OperatorSubtract
                   || kind == QueryTokenKind.OperatorMultiply
                   || kind == QueryTokenKind.OperatorDivide
                   || kind == QueryTokenKind.OperatorModulo
                   ;
        }
    }
}