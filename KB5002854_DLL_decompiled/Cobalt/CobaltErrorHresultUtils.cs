using System;

namespace Cobalt;

public static class CobaltErrorHresultUtils
{
	private const int OurFacilityCode = 13303808;

	private const int OurFlags = -1610612736;

	private const int OurFlagsAndFacility = -1597308928;

	private const int FlagsAndFacilityMask = -65536;

	private const int ErrorValueMask = 65535;

	public static bool IsCobaltHresult(int hresult)
	{
		return (-65536 & hresult) == -1597308928;
	}

	public static ErrorValue GetErrorValueFromCobaltHresult(int hresult)
	{
		if (!IsCobaltHresult(hresult))
		{
			throw new ArgumentException("hresult {0} is not a Cobalt hresult", hresult.ToString("x"));
		}
		return (ErrorValue)checked((uint)(0xFFFF & hresult));
	}

	public static int MapToCustomHresult(ErrorValue errorValue)
	{
		return -1597308928 | (checked((int)errorValue) & 0xFFFF);
	}
}
