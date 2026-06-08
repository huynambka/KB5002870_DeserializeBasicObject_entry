using System;
using System.Security.Permissions;
using System.Web;
using System.Web.SessionState;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

[Obsolete("The SharePointHandlerFactory class is no longer supported and will be removed in a future release.")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SharePointHandlerFactory : IHttpHandlerFactory
{
	private PageHandlerFactoryWrapper pageFactory;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated)
	{
		IHttpHandler result = null;
		if (pageFactory == null)
		{
			pageFactory = new PageHandlerFactoryWrapper();
		}
		object handler = pageFactory.GetHandler(context, requestType, url, pathTranslated);
		if (handler != null && handler is IHttpHandler)
		{
			result = ((!(handler is IRequiresSessionState)) ? ((IHttpHandler)new SharePointHandlerReadOnlySessionState((IHttpHandler)handler)) : ((IHttpHandler)new SharePointHandlerRequiresSessionState((IHttpHandler)handler)));
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void ReleaseHandler(IHttpHandler handler)
	{
		if (pageFactory != null)
		{
			pageFactory.ReleaseHandler(handler);
		}
	}
}
