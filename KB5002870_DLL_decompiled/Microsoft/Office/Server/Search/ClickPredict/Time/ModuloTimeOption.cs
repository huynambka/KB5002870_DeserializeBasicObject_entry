using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict.Time;

[Serializable]
public struct ModuloTimeOption
{
	public const int TimeRange = 32767;

	private const ushort TimeRangeU16 = 32767;

	private const ushort ValidTimeBit = 32768;

	private ushort Value;

	public static readonly DateTime BaseTime = new DateTime(1970, 1, 1, 0, 0, 0);

	public ushort ModuloTime => (ushort)(Value & 0x7FFF);

	public bool Empty => Value >> 15 == 0;

	private ModuloTimeOption(ushort value)
	{
		Value = value;
	}

	public ModuloTimeOption(DateTime time, DatePart datePart)
	{
		double num = 0.0;
		switch (datePart)
		{
		case DatePart.Day:
			num = (time - BaseTime).TotalDays;
			break;
		case DatePart.Hour:
			num = (time - BaseTime).TotalHours;
			break;
		case DatePart.Millisecond:
			num = (time - BaseTime).TotalMilliseconds;
			break;
		case DatePart.Minute:
			num = (time - BaseTime).TotalMinutes;
			break;
		case DatePart.Second:
			num = (time - BaseTime).TotalSeconds;
			break;
		}
		if (num < 0.0)
		{
			throw new ArgumentException("Time is before base time.", "time");
		}
		ushort num2 = (ushort)((int)Math.Floor(num) % 32767);
		Value = (ushort)(0x8000 | num2);
	}

	public ModuloTimeOption(DateTime time)
		: this(time, DatePart.Hour)
	{
	}

	public ushort Subtract(ModuloTimeOption earlierTime)
	{
		ushort value = Value;
		ushort value2 = earlierTime.Value;
		if (Empty || earlierTime.Empty)
		{
			return 0;
		}
		if (value2 > value)
		{
			return (ushort)(32767 - (value2 - value));
		}
		return (ushort)(value - value2);
	}

	public static ushort operator -(ModuloTimeOption laterTime, ModuloTimeOption earlierTime)
	{
		return laterTime.Subtract(earlierTime);
	}

	public bool GreaterThan(ModuloTimeOption time)
	{
		if (Empty || time.Empty || this == time)
		{
			return false;
		}
		return GetLatest(this, time) == this;
	}

	public static bool operator >(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		return time1.GreaterThan(time2);
	}

	public static int Compare(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		if (time1 == time2)
		{
			return 0;
		}
		if (time1 < time2)
		{
			return -1;
		}
		return 1;
	}

	public bool LessThan(ModuloTimeOption time)
	{
		if (Empty || time.Empty || this == time)
		{
			return false;
		}
		return GetLatest(this, time) == time;
	}

	public static bool operator <(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		return time1.LessThan(time2);
	}

	public static bool operator ==(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		if (time1.Empty && time2.Empty)
		{
			return true;
		}
		if (time1.Empty || time2.Empty)
		{
			return false;
		}
		return time1.Value == time2.Value;
	}

	public static bool operator !=(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		return !(time1 == time2);
	}

	public override string ToString()
	{
		if (Empty)
		{
			return "empty";
		}
		return Value.ToString(CultureInfo.InvariantCulture);
	}

	public override int GetHashCode()
	{
		return Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is ModuloTimeOption)
		{
			return (ModuloTimeOption)obj == this;
		}
		return false;
	}

	public ushort ToUInt16()
	{
		return Value;
	}

	public static ModuloTimeOption FromUInt16(ushort value)
	{
		return new ModuloTimeOption(value);
	}

	public static ModuloTimeOption GetLatest(ModuloTimeOption time1, ModuloTimeOption time2)
	{
		if (time1.Empty)
		{
			return time2;
		}
		if (time2.Empty)
		{
			return time1;
		}
		ushort moduloTime = time1.ModuloTime;
		ushort moduloTime2 = time2.ModuloTime;
		int num = ((moduloTime > moduloTime2) ? (moduloTime - moduloTime2) : (32767 - moduloTime2 + moduloTime));
		int num2 = ((moduloTime2 > moduloTime) ? (moduloTime2 - moduloTime) : (32767 - moduloTime + moduloTime2));
		if (num >= num2)
		{
			return time2;
		}
		return time1;
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write(Value);
	}

	public static ModuloTimeOption ReadBinary(BinaryReader reader)
	{
		return new ModuloTimeOption(reader.ReadUInt16());
	}
}
