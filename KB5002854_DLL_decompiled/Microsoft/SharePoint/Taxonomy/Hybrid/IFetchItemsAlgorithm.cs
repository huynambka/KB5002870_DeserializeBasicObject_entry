using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client.Taxonomy;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal interface IFetchItemsAlgorithm
{
	TermStore RemoteTermStore { set; }

	HashSet<Guid> SpecialGroupIds { set; }

	HashSet<Guid> SpecialTermSetIds { set; }

	HashSet<Guid> TargetGroupIds { set; }

	RemoteDataPack FetchTaxonomyItems(DateTime lastReplicationTime, bool fullProperties);
}
