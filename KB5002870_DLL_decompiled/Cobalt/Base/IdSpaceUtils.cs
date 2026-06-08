using System;

namespace Cobalt.Base;

public static class IdSpaceUtils
{
	public const int MaxIdSpaceBits = 12;

	public const uint MaxIntegerForCombinedWithInteger32 = 1048575u;

	public static uint CombineWithInteger32(IdSpace idSpace, uint integer)
	{
		if (idSpace > IdSpace.Max)
		{
			throw new ArgumentOutOfRangeException("idSpace");
		}
		if (integer > 1048575)
		{
			throw new ArgumentOutOfRangeException("integer");
		}
		return integer | ((uint)idSpace << 20);
	}

	public static IdSpace GetIdSpaceFromCombinedValue(uint combined)
	{
		return (IdSpace)(combined >> 20);
	}

	public static uint GetIntegerFromCombinedValue(uint combined)
	{
		return combined & 0xFFFFF;
	}

	public static uint GetIntegerIfIdSpaceEquals(uint combined, IdSpace idSpace)
	{
		if (combined >> 20 != (uint)idSpace)
		{
			return 0u;
		}
		return combined & 0xFFFFF;
	}
}
