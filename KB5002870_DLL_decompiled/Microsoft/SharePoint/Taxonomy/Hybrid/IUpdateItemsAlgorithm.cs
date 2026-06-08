using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal interface IUpdateItemsAlgorithm
{
	TermStore TermStore { set; }

	HashSet<Guid> TargetGroupIds { set; }

	HybridTaxonomyStatus UpdateTaxonomyItems(RemoteDataPack remoteDataPack, UserPrincipalNameMapper userPrincipalNameMapper, bool isFullProperties, bool isFirstUpdate);
}
