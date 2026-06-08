using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal interface ISearchAppFeatureSource
{
	bool Verbose { set; }

	void Init(ISearchServiceApplication searchApplication, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear);

	QueryDataFeatures ComputeFeatures(QueryDataRaw qdr);

	void Reset(QueryDataRaw qdr);

	CoffinLiteData GetReducedCoffinData(CoffinLiteData completeCoffinData);
}
