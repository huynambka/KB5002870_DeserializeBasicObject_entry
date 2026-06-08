using System;

namespace Cobalt;

public struct PositiveInt
{
	public readonly ulong Value;

	public PositiveInt(ulong value)
	{
		Value = value;
	}

	public PositiveInt(long value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		Value = checked((ulong)value);
	}

	public static int Min(PositiveInt a, int b)
	{
		if (b < 0)
		{
			return b;
		}
		checked
		{
			if (a.Value > (ulong)b)
			{
				return b;
			}
			return (int)(long)a;
		}
	}

	public static implicit operator PositiveInt(ulong value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator PositiveInt(long value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator PositiveInt(uint value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator PositiveInt(int value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator PositiveInt(ushort value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator PositiveInt(short value)
	{
		return new PositiveInt(value);
	}

	public static implicit operator ulong(PositiveInt value)
	{
		return value.Value;
	}

	public static explicit operator long(PositiveInt value)
	{
		return checked((long)value.Value);
	}

	public static PositiveInt operator +(PositiveInt x, PositiveInt y)
	{
		return new PositiveInt(checked(x.Value + y.Value));
	}

	public static PositiveInt operator -(PositiveInt x, PositiveInt y)
	{
		return new PositiveInt(checked(x.Value - y.Value));
	}

	public override string ToString()
	{
		return Value.ToString();
	}
}
