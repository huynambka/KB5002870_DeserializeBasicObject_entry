using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.DistributedCaching;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedCachedObjectsByTagsInRegion<T>
{
	internal string Identifier { get; set; }

	internal IEnumerable<KeyValuePair<string, T>> Results { get; set; }

	internal string Region { get; set; }

	internal SPDistributedCacheException Exception { get; set; }
}
