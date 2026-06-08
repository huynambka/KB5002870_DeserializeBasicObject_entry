using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("1DD210CC-EE2B-4afc-A7E4-FE0583FBCBA2")]
[Obsolete("AnalyticsServiceInstance is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AnalyticsServiceInstance : SPServiceInstance
{
	[Obsolete("The constructor is reserved for usage by the configdb infrastructure alone", false)]
	public AnalyticsServiceInstance()
	{
	}

	[Obsolete("The constructor is reserved for usage by the configdb infrastructure alone", false)]
	public AnalyticsServiceInstance(string name, SPServer server, SPService service)
		: base(name, server, service)
	{
	}
}
