using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E6 RID: 9190
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PageModeIndicator : WebControl
	{
		// Token: 0x06016936 RID: 92470 RVA: 0x008A1A9C File Offset: 0x0089FC9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<b>" + SPHttpUtility.HtmlEncode(SPResource.GetString("PageModeVersion", new object[0])) + "</b>&#160;");
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
			if (currentWebPartManager != null && currentWebPartManager.Personalization.Scope == PersonalizationScope.User)
			{
				writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PageInPersonalMode", new object[0])));
				return;
			}
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PageInSharedMode", new object[0])));
		}
	}
}
