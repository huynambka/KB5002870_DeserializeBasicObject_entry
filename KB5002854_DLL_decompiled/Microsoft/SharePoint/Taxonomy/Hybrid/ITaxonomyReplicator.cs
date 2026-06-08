using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal interface ITaxonomyReplicator
{
	HybridTaxonomyStatus Replicate(bool isIncremental, bool fullProperties, HashSet<Guid> targetGroupIds, DateTime lastReplicationTime, out DateTime lastChangedItemTime);
}
