using System;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FEE RID: 4078
	[Obsolete("The SharePointHandlerRequiresSessionState class is no longer supported and will be removed in a future release.")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SharePointHandlerRequiresSessionState : SharePointHandler, IRequiresSessionState
	{
		// Token: 0x0600A5B1 RID: 42417 RVA: 0x00436210 File Offset: 0x00434410
		public SharePointHandlerRequiresSessionState()
		{
		}

		// Token: 0x0600A5B2 RID: 42418 RVA: 0x00436218 File Offset: 0x00434418
		internal SharePointHandlerRequiresSessionState(IHttpHandler pageHandler)
			: base(pageHandler)
		{
		}
	}
}
