using System;

namespace Cobalt.ProgressReporting;

public struct CustomWorkValue : IWorkValue
{
	public uint WorkTotal;

	public uint WorkDone;

	public CustomWorkValue(ulong workTotal, ulong workDone)
	{
		checked
		{
			WorkTotal = (uint)Math.Max(0uL, Math.Min(4294967295uL, workTotal));
			WorkDone = (uint)Math.Max(0uL, Math.Min(4294967295uL, workDone));
			WorkDone = Math.Min(WorkTotal, WorkDone);
		}
	}

	public CustomWorkValue(long workTotal, long workDone)
	{
		checked
		{
			WorkTotal = (uint)Math.Max(0L, Math.Min(4294967295L, workTotal));
			WorkDone = (uint)Math.Max(0L, Math.Min(4294967295L, workDone));
			WorkDone = Math.Min(WorkTotal, WorkDone);
		}
	}

	public CustomWorkValue(ulong workTotal, long workDone)
	{
		checked
		{
			WorkTotal = (uint)Math.Max(0uL, Math.Min(4294967295uL, workTotal));
			WorkDone = (uint)Math.Max(0L, Math.Min(4294967295L, workDone));
			WorkDone = Math.Min(WorkTotal, WorkDone);
		}
	}

	public CustomWorkValue(long workTotal, ulong workDone)
	{
		checked
		{
			WorkTotal = (uint)Math.Max(0L, Math.Min(4294967295L, workTotal));
			WorkDone = (uint)Math.Max(0uL, Math.Min(4294967295uL, workDone));
			WorkDone = Math.Min(WorkTotal, WorkDone);
		}
	}

	public static CustomWorkValue From(IWorkValue value, uint workTotal)
	{
		checked
		{
			return new CustomWorkValue(workTotal, (uint)unchecked(checked(unchecked((ulong)value.GetAbsoluteValue()) * unchecked((ulong)workTotal)) / uint.MaxValue));
		}
	}

	public uint GetAbsoluteValue()
	{
		if (WorkTotal == 0)
		{
			return 0u;
		}
		checked
		{
			return (uint)unchecked(checked(unchecked((ulong)WorkDone) * 4294967295uL) / WorkTotal);
		}
	}

	public AbsoluteWorkValue GetAbsolute()
	{
		return AbsoluteWorkValue.From(this);
	}

	public PercentageWorkValue GetPercentage()
	{
		return PercentageWorkValue.From(this);
	}

	public static implicit operator uint(CustomWorkValue value)
	{
		return value.WorkDone;
	}
}
