using System;

namespace Microsoft.SharePoint;

internal struct SPLongTickTimer
{
	private long m_ticksPerLongTick;

	internal long Value => Ticks / m_ticksPerLongTick;

	internal long TicksPerLongTick => m_ticksPerLongTick;

	private static long Ticks => DateTime.UtcNow.Ticks;

	internal SPLongTickTimer(long ticksPerLongTick)
	{
		m_ticksPerLongTick = ticksPerLongTick;
	}

	internal SPLongTickTimer Multiply(int count)
	{
		return new SPLongTickTimer(count * m_ticksPerLongTick);
	}

	internal long TicksSinceValue(long oldValue)
	{
		return (Value - oldValue) * m_ticksPerLongTick + Ticks % m_ticksPerLongTick;
	}
}
