using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026AB RID: 9899
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWikiAllPagesNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017E5A RID: 97882 RVA: 0x0090B270 File Offset: 0x00909470
		protected override string GenerateUrl()
		{
			return SPMobileUtility.GetViewUrl(this.ListItem.ParentList);
		}

		// Token: 0x1700737C RID: 29564
		// (get) Token: 0x06017E5B RID: 97883 RVA: 0x0090B282 File Offset: 0x00909482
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

		// Token: 0x1700737D RID: 29565
		// (get) Token: 0x06017E5C RID: 97884 RVA: 0x0090B2BC File Offset: 0x009094BC
		private SPListItem TargetItem
		{
			get
			{
				WebPartMobilePage webPartMobilePage = base.MobilePage as WebPartMobilePage;
				if (webPartMobilePage == null)
				{
					return null;
				}
				return webPartMobilePage.TargetItem;
			}
		}
	}
}
