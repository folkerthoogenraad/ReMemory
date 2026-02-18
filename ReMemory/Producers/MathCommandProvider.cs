using System.Globalization;
using ReMemory.Commands;
using ReMemory.Query.Maths;

namespace ReMemory.Producers;

public class MathCommandProvider : ICommandProvider, IMathContext
{
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery reMemoryQuery)
    {
        var parser = new MathParser(reMemoryQuery.Tokens);
        var exp = parser.Parse();
        
        if(exp == null) return [];

        try
        {
            var result = exp.Evaluate(this);
            
            var resultString = result.ToString(CultureInfo.InvariantCulture);
        
            return [
                new CopyCommand(resultString)
                {
                    Name = resultString,
                    Action = "Copy",
                    Description = "Copy",
                }
            ];
        }
        catch (Exception ex)
        {
            return [
                new InfoCommand() { Description = ex.Message }
            ];
        }
        
       
    }

    public double GetVariable(string name)
    {
        throw new Exception($"Variable '${name}' not found");
    }

    public double InvokeFunction(string name, double[] arguments)
    {
        // Trigonometric
        if(name == "sin" && arguments.Length == 1) return Math.Sin(arguments[0]);
        if(name == "cos" && arguments.Length == 1) return Math.Cos(arguments[0]);
        if(name == "tan" && arguments.Length == 1) return Math.Tan(arguments[0]);
        if(name == "asin" && arguments.Length == 1) return Math.Asin(arguments[0]);
        if(name == "acos" && arguments.Length == 1) return Math.Acos(arguments[0]);
        if(name == "atan" && arguments.Length == 1) return Math.Atan(arguments[0]);
        if(name == "atan2" && arguments.Length == 2) return Math.Atan2(arguments[0], arguments[1]);

        // Hyperbolic
        if(name == "sinh" && arguments.Length == 1) return Math.Sinh(arguments[0]);
        if(name == "cosh" && arguments.Length == 1) return Math.Cosh(arguments[0]);
        if(name == "tanh" && arguments.Length == 1) return Math.Tanh(arguments[0]);

        // Exponential / logarithmic
        if(name == "sqrt" && arguments.Length == 1) return Math.Sqrt(arguments[0]);
        if(name == "cbrt" && arguments.Length == 1) return Math.Cbrt(arguments[0]);
        if(name == "pow" && arguments.Length == 2) return Math.Pow(arguments[0], arguments[1]);
        if(name == "exp" && arguments.Length == 1) return Math.Exp(arguments[0]);
        if(name == "ln" && arguments.Length == 1) return Math.Log(arguments[0]);
        if(name == "log" && arguments.Length == 1) return Math.Log10(arguments[0]);
        if(name == "log" && arguments.Length == 2) return Math.Log(arguments[0], arguments[1]);
        if(name == "log2" && arguments.Length == 1) return Math.Log2(arguments[0]);

        // Rounding
        if(name == "abs" && arguments.Length == 1) return Math.Abs(arguments[0]);
        if(name == "floor" && arguments.Length == 1) return Math.Floor(arguments[0]);
        if(name == "ceil" && arguments.Length == 1) return Math.Ceiling(arguments[0]);
        if(name == "round" && arguments.Length == 1) return Math.Round(arguments[0]);
        if(name == "round" && arguments.Length == 2) return Math.Round(arguments[0], (int)arguments[1]);
        if(name == "trunc" && arguments.Length == 1) return Math.Truncate(arguments[0]);
        if(name == "sign" && arguments.Length == 1) return Math.Sign(arguments[0]);

        // Min / max / clamp
        if(name == "min" && arguments.Length == 2) return Math.Min(arguments[0], arguments[1]);
        if(name == "max" && arguments.Length == 2) return Math.Max(arguments[0], arguments[1]);
        if(name == "clamp" && arguments.Length == 3) return Math.Clamp(arguments[0], arguments[1], arguments[2]);

        // Conversion
        if(name == "todeg" && arguments.Length == 1) return arguments[0] * (180.0 / Math.PI);
        if(name == "torad" && arguments.Length == 1) return arguments[0] * (Math.PI / 180.0);

        // Random
        if(name == "rand" && arguments.Length == 0) return Random.Shared.NextDouble();
        if(name == "rand" && arguments.Length == 1) return Random.Shared.NextDouble() * arguments[0];
        if(name == "rand" && arguments.Length == 2) return arguments[0] + Random.Shared.NextDouble() * (arguments[1] - arguments[0]);
        if(name == "randint" && arguments.Length == 1) return Random.Shared.Next((int)arguments[0]);
        if(name == "randint" && arguments.Length == 2) return Random.Shared.Next((int)arguments[0], (int)arguments[1]);

        throw new Exception($"Function '{name}' does not exist.");
    }
}