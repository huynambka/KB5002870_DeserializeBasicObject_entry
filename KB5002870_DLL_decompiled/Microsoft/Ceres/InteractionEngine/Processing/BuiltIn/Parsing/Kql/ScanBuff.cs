namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public abstract class ScanBuff
{
	public const int EOF = -1;

	public abstract int Pos { get; set; }

	public abstract int ReadPos { get; }

	public abstract int Read();

	public abstract int Peek();

	public abstract string GetString(int b, int e);
}
