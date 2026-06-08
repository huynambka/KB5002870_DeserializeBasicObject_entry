using System.Globalization;

namespace AbsBlobStore;

public class HResultError : SingleValueErrorBase
{
	public HResultError(uint errorValue, string message)
		: base(errorValue, message)
	{
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "HRESULT=0x{0:X8}", new object[1] { base.ErrorValue });
	}
}
