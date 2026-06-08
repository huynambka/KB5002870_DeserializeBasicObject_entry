using System;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FEF RID: 4079
	[Obsolete("The SharePointHandlerReadOnlySessionState class is no longer supported and will be removed in a future release.")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SharePointHandlerReadOnlySessionState : SharePointHandler, IReadOnlySessionState, IRequiresSessionState
	{
		// Token: 0x0600A5B3 RID: 42419 RVA: 0x00436221 File Offset: 0x00434421
		public SharePointHandlerReadOnlySessionState()
		{
		}

		// Token: 0x0600A5B4 RID: 42420 RVA: 0x00436229 File Offset: 0x00434429
		internal SharePointHandlerReadOnlySessionState(IHttpHandler pageHandler)
			: base(pageHandler)
		{
		}
	}
}
