using System;

namespace Microsoft.Office.Audit.Schema;

public static class CombGuidGenerator
{
	public static Guid NewGuid()
	{
		return NewGuid(DateTime.UtcNow);
	}

	public static Guid NewGuid(DateTime time)
	{
		return NewGuid(Guid.NewGuid(), time);
	}

	public static DateTime ExtractDateTimeFromCombGuid(Guid guid)
	{
		long ticksFromGuid = GetTicksFromGuid(guid);
		return new DateTime(ticksFromGuid, DateTimeKind.Utc);
	}

	public static bool IsCombGuid(Guid guid)
	{
		long ticksFromGuid = GetTicksFromGuid(guid);
		if (DateTime.MinValue.Ticks <= ticksFromGuid)
		{
			return ticksFromGuid <= DateTime.MaxValue.Ticks;
		}
		return false;
	}

	private static long GetTicksFromGuid(Guid guid)
	{
		byte[] sourceArray = guid.ToByteArray();
		byte[] array = new byte[8];
		Array.Copy(sourceArray, 10, array, 0, 6);
		Array.Copy(sourceArray, 8, array, 6, 2);
		Array.Reverse(array);
		return BitConverter.ToInt64(array, 0);
	}

	public static Guid NewGuid(Guid guid, DateTime time)
	{
		byte[] array = guid.ToByteArray();
		byte[] bytes = BitConverter.GetBytes(time.Ticks);
		Array.Reverse(bytes);
		Array.Copy(bytes, 0, array, 10, 6);
		Array.Copy(bytes, 6, array, 8, 2);
		return new Guid(array);
	}
}
