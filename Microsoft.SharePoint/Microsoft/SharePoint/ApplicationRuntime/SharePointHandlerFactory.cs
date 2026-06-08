using System;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FF1 RID: 4081
	[Obsolete("The SharePointHandlerFactory class is no longer supported and will be removed in a future release.")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SharePointHandlerFactory : IHttpHandlerFactory
	{
		// Token: 0x0600A5B6 RID: 42422 RVA: 0x0043623C File Offset: 0x0043443C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated)
		{
			IHttpHandler httpHandler = null;
			if (this.pageFactory == null)
			{
				this.pageFactory = new PageHandlerFactoryWrapper();
			}
			object handler = this.pageFactory.GetHandler(context, requestType, url, pathTranslated);
			if (handler != null && handler is IHttpHandler)
			{
				if (handler is IRequiresSessionState)
				{
					httpHandler = new SharePointHandlerRequiresSessionState((IHttpHandler)handler);
				}
				else
				{
					httpHandler = new SharePointHandlerReadOnlySessionState((IHttpHandler)handler);
				}
			}
			return httpHandler;
		}

		// Token: 0x0600A5B7 RID: 42423 RVA: 0x0043629D File Offset: 0x0043449D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void ReleaseHandler(IHttpHandler handler)
		{
			if (this.pageFactory != null)
			{
				this.pageFactory.ReleaseHandler(handler);
			}
		}

		// Token: 0x04005F9B RID: 24475
		private PageHandlerFactoryWrapper pageFactory;
	}
}
