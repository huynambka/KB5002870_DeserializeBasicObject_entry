using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class QueryDataRaw : QueryData
{
	protected Dictionary<int, QueryDocData> mQDocData;

	internal Dictionary<int, QueryDocData> QDocData
	{
		get
		{
			return mQDocData;
		}
		set
		{
			mQDocData = value;
		}
	}

	internal QueryDataRaw(CoffinLiteData coffinData, TuningQuery tq)
		: base(coffinData, tq)
	{
		mQDocData = new Dictionary<int, QueryDocData>();
	}
}
