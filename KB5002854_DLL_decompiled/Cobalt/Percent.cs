using System;

namespace Cobalt;

public struct Percent
{
	private readonly int _percent;

	public Percent(ulong percent)
	{
		_percent = checked((int)Math.Min(100uL, percent));
	}

	public Percent(long percent)
	{
		_percent = checked((int)Math.Min(100L, percent));
	}

	public override string ToString()
	{
		return $"{_percent}%";
	}
}
