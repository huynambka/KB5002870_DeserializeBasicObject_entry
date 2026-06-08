using System;
using AngleSharp.Extensions;

namespace AngleSharp.Css.Values;

public struct Time : IEquatable<Time>, IComparable<Time>, IFormattable
{
	public enum Unit : ushort
	{
		None,
		Ms,
		S
	}

	public static readonly Time Zero = new Time(0f, Unit.Ms);

	private readonly float _value;

	private readonly Unit _unit;

	public float Value => _value;

	public Unit Type => _unit;

	public string UnitString => _unit switch
	{
		Unit.Ms => UnitNames.Ms, 
		Unit.S => UnitNames.S, 
		_ => string.Empty, 
	};

	public Time(float value, Unit unit)
	{
		_value = value;
		_unit = unit;
	}

	public static bool operator >=(Time a, Time b)
	{
		int num = a.CompareTo(b);
		if (num != 0)
		{
			return num == 1;
		}
		return true;
	}

	public static bool operator >(Time a, Time b)
	{
		return a.CompareTo(b) == 1;
	}

	public static bool operator <=(Time a, Time b)
	{
		int num = a.CompareTo(b);
		if (num != 0)
		{
			return num == -1;
		}
		return true;
	}

	public static bool operator <(Time a, Time b)
	{
		return a.CompareTo(b) == -1;
	}

	public int CompareTo(Time other)
	{
		return ToMilliseconds().CompareTo(other.ToMilliseconds());
	}

	public static bool TryParse(string s, out Time result)
	{
		float result2 = 0f;
		Unit unit = GetUnit(s.CssUnit(out result2));
		if (unit != Unit.None)
		{
			result = new Time(result2, unit);
			return true;
		}
		result = default(Time);
		return false;
	}

	public static Unit GetUnit(string s)
	{
		if (!(s == "s"))
		{
			if (s == "ms")
			{
				return Unit.Ms;
			}
			return Unit.None;
		}
		return Unit.S;
	}

	public float ToMilliseconds()
	{
		if (_unit != Unit.S)
		{
			return _value;
		}
		return _value * 1000f;
	}

	public bool Equals(Time other)
	{
		return ToMilliseconds() == other.ToMilliseconds();
	}

	public static bool operator ==(Time a, Time b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Time a, Time b)
	{
		return !a.Equals(b);
	}

	public override bool Equals(object obj)
	{
		Time? time = obj as Time?;
		if (time.HasValue)
		{
			return Equals(time.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public override string ToString()
	{
		return _value + UnitString;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return _value.ToString(format, formatProvider) + UnitString;
	}
}
