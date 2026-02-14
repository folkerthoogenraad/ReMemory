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

    private bool HasCharacter() => _position < _query.Length;

    private bool HasNextCharacter() => _position + 1 < _query.Length;

    private char CurrentCharacter() => _query[_position];

    private char NextCharacter() => _query[_position + 1];

    private void Advance() => _position++;

    public IReadOnlyList<QueryToken> Tokenize()
    {
        var tokens = new List<QueryToken>();
        QueryToken token;

        while ((token = Next()).Kind != QueryTokenKind.Unknown || HasCharacter())
            tokens.Add(token);

        return tokens;
    }

    public QueryToken Next()
    {
        // Skip whitespace
        while (HasCharacter() && char.IsWhiteSpace(CurrentCharacter()))
            Advance();

        if (!HasCharacter())
            return new QueryToken(QueryTokenKind.Unknown, "", _position);

        var c = CurrentCharacter();

        // Tag: #word
        if (c == '#' && HasNextCharacter() && IsWordChar(NextCharacter()))
        {
            var start = _position;
            Advance();
            var value = ConsumeWord();
            return new QueryToken(QueryTokenKind.Tag, value, start);
        }

        // Variable: $word
        if (c == '$' && HasNextCharacter() && IsWordChar(NextCharacter()))
        {
            var start = _position;
            Advance();
            var value = ConsumeWord();
            return new QueryToken(QueryTokenKind.Variable, value, start);
        }

        // Negative number: '-' followed by a digit
        if (c == '-' && HasNextCharacter() && char.IsAsciiDigit(NextCharacter()))
        {
            var start = _position;
            Advance();
            var value = "-" + ConsumeNumber();
            return new QueryToken(QueryTokenKind.Number, value, start);
        }

        // Number
        if (char.IsAsciiDigit(c))
        {
            var start = _position;
            var value = ConsumeNumber();
            return new QueryToken(QueryTokenKind.Number, value, start);
        }

        // Quoted string
        if (c == '"')
        {
            var start = _position;
            Advance();
            var value = ConsumeString();
            return new QueryToken(QueryTokenKind.String, value, start);
        }

        // Operators
        if (c == '+') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.OperatorAdd, "+", start); }
        if (c == '-') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.OperatorSubtract, "-", start); }
        if (c == '*') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.OperatorMultiply, "*", start); }
        if (c == '/') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.OperatorDivide, "/", start); }
        if (c == '%') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.OperatorModulo, "%", start); }
        if (c == '(') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.BracketOpen, "(", start); }
        if (c == ')') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.BracketClose, ")", start); }
        if (c == ',') { var start = _position; Advance(); return new QueryToken(QueryTokenKind.Comma, ",", start); }

        // Identifier (word chars)
        if (IsWordChar(c))
        {
            var start = _position;
            var value = ConsumeWord();
            return new QueryToken(QueryTokenKind.Identifier, value, start);
        }

        // Unknown character
        {
            var start = _position;
            Advance();
            return new QueryToken(QueryTokenKind.Unknown, c.ToString(), start);
        }
    }

    private string ConsumeWord()
    {
        var start = _position;
        while (HasCharacter() && IsWordChar(CurrentCharacter()))
            Advance();
        return _query[start.._position];
    }

    private string ConsumeNumber()
    {
        var start = _position;
        var hasDot = false;

        while (HasCharacter())
        {
            if (char.IsAsciiDigit(CurrentCharacter()))
            {
                Advance();
            }
            else if (CurrentCharacter() == '.' && !hasDot && HasNextCharacter() && char.IsAsciiDigit(NextCharacter()))
            {
                hasDot = true;
                Advance();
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

        while (HasCharacter())
        {
            var c = CurrentCharacter();

            if (c == '\\' && HasNextCharacter())
            {
                var next = NextCharacter();
                if (next is '"' or '\\')
                {
                    sb.Append(next);
                    Advance();
                    Advance();
                    continue;
                }
            }

            if (c == '"')
            {
                Advance();
                return sb.ToString();
            }

            sb.Append(c);
            Advance();
        }

        // Unterminated string — return what we have (lenient)
        return sb.ToString();
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c == '_';
}
