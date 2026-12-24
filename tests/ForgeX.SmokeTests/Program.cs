using ForgeX.Core;
var passed = 0;
void Test(string name, Action action)
{
    try { action(); Console.WriteLine("PASS " + name); passed++; }
    catch (Exception error) { Console.Error.WriteLine("FAIL " + name + ": " + error.Message); Environment.ExitCode = 1; }
}
Test("string output and arithmetic", () =>
{
    var writer = new StringWriter();
    new ForgeXEngine(writer).Run("fn main() {\n let n: Float64 = 2 + 3 * 4\n println(\"value=\" + n)\n}");
    if (writer.ToString().Trim() != "value=14") throw new Exception(writer.ToString());
});
Test("var is mutable", () =>
{
    var writer = new StringWriter();
    new ForgeXEngine(writer).Run("fn main() {\n var n: Int = 1\n n = n + 1\n println(n)\n}");
    if (writer.ToString().Trim() != "2") throw new Exception(writer.ToString());
});
Test("let is immutable", () =>
{
    try
    {
        new ForgeXEngine(TextWriter.Null).Run("fn main() {\n let n: Int = 1\n n = 2\n}");
        throw new Exception("let assignment unexpectedly succeeded");
    }
    catch (ForgeXException error) when (error.Message.Contains("immutable")) { }
});
Test("if condition executes", () =>
{
    var writer = new StringWriter();
    new ForgeXEngine(writer).Run("fn main() {\n if 2 > 1 {\n println(\"yes\")\n }\n}");
    if (writer.ToString().Trim() != "yes") throw new Exception(writer.ToString());
});
Test("division by zero reports an error", () =>
{
    try
    {
        new ForgeXEngine(TextWriter.Null).Run("fn main() {\n println(1 / 0)\n}");
        throw new Exception("division by zero unexpectedly succeeded");
    }
    catch (ForgeXException error) when (error.Message.Contains("Division by zero")) { }
});
Console.WriteLine($"{passed}/5 ForgeX smoke tests passed.");
