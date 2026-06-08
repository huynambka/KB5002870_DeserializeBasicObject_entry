using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D2E RID: 3374
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public interface IDesignTimeHtmlProvider
	{
		// Token: 0x06008FC8 RID: 36808
		string GetDesignTimeHtml();
	}
}
