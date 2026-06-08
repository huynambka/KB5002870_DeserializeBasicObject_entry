using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class Split : NamedID<int>
{
	internal int ExternalSplitID;

	internal DateTime StartDate;

	internal DateTime EndDate;

	public Split()
	{
	}

	internal Split(string name, int splitID)
		: this(name, splitID, DateTime.MinValue, DateTime.MaxValue)
	{
	}

	internal Split(string name, int splitID, DateTime start, DateTime end)
		: base(name, splitID)
	{
		StartDate = start;
		EndDate = end;
	}

	internal static string MakeSplitName(string prefix, int splitID)
	{
		return $"{prefix}.{splitID}";
	}
}
