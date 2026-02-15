using System.Text;

namespace ReMemory.Query;

public class QueryLexer
{
    private readonly string _query;
    private int _position;

    public QueryLexer(string query)
    {
        _query = query;
        _position = 0;
    }

    private bool HasCurrent() => _position < _query.Length;

    private bool HasNextCharacter() => _position + 1 < _query.Length;

    private char Current() => _query[_position];

    private char LookAheadCharacter(int amount = 1) => _query[_position + amount];

    private void Next() => _position++;

    public IReadOnlyList<QueryToken> Tokenize()
    {
        var tokens = new List<QueryToken>();
        QueryToken token;

        while ((token = NextToken()).Type != QueryTokenKind.Unknown || HasCurrent())
        {
            Console.WriteLine(token);
            
            tokens.Add(token);
        }

        return tokens;
    }

    public QueryToken NextToken()
    {
        // Skip whitespace
        while (HasCurrent() && char.IsWhiteSpace(Current()))
            Next();

        if (!HasCurrent())
            return new QueryToken(QueryTokenKind.Unknown, "", _position, _position);

        var c = Current();
        var start = _position;
        
        // Tag: #word
        if (c == '#')
        {
            Next();

            if (HasCurrent() && IsCharacter(Current()))
            {
                var value = NextWord();
                
                return new QueryToken(QueryTokenKind.Tag, value, start, _position);
            }
            
            return new QueryToken(QueryTokenKind.Tag, "", start, _position);
        }

        // Variable: $word
        if (c == '$' && HasNextCharacter() && IsCharacter(LookAheadCharacter()))
        {
            Next();
            var value = NextWord();
            return new QueryToken(QueryTokenKind.Variable, value, start, _position);
        }

        // Negative number: '-' followed by a digit
        if (c == '-' && HasNextCharacter() && IsDigit(LookAheadCharacter()))
        {
            Next();
            var value = "-" + NextNumber();
            return new QueryToken(QueryTokenKind.Number, value, start, _position);
        }

        // Number
        if (IsDigit(c))
        {
            var value = NextNumber();
            return new QueryToken(QueryTokenKind.Number, value, start, _position);
        }

        // Quoted string
        if (c == '"')
        {
            Next();
            var value = ConsumeString();
            return new QueryToken(QueryTokenKind.String, value, start, _position);
        }

        // Operators
        if (c == '+') { Next(); return new QueryToken(QueryTokenKind.OperatorAdd, "+", start, _position); }
        if (c == '-') { Next(); return new QueryToken(QueryTokenKind.OperatorSubtract, "-", start, _position); }
        if (c == '*') { Next(); return new QueryToken(QueryTokenKind.OperatorMultiply, "*", start, _position); }
        if (c == '/') { Next(); return new QueryToken(QueryTokenKind.OperatorDivide, "/", start, _position); }
        if (c == '%') { Next(); return new QueryToken(QueryTokenKind.OperatorModulo, "%", start, _position); }
        if (c == '(') { Next(); return new QueryToken(QueryTokenKind.BracketOpen, "(", start, _position); }
        if (c == ')') { Next(); return new QueryToken(QueryTokenKind.BracketClose, ")", start, _position); }
        if (c == ',') { Next(); return new QueryToken(QueryTokenKind.Comma, ",", start, _position); }

        // Identifier (word chars)
        if (IsCharacter(c))
        {
            var value = NextWord();
            return new QueryToken(QueryTokenKind.Identifier, value, start, _position);
        }

        // Unknown character
        {
            Next();
            return new QueryToken(QueryTokenKind.Unknown, c.ToString(), start, _position);
        }
    }

    private string NextWord()
    {
        var start = _position;
        while (HasCurrent() && IsCharacter(Current()))
            Next();
        return _query[start.._position];
    }

    private string NextNumber()
    {
        var start = _position;
        var hasDot = false;

        while (HasCurrent())
        {
            if (char.IsAsciiDigit(Current()))
            {
                Next();
            }
            else if (Current() == '.' && !hasDot && HasNextCharacter() && char.IsAsciiDigit(LookAheadCharacter()))
            {
                hasDot = true;
                Next();
            }
            else
            {
                break;
            }
        }

        return _query[start.._position];
    }

    private string ConsumeString()
    {
        var sb = new StringBuilder();

        while (HasCurrent())
        {
            var c = Current();

            if (c == '\\' && HasNextCharacter())
            {
                var next = LookAheadCharacter();
                if (next is '"' or '\\')
                {
                    sb.Append(next);
                    Next();
                    Next();
                    continue;
                }
            }

            if (c == '"')
            {
                Next();
                return sb.ToString();
            }

            sb.Append(c);
            Next();
        }

        return sb.ToString();
    }

    private static bool IsCharacter(char c) => char.IsLetterOrDigit(c) || c == '_';
    private static bool IsDigit(char c) => char.IsAsciiDigit(c);
}
