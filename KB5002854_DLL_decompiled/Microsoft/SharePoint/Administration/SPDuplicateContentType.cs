using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDuplicateContentType
{
	public Guid SiteId { get; internal set; }

	public int Class { get; internal set; }

	public SPContentTypeId ContentTypeId { get; internal set; }

	public bool Fixed { get; internal set; }

	internal string Scope { get; set; }

	internal string Key => Class + " - " + ContentTypeId.ToString() + " - " + Scope;
}
