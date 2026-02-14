namespace ReMemory.Query.Maths;

public abstract class Expression
{
    public abstract double Evaluate(IMathContext context);
}

public class ConstantExpression(double value) : Expression
{
    public double Value => value;

    public override double Evaluate(IMathContext context) => value;
}

public class VariableExpression(string name) : Expression
{
    public string Name => name;

    public override double Evaluate(IMathContext context) => context.GetVariable(name);
}

public class BinaryExpression(Expression left, QueryTokenKind op, Expression right) : Expression
{
    public Expression Left => left;
    public QueryTokenKind Operator => op;
    public Expression Right => right;

    public override double Evaluate(IMathContext context) => op switch
    {
        QueryTokenKind.OperatorAdd => left.Evaluate(context) + right.Evaluate(context),
        QueryTokenKind.OperatorSubtract => left.Evaluate(context) - right.Evaluate(context),
        QueryTokenKind.OperatorMultiply => left.Evaluate(context) * right.Evaluate(context),
        QueryTokenKind.OperatorDivide => left.Evaluate(context) / right.Evaluate(context),
        QueryTokenKind.OperatorModulo => left.Evaluate(context) % right.Evaluate(context),
        _ => throw new InvalidOperationException($"Unknown operator: {op}")
    };
}

public class BracketExpression(Expression inner) : Expression
{
    public Expression Inner => inner;

    public override double Evaluate(IMathContext context) => inner.Evaluate(context);
}

public class FunctionCallExpression(string name, Expression[] arguments) : Expression
{
    public string Name => name;
    public Expression[] Arguments => arguments;

    public override double Evaluate(IMathContext context)
    {
        var evaluatedArgs = arguments.Select(a => a.Evaluate(context)).ToArray();
        return context.InvokeFunction(name, evaluatedArgs);
    }
}

public interface IMathContext
{
    double GetVariable(string name);
    double InvokeFunction(string name, double[] arguments);
}

public class MathParser
{
    private readonly IReadOnlyList<QueryToken> _tokens;
    private int _position;

    public MathParser(IReadOnlyList<QueryToken> tokens)
    {
        _tokens = tokens;
        _position = 0;
    }

    public Expression? Parse()
    {
        try
        {
            var expr = ParseAddSubtract();
            return _position < _tokens.Count ? null : expr;
        }
        catch
        {
            return null;
        }
    }

    private QueryToken? Current =>
        _position < _tokens.Count ? _tokens[_position] : null;

    private QueryToken Consume()
    {
        var token = _tokens[_position];
        _position++;
        return token;
    }

    private Expression ParseAddSubtract()
    {
        var left = ParseMultiplyDivide();

        while (Current is { Kind: QueryTokenKind.OperatorAdd or QueryTokenKind.OperatorSubtract })
        {
            var op = Consume().Kind;
            var right = ParseMultiplyDivide();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParseMultiplyDivide()
    {
        var left = ParsePrimary();

        while (Current is { Kind: QueryTokenKind.OperatorMultiply or QueryTokenKind.OperatorDivide or QueryTokenKind.OperatorModulo })
        {
            var op = Consume().Kind;
            var right = ParsePrimary();
            left = new BinaryExpression(left, op, right);
        }

        return left;
    }

    private Expression ParsePrimary()
    {
        var token = Current ?? throw new InvalidOperationException("Unexpected end of expression");

        switch (token.Kind)
        {
            case QueryTokenKind.Number:
                Consume();
                return new ConstantExpression(double.Parse(token.Value, System.Globalization.CultureInfo.InvariantCulture));

            case QueryTokenKind.Variable:
                Consume();
                return new VariableExpression(token.Value);

            case QueryTokenKind.Identifier:
                Consume();
                if (Current is { Kind: QueryTokenKind.BracketOpen })
                {
                    Consume();
                    var args = new List<Expression>();
                    if (Current is not { Kind: QueryTokenKind.BracketClose })
                    {
                        args.Add(ParseAddSubtract());
                        while (Current is { Kind: QueryTokenKind.Comma })
                        {
                            Consume();
                            args.Add(ParseAddSubtract());
                        }
                    }
                    if (Current is not { Kind: QueryTokenKind.BracketClose })
                        throw new InvalidOperationException("Expected closing bracket");
                    Consume();
                    return new FunctionCallExpression(token.Value, args.ToArray());
                }
                throw new InvalidOperationException($"Unexpected identifier: {token.Value}");

            case QueryTokenKind.BracketOpen:
                Consume();
                var expr = ParseAddSubtract();
                if (Current is not { Kind: QueryTokenKind.BracketClose })
                    throw new InvalidOperationException("Expected closing bracket");
                Consume();
                return new BracketExpression(expr);

            default:
                throw new InvalidOperationException($"Unexpected token: {token.Kind}");
        }
    }
}