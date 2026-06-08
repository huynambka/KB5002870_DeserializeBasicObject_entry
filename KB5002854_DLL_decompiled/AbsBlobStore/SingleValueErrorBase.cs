using System.Globalization;

namespace AbsBlobStore;

public abstract class SingleValueErrorBase : ErrorBase
{
	public uint ErrorValue { get; private set; }

	protected SingleValueErrorBase(uint errorValue, string message)
		: base(message)
	{
		ErrorValue = errorValue;
	}

	public override string ToNumericalString()
	{
		return ErrorValue.ToString(CultureInfo.InvariantCulture);
	}
}
