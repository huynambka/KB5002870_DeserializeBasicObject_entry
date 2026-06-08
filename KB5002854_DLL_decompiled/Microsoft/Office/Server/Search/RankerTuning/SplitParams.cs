namespace Microsoft.Office.Server.Search.RankerTuning;

internal class SplitParams : Split
{
	internal int MaxNumQueries;

	internal SplitParams(int id, int defaultMaxNumQueries)
	{
		base.ID = id;
		MaxNumQueries = defaultMaxNumQueries;
		if (MaxNumQueries <= 0)
		{
			MaxNumQueries = int.MaxValue;
		}
	}
}
