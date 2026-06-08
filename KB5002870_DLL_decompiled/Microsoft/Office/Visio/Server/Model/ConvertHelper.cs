using System;

namespace Microsoft.Office.Visio.Server.Model;

internal static class ConvertHelper
{
	private const long DoubleDateOffset = 599264352000000000L;

	private const double OADateMinAsDouble = -657435.0;

	private const double OADateMaxAsDouble = 2958466.0;

	private const int MillisecondsPerDay = 86400000;

	private const long MaxMilliseconds = 315537897600000L;

	private const long OADateMinAsTicks = 31241376000000000L;

	private const long TicksPerDay = 864000000000L;

	private const long TicksPerMillisecond = 10000L;

	public static Result<sbyte> DoubleToSByte(double value)
	{
		checked
		{
			if (value >= 0.0)
			{
				value = Math.Floor(value);
				if (value <= 127.0)
				{
					return new Result<sbyte>((sbyte)value);
				}
			}
			else
			{
				value = Math.Ceiling(value);
				if (value >= -128.0)
				{
					return new Result<sbyte>((sbyte)value);
				}
			}
			return new Result<sbyte>(ErrorCode.Value);
		}
	}

	public static byte DoubleToByte(double value)
	{
		checked
		{
			if (value >= 0.0)
			{
				return (byte)(Math.Floor(value) % 256.0);
			}
			return (byte)(Math.Ceiling(value) % 256.0 + 256.0);
		}
	}

	public static short DoubleToInt16(double value)
	{
		checked
		{
			if (value >= 0.0)
			{
				value = Math.Floor(value);
				if (value <= 32767.0)
				{
					return (short)value;
				}
			}
			else
			{
				value = Math.Ceiling(value);
				if (value >= -32768.0)
				{
					return (short)value;
				}
			}
		}
		return (short)value;
	}

	public static ushort DoubleToUInt16(double value)
	{
		if (value >= 0.0)
		{
			return checked((ushort)(Math.Floor(value) % 65536.0));
		}
		return (ushort)(Math.Ceiling(value) % 65536.0 + 65536.0);
	}

	public static int DoubleToInt32(double value)
	{
		checked
		{
			if (value >= 0.0)
			{
				value = Math.Floor(value);
				if (value <= 2147483647.0)
				{
					return (int)value;
				}
			}
			else
			{
				value = Math.Ceiling(value);
				if (value >= -2147483648.0)
				{
					return (int)value;
				}
			}
		}
		return (int)value;
	}

	public static uint DoubleToUInt32(double value)
	{
		if (value >= 0.0)
		{
			return checked((uint)(Math.Floor(value) % 4294967296.0));
		}
		return (uint)(Math.Ceiling(value) % 4294967296.0 + 4294967296.0);
	}

	public static Result<DateTime> DoubleToDateTime(double value)
	{
		if (value <= -657435.0 || value >= 2958466.0)
		{
			return new Result<DateTime>(ErrorCode.Value);
		}
		checked
		{
			long num = (long)(value * 86400000.0 + ((value >= 0.0) ? 0.5 : (-0.5)));
			if (num < 0)
			{
				num -= unchecked(num % 86400000) * 2;
			}
			num += 59926435200000L;
			if (num < 0 || num >= 315537897600000L)
			{
				return new Result<DateTime>(ErrorCode.Value);
			}
			return new Result<DateTime>(new DateTime(num * 10000));
		}
	}

	public static double DateTimeToDouble(DateTime dateTime)
	{
		long num = dateTime.Ticks;
		if (num == 0)
		{
			return 0.0;
		}
		if (num < 864000000000L)
		{
			num = checked(num + 599264352000000000L);
		}
		if (num < 31241376000000000L)
		{
			return -657435.0;
		}
		long num2 = checked(num - 599264352000000000L) / 10000;
		if (num2 < 0)
		{
			long num3 = num2 % 86400000;
			if (num3 != 0)
			{
				num2 = checked(num2 - (86400000 + num3) * 2);
			}
		}
		return (double)num2 / 86400000.0;
	}

	internal static bool HasFlags(ConvertOptions options, ConvertOptions flags)
	{
		return (options & flags) == flags;
	}

	internal static ConvertOptions ClearFlags(ConvertOptions options, ConvertOptions flags)
	{
		return options & ~flags;
	}
}
