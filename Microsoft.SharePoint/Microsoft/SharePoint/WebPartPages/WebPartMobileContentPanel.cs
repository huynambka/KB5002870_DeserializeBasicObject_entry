using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB3 RID: 12211
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartMobileContentPanel : Panel
	{
		// Token: 0x0601D92C RID: 121132 RVA: 0x00A30775 File Offset: 0x00A2E975
		public WebPartMobileContentPanel()
		{
			this.ID = WebPartMobileUtility.WebPartMobileContentPanelId;
			this.Paginate = true;
		}
	}
}
