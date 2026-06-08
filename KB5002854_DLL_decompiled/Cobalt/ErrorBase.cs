namespace Cobalt;

public abstract class ErrorBase
{
	public string Message { get; private set; }

	protected ErrorBase(string message)
	{
		Message = message ?? "";
	}

	public abstract string ToNumericalString();

	public abstract string ToVerboseString();
}
