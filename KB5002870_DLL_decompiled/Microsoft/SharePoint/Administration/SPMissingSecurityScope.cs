using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMissingSecurityScope
{
	public Guid SiteId { get; internal set; }

	public Guid ScopeId { get; internal set; }

	public string ScopeUrl { get; internal set; }

	public bool InRecycleBin { get; internal set; }

	internal SPMissingSecurityScope(Guid siteId, Guid scopeId, string scopeUrl, bool inRecycleBin)
	{
		SiteId = siteId;
		ScopeId = scopeId;
		ScopeUrl = scopeUrl;
		InRecycleBin = inRecycleBin;
	}
}
