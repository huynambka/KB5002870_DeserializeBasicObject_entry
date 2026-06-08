using System;
using AngleSharp.Extensions;

namespace AngleSharp.Css.Values;

public struct Resolution : IEquatable<Resolution>, IComparable<Resolution>, IFormattable
{
	public enum Unit
	{
		None,
		Dpi,
		Dpcm,
		Dppx
	}

	private readonly float _value;

	private readonly Unit _unit;

	public float Value => _value;

	public Unit Type => _unit;

	public string UnitString => _unit switch
	{
		Unit.Dpcm => UnitNames.Dpcm, 
		Unit.Dpi => UnitNames.Dpi, 
		Unit.Dppx => UnitNames.Dppx, 
		_ => string.Empty, 
	};

	public Resolution(float value, Unit unit)
	{
		_value = value;
		_unit = unit;
	}

	public static bool TryParse(string s, out Resolution result)
	{
		float result2 = 0f;
		Unit unit = GetUnit(s.CssUnit(out result2));
		if (unit != Unit.None)
		{
			result = new Resolution(result2, unit);
			return true;
		}
		result = default(Resolution);
		return false;
	}

	public static Unit GetUnit(string s)
	{
		return s switch
		{
			"dpcm" => Unit.Dpcm, 
			"dpi" => Unit.Dpi, 
			"dppx" => Unit.Dppx, 
			_ => Unit.None, 
		};
	}

	public float ToDotsPerPixel()
	{
		if (_unit == Unit.Dpi)
		{
			return _value / 96f;
		}
		if (_unit == Unit.Dpcm)
		{
			return _value * 127f / 4800f;
		}
		return _value;
	}

	public float To(Unit unit)
	{
		float num = ToDotsPerPixel();
		return unit switch
		{
			Unit.Dpi => num * 96f, 
			Unit.Dpcm => num * 50f * 96f / 127f, 
			_ => num, 
		};
	}

	public bool Equals(Resolution other)
	{
		if (_value == other._value)
		{
			return _unit == other._unit;
		}
		return false;
	}

	public int CompareTo(Resolution other)
	{
		return ToDotsPerPixel().CompareTo(other.ToDotsPerPixel());
	}

	public override bool Equals(object obj)
	{
		Resolution? resolution = obj as Resolution?;
		if (resolution.HasValue)
		{
			return Equals(resolution.Value);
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
