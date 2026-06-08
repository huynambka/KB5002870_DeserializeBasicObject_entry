using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OverrideInfoCollection : BaseInfoCollection<OverrideInfo>
{
	public OverrideInfoCollection()
	{
	}

	public OverrideInfoCollection(IEnumerable<OverrideInfo> enumerable)
		: base(enumerable)
	{
	}
}
