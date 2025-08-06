using Mathos.Parser;

class Program
{
    static void Main()
    {
        Dictionary<int, string> formulas = new()
        {
            { 1, "((140 - age) * weight * genderFactor) / (72 * Cr)" },
            { 2, "50 + 2.3 * (height - 60)" },
            { 3, "IBW + 0.4 * (actualWeight - IBW)" }
        };




        int inputId = 2;
        var variables = new Dictionary<string, double>
        {
            //{ "height",187 },
            //{ "age", 40 },
            //{ "weight", 80 },
            //{ "genderFactor", 0.85 },
            //{ "Cr", 1.1 },
            //{ "IBW",34}
            //isFemale ? 0.85 : 1.0
        };





        if (!formulas.TryGetValue(inputId, out var formula))
        {
            Console.WriteLine("Not Found");
            return;
        }

        var parser = new MathParser();

        foreach (var kv in variables)
        {
            parser.LocalVariables[kv.Key] = kv.Value;
        }

        try
        {
            double result = parser.Parse(formula);
            Console.WriteLine($"Result (ID={inputId}): {result:F2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception: {ex.Message}");
        }
    }
}
