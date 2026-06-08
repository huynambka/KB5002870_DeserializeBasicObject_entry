using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPOrphanWeb
{
	public Guid SiteId { get; internal set; }

	public Guid WebId { get; internal set; }

	public bool Fixed { get; internal set; }
}
