using System;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

[Obsolete("The SharePointHandlerRequiresSessionState class is no longer supported and will be removed in a future release.")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharePointHandlerRequiresSessionState : SharePointHandler, IRequiresSessionState
{
	public SharePointHandlerRequiresSessionState()
	{
	}

	internal SharePointHandlerRequiresSessionState(IHttpHandler pageHandler)
		: base(pageHandler)
	{
	}
}
