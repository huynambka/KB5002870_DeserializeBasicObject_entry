using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FF3 RID: 4083
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IVaryByCustomHandler
	{
		// Token: 0x0600A5D1 RID: 42449
		string GetVaryByCustomString(HttpApplication app, HttpContext context, string custom);
	}
}
