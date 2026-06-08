using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB4 RID: 12212
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartMobileWebPagePanel : Panel
	{
		// Token: 0x0601D92D RID: 121133 RVA: 0x00A3078F File Offset: 0x00A2E98F
		public WebPartMobileWebPagePanel()
		{
			this.ID = WebPartMobileUtility.WebPartMobileContentPanelId;
			this.CssClass = "mb-page-content";
		}
	}
}
