using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("fd06c776-633c-408b-93c9-fe8fdd193970")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageServiceProxy : SPServiceProxy
{
	public SPUsageServiceProxy()
	{
	}

	internal SPUsageServiceProxy(SPFarm farm)
		: base(SPConstants.DefaultLocalObjectName, farm)
	{
	}

	internal SPUsageServiceProxy(string name, SPFarm farm)
		: this(farm)
	{
	}
}
