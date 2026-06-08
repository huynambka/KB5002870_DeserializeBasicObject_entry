using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCorruptedDocument
{
	public Guid SiteId { get; internal set; }

	public Guid DocId { get; internal set; }

	public int ErrorCode { get; internal set; }
}
