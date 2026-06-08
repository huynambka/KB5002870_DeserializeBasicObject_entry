using System;
using AngleSharp.Extensions;

namespace AngleSharp.Css.Values;

public struct Angle : IEquatable<Angle>, IComparable<Angle>, IFormattable
{
	public enum Unit : ushort
	{
		None,
		Deg,
		Rad,
		Grad,
		Turn
	}

	public static readonly Angle Zero = new Angle(0f, Unit.Rad);

	public static readonly Angle HalfQuarter = new Angle(45f, Unit.Deg);

	public static readonly Angle Quarter = new Angle(90f, Unit.Deg);

	public static readonly Angle TripleHalfQuarter = new Angle(135f, Unit.Deg);

	public static readonly Angle Half = new Angle(180f, Unit.Deg);

	private readonly float _value;

	private readonly Unit _unit;

	public float Value => _value;

	public Unit Type => _unit;

	public string UnitString => _unit switch
	{
		Unit.Deg => UnitNames.Deg, 
		Unit.Grad => UnitNames.Grad, 
		Unit.Turn => UnitNames.Turn, 
		Unit.Rad => UnitNames.Rad, 
		_ => string.Empty, 
	};

	public Angle(float value, Unit unit)
	{
		_value = value;
		_unit = unit;
	}

	public static bool operator >=(Angle a, Angle b)
	{
		int num = a.CompareTo(b);
		if (num != 0)
		{
			return num == 1;
		}
		return true;
	}

	public static bool operator >(Angle a, Angle b)
	{
		return a.CompareTo(b) == 1;
	}

	public static bool operator <=(Angle a, Angle b)
	{
		int num = a.CompareTo(b);
		if (num != 0)
		{
			return num == -1;
		}
		return true;
	}

	public static bool operator <(Angle a, Angle b)
	{
		return a.CompareTo(b) == -1;
	}

	public int CompareTo(Angle other)
	{
		return ToRadian().CompareTo(other.ToRadian());
	}

	public static bool TryParse(string s, out Angle result)
	{
		float result2 = 0f;
		Unit unit = GetUnit(s.CssUnit(out result2));
		if (unit != Unit.None)
		{
			result = new Angle(result2, unit);
			return true;
		}
		result = default(Angle);
		return false;
	}

	public static Unit GetUnit(string s)
	{
		return s switch
		{
			"deg" => Unit.Deg, 
			"grad" => Unit.Grad, 
			"turn" => Unit.Turn, 
			"rad" => Unit.Rad, 
			_ => Unit.None, 
		};
	}

	public float ToRadian()
	{
		return _unit switch
		{
			Unit.Deg => (float)(Math.PI / 180.0 * (double)_value), 
			Unit.Grad => (float)(Math.PI / 200.0 * (double)_value), 
			Unit.Turn => (float)(Math.PI * 2.0 * (double)_value), 
			_ => _value, 
		};
	}

	public float ToTurns()
	{
		return _unit switch
		{
			Unit.Deg => (float)((double)_value / 360.0), 
			Unit.Grad => (float)((double)_value / 400.0), 
			Unit.Rad => (float)((double)_value / (Math.PI * 2.0)), 
			_ => _value, 
		};
	}

	public bool Equals(Angle other)
	{
		return ToRadian() == other.ToRadian();
	}

	public static bool operator ==(Angle a, Angle b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(Angle a, Angle b)
	{
		return !a.Equals(b);
	}

	public override bool Equals(object obj)
	{
		Angle? angle = obj as Angle?;
		if (angle.HasValue)
		{
			return Equals(angle.Value);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)_value;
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
