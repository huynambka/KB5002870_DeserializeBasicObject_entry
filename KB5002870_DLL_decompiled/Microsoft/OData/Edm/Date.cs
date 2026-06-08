using System;
using System.Globalization;

namespace Microsoft.OData.Edm;

public struct Date : IComparable, IComparable<Date>, IEquatable<Date>
{
	public static readonly Date MinValue = new Date(1, 1, 1);

	public static readonly Date MaxValue = new Date(9999, 12, 31);

	private DateTime dateTime;

	public static Date Now => DateTime.Now;

	public int Year => dateTime.Year;

	public int Month => dateTime.Month;

	public int Day => dateTime.Day;

	public Date(int year, int month, int day)
	{
		this = default(Date);
		try
		{
			dateTime = new DateTime(year, month, day);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new FormatException(Strings.Date_InvalidDateParameters(year, month, day));
		}
	}

	public static bool operator ==(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime == secondOperand.dateTime;
	}

	public static bool operator !=(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime != secondOperand.dateTime;
	}

	public static bool operator <(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime < secondOperand.dateTime;
	}

	public static bool operator <=(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime <= secondOperand.dateTime;
	}

	public static bool operator >(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime > secondOperand.dateTime;
	}

	public static bool operator >=(Date firstOperand, Date secondOperand)
	{
		return firstOperand.dateTime >= secondOperand.dateTime;
	}

	public Date AddYears(int value)
	{
		try
		{
			return dateTime.AddYears(value);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new ArgumentOutOfRangeException("value", Strings.Date_InvalidAddedOrSubtractedResults);
		}
	}

	public Date AddMonths(int value)
	{
		try
		{
			return dateTime.AddMonths(value);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new ArgumentOutOfRangeException("value", Strings.Date_InvalidAddedOrSubtractedResults);
		}
	}

	public Date AddDays(int value)
	{
		try
		{
			return dateTime.AddDays(value);
		}
		catch (ArgumentOutOfRangeException)
		{
			throw new ArgumentOutOfRangeException("value", Strings.Date_InvalidAddedOrSubtractedResults);
		}
	}

	public static implicit operator DateTime(Date operand)
	{
		return operand.dateTime;
	}

	public static implicit operator Date(DateTime operand)
	{
		return new Date(operand.Year, operand.Month, operand.Day);
	}

	public override string ToString()
	{
		return dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	public int CompareTo(object obj)
	{
		if (obj is Date other)
		{
			return CompareTo(other);
		}
		throw new ArgumentException(Strings.Date_InvalidCompareToTarget(obj));
	}

	public int CompareTo(Date other)
	{
		return dateTime.CompareTo(other.dateTime);
	}

	public bool Equals(Date other)
	{
		return dateTime.Equals(other.dateTime);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || !(obj is Date))
		{
			return false;
		}
		return dateTime.Equals(((Date)obj).dateTime);
	}

	public override int GetHashCode()
	{
		return dateTime.GetHashCode();
	}

	public static Date Parse(string text)
	{
		return Parse(text, CultureInfo.CurrentCulture);
	}

	public static Date Parse(string text, IFormatProvider provider)
	{
		if (TryParse(text, provider, out var result))
		{
			return result;
		}
		throw new FormatException(Strings.Date_InvalidParsingString(text));
	}

	public static bool TryParse(string text, out Date result)
	{
		return TryParse(text, CultureInfo.CurrentCulture, out result);
	}

	public static bool TryParse(string text, IFormatProvider provider, out Date result)
	{
		DateTime result3;
		bool result2 = DateTime.TryParse(text, provider, DateTimeStyles.None, out result3);
		result = result3;
		return result2;
	}
}
