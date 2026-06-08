namespace Cobalt.ProgressReporting;

public struct AbsoluteWorkValue : IWorkValue
{
	public uint Value;

	public AbsoluteWorkValue(uint value)
	{
		Value = value;
	}

	public static AbsoluteWorkValue From(IWorkValue value)
	{
		return new AbsoluteWorkValue(value.GetAbsoluteValue());
	}

	public override string ToString()
	{
		return $"{Value}/UInt32.MaxValue ({GetPercentage().Value}%)";
	}

	public uint GetAbsoluteValue()
	{
		return Value;
	}

	public AbsoluteWorkValue GetAbsolute()
	{
		return this;
	}

	public PercentageWorkValue GetPercentage()
	{
		return PercentageWorkValue.From(this);
	}

	public static implicit operator uint(AbsoluteWorkValue value)
	{
		return value.Value;
	}
}
