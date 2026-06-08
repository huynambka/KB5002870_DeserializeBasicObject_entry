using System;
using System.Globalization;

namespace Microsoft.OData.Edm;

public struct TimeOfDay : IComparable, IComparable<TimeOfDay>, IEquatable<TimeOfDay>
{
	public const long MaxTickValue = 863999999999L;

	public const long MinTickValue = 0L;

	public const long TicksPerHour = 36000000000L;

	public const long TicksPerMinute = 600000000L;

	public const long TicksPerSecond = 10000000L;

	public static readonly TimeOfDay MinValue = new TimeOfDay(0L);

	public static readonly TimeOfDay MaxValue = new TimeOfDay(863999999999L);

	private TimeSpan timeSpan;

	public static TimeOfDay Now => DateTime.Now.TimeOfDay;

	public int Hours => timeSpan.Hours;

	public int Minutes => timeSpan.Minutes;

	public int Seconds => timeSpan.Seconds;

	public long Milliseconds => timeSpan.Milliseconds;

	public long Ticks => timeSpan.Ticks;

	public TimeOfDay(int hour, int minute, int second, int millisecond)
	{
		this = default(TimeOfDay);
		if (hour < 0 || hour > 23 || minute < 0 || minute > 59 || second < 0 || second > 59 || millisecond < 0 || millisecond > 999)
		{
			throw new FormatException(Strings.TimeOfDay_InvalidTimeOfDayParameters(hour, minute, second, millisecond));
		}
		timeSpan = new TimeSpan(0, hour, minute, second, millisecond);
	}

	public TimeOfDay(long ticks)
	{
		this = default(TimeOfDay);
		if (ticks < 0 || ticks > 863999999999L)
		{
			throw new FormatException(Strings.TimeOfDay_TicksOutOfRange(ticks));
		}
		timeSpan = new TimeSpan(ticks);
	}

	public static bool operator !=(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan != secondOperand.timeSpan;
	}

	public static bool operator ==(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan == secondOperand.timeSpan;
	}

	public static bool operator >=(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan >= secondOperand.timeSpan;
	}

	public static bool operator >(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan > secondOperand.timeSpan;
	}

	public static bool operator <=(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan <= secondOperand.timeSpan;
	}

	public static bool operator <(TimeOfDay firstOperand, TimeOfDay secondOperand)
	{
		return firstOperand.timeSpan < secondOperand.timeSpan;
	}

	public static implicit operator TimeSpan(TimeOfDay time)
	{
		return time.timeSpan;
	}

	public static implicit operator TimeOfDay(TimeSpan timeSpan)
	{
		if (timeSpan.Days != 0 || timeSpan.Hours < 0 || timeSpan.Minutes < 0 || timeSpan.Milliseconds < 0 || timeSpan.Ticks < 0 || timeSpan.Ticks > 863999999999L)
		{
			throw new FormatException(Strings.TimeOfDay_ConvertErrorFromTimeSpan(timeSpan));
		}
		return new TimeOfDay(timeSpan.Ticks);
	}

	public bool Equals(TimeOfDay other)
	{
		return timeSpan.Equals(other.timeSpan);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || !(obj is TimeOfDay))
		{
			return false;
		}
		return timeSpan.Equals(((TimeOfDay)obj).timeSpan);
	}

	public override int GetHashCode()
	{
		return timeSpan.GetHashCode();
	}

	public override string ToString()
	{
		return timeSpan.ToString("hh\\:mm\\:ss\\.fffffff", CultureInfo.InvariantCulture);
	}

	public int CompareTo(object obj)
	{
		if (obj is TimeOfDay other)
		{
			return CompareTo(other);
		}
		throw new ArgumentException(Strings.TimeOfDay_InvalidCompareToTarget(obj));
	}

	public int CompareTo(TimeOfDay other)
	{
		return timeSpan.CompareTo(other.timeSpan);
	}

	public static TimeOfDay Parse(string text)
	{
		return Parse(text, CultureInfo.CurrentCulture);
	}

	public static TimeOfDay Parse(string text, IFormatProvider provider)
	{
		if (TryParse(text, provider, out var result))
		{
			return result;
		}
		throw new FormatException(Strings.TimeOfDay_InvalidParsingString(text));
	}

	public static bool TryParse(string text, out TimeOfDay result)
	{
		return TryParse(text, CultureInfo.CurrentCulture, out result);
	}

	public static bool TryParse(string text, IFormatProvider provider, out TimeOfDay result)
	{
		if (TimeSpan.TryParse(text, provider, out var result2) && result2.Ticks >= 0 && result2.Ticks <= 863999999999L)
		{
			result = new TimeOfDay(result2.Ticks);
			return true;
		}
		result = MinValue;
		return false;
	}
}
