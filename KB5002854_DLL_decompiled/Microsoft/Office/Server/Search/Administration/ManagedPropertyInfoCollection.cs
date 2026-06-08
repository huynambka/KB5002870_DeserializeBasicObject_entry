using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ManagedPropertyInfoCollection : BaseInfoCollection<ManagedPropertyInfo>
{
	[DataMember]
	public int TotalCount { get; set; }

	public ManagedPropertyInfoCollection()
	{
	}

	public ManagedPropertyInfoCollection(IEnumerable<ManagedPropertyInfo> enumerable)
		: base(enumerable)
	{
		TotalCount = Count();
	}
}
