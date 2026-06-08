using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCacheTagsRegionPair
{
	internal string Identifier { get; set; }

	internal IEnumerable<string> Tags { get; set; }

	internal string Region { get; set; }

	internal string AugmentedRegion { get; set; }

	internal SPDistributedCacheTagsRegionPair()
	{
	}

	internal SPDistributedCacheTagsRegionPair(string identifier, string newRegion, IEnumerable<string> newTags)
	{
		Identifier = identifier;
		Region = newRegion;
		Tags = newTags;
	}
}
