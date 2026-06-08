using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class PartitionAccess
{
	internal DataAccessManager DataAccessManager { get; private set; }

	internal Guid TermStoreId { get; set; }

	internal List<Guid> TermSetIds { get; private set; }

	internal Dictionary<int, SharedGroup> Groups { get; private set; }

	internal Guid PartitionId { get; private set; }

	internal TaxonomyProxyAccess TaxonomyProxyAccess { get; private set; }

	internal string SerializedTermSetData { get; set; }

	internal MetadataWebServiceApplicationProxy Proxy { get; private set; }

	internal DateTime LastModifiedTime { get; set; }

	internal string SerializedTermStore { get; set; }

	internal PartitionAccess(MetadataWebServiceApplicationProxy proxy, Guid partitionId)
	{
		DataAccessManager = new DataAccessManager(proxy, partitionId);
		TermSetIds = new List<Guid>();
		Groups = new Dictionary<int, SharedGroup>();
		PartitionId = partitionId;
		TaxonomyProxyAccess = new TaxonomyProxyAccess(proxy);
		Proxy = proxy;
	}
}
