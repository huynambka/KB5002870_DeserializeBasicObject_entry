using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025CA RID: 9674
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWikiAllPagesNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017966 RID: 96614 RVA: 0x008F9D8F File Offset: 0x008F7F8F
		protected override string GenerateUrl()
		{
			return SPMobileUtility.GetViewUrl(this.ListItem.ParentList);
		}

		// Token: 0x17007136 RID: 28982
		// (get) Token: 0x06017967 RID: 96615 RVA: 0x008F9DA1 File Offset: 0x008F7FA1
		protected override bool DisplayNavigation
		{
			get
			{
				if (this.ListItem == null)
				{
					this.ListItem = this.TargetItem;
				}
				return this.AllowView(this.ListItem) && this.ListItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary;
			}
		}

		// Token: 0x17007137 RID: 28983
		// (get) Token: 0x06017968 RID: 96616 RVA: 0x008F9DDC File Offset: 0x008F7FDC
		private SPListItem TargetItem
		{
			get
			{
				WebPartMobileWebPage webPartMobileWebPage = this.Page as WebPartMobileWebPage;
				if (webPartMobileWebPage == null)
				{
					return null;
				}
				return webPartMobileWebPage.TargetItem;
			}
		}
	}
}
