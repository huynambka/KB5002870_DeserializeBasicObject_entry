using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientCallableType(Name = "CollaborationMailboxResponse", ServerTypeId = "{53CC7746-0596-478C-AE12-D5B1ED5DA52E}", ValueObject = true)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CollaborationMailboxResponse
{
	[ClientCallable]
	public string Url { get; set; }

	[ClientCallable]
	public string AlternateUrl { get; set; }

	[ClientCallable]
	public string CorrelationId { get; set; }

	[ClientCallable]
	public int ErrorCode { get; set; }

	[ClientCallable]
	public CollaborationMailboxStatus Status { get; set; }
}
