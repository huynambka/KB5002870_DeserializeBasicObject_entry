using System;

namespace Cobalt;

public static class GuidExtensions
{
	public static ulong StandardSerializedSize(this Guid guid)
	{
		return 16uL;
	}
}
