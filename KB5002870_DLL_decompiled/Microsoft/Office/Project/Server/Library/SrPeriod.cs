using System;

namespace Microsoft.Office.Project.Server.Library;

public struct SrPeriod : IComparable
{
	public DateTime Start;

	public DateTime End;

	public SrPeriod(long start, long end)
	{
		Start = new DateTime(start);
		End = new DateTime(end);
	}

	public SrPeriod(SrPeriod period)
	{
		Start = period.Start;
		End = period.End;
	}

	public int CompareTo(object obj)
	{
		int num = 0;
		if (!(obj is SrPeriod srPeriod))
		{
			throw new ArgumentException("object is not a SrPeriod");
		}
		if ((num = Start.CompareTo(srPeriod.Start)) == 0)
		{
			num = End.CompareTo(srPeriod.End);
		}
		return num;
	}
}
