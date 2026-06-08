using System;

namespace Cobalt.ProgressReporting;

public struct PercentageWorkValue : IWorkValue
{
	public uint Value;

	public PercentageWorkValue(uint value)
	{
		Value = Math.Min(100u, value);
	}

	public PercentageWorkValue(int value)
	{
		Value = checked((uint)Math.Max(0, Math.Min(100, value)));
	}

	public static PercentageWorkValue From(IWorkValue value)
	{
		return new PercentageWorkValue(checked((uint)Math.Round((double)value.GetAbsoluteValue() * 100.0 / 4294967295.0)));
	}

	public uint GetAbsoluteValue()
	{
		checked
		{
			return (uint)unchecked(checked(unchecked((ulong)Value) * 4294967295uL) / 100);
		}
	}

	public AbsoluteWorkValue GetAbsolute()
	{
		return AbsoluteWorkValue.From(this);
	}

	public PercentageWorkValue GetPercentage()
	{
		return this;
	}

	public static implicit operator uint(PercentageWorkValue value)
	{
		return value.Value;
	}

	public static implicit operator int(PercentageWorkValue value)
	{
		return checked((int)value.Value);
	}
}
