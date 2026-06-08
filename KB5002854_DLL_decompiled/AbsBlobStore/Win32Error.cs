using System.Globalization;

namespace AbsBlobStore;

public class Win32Error : SingleValueErrorBase
{
	public Win32Error(uint errorValue, string message)
		: base(errorValue, message)
	{
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Win32=0x{0:X8}", new object[1] { base.ErrorValue });
	}
}
