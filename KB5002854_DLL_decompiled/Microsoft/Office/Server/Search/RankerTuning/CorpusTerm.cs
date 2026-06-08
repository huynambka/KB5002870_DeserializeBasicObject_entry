using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
internal class CorpusTerm : NamedID<int>
{
	internal long DocCount;

	internal int CoffinTermID => base.ID;

	internal string Term => base.Name;

	internal CorpusTerm()
	{
	}

	internal CorpusTerm(string name, int id, long docCount)
		: base(name, id)
	{
		DocCount = docCount;
	}

	public override string ToString()
	{
		return $"{base.ToString()} DocCount:{DocCount}";
	}
}
