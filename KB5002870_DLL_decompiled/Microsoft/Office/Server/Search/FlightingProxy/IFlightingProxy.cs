using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.FlightingProxy;

[Guid("0FF1CE16-0186-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IFlightingProxy
{
	ulong IsAzurePluginEnabled(Guid tenantID, out bool isEnabled);

	ulong IsPeopleDeletesFromWebServiceEnabled(Guid tenantID, out bool isEnabled);

	ulong IsSpAclHeaderEnabled(Guid tenantID, out bool isEnabled);

	ulong IsCrawlWCSReadyEnabled(Guid tenantID, out bool isEnabled);
}
