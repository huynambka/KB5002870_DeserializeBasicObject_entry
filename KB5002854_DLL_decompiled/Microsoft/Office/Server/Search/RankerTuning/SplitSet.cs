using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class SplitSet
{
	private List<QueryDataFeatures> queryDataFeatures;

	private string name;

	private int id;

	private int startSplit;

	private int numSplits;

	private int maxNumRandoms;

	internal List<QueryDataFeatures> QueryDataFeatures
	{
		get
		{
			return queryDataFeatures;
		}
		set
		{
			queryDataFeatures = value;
		}
	}

	internal string Name => name;

	internal int ID => id;

	internal int StartSplit => startSplit;

	internal int NumSplits => numSplits;

	internal int MaxNumRandoms => maxNumRandoms;

	internal SplitSet(string name, int id, int startSplit, int numSplits, int maxNumRandoms)
	{
		this.name = name;
		this.id = id;
		this.startSplit = startSplit;
		this.numSplits = numSplits;
		this.maxNumRandoms = ((maxNumRandoms < 0) ? int.MaxValue : maxNumRandoms);
	}
}
