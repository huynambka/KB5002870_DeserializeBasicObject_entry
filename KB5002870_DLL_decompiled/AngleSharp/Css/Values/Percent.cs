using System;

namespace AngleSharp.Css.Values;

public struct Percent : IEquatable<Percent>, IComparable<Percent>, IFormattable
{
	public static readonly Percent Zero = new Percent(0f);

	public static readonly Percent Fifty = new Percent(50f);

	public static readonly Percent Hundred = new Percent(100f);

	private readonly float _value;

	public float NormalizedValue => _value * 0.01f;

	public float Value => _value;

	public Percent(float value)
	{
		_value = value;
	}

	public static bool operator >=(Percent a, Percent b)
	{
		return a._value >= b._value;
	}

	public static bool operator >(Percent a, Percent b)
	{
		return a._value > b._value;
	}

	public static bool operator <=(Percent a, Percent b)
	{
		return a._value <= b._value;
	}

	public static bool operator <(Percent a, Percent b)
	{
		return a._value < b._value;
	}

	public int CompareTo(Percent other)
	{
		return _value.CompareTo(other._value);
	}

	public bool Equals(Percent other)
	{
		return _value == other._value;
	}

	public static bool operator ==(Percent a, Percent b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Percent a, Percent b)
	{
		return !a.Equals(b);
	}

	public override bool Equals(object obj)
	{
		Percent? percent = obj as Percent?;
		if (percent.HasValue)
		{
			return Equals(percent.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public override string ToString()
	{
		return _value + "%";
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return _value.ToString(format, formatProvider) + "%";
	}
}
