using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class QueryDataFeatures : QueryData
{
	internal List<QueryDocData> QDocData;

	internal QueryDataFeatures(QueryData qd)
		: base(qd)
	{
		QDocData = new List<QueryDocData>();
	}
}
