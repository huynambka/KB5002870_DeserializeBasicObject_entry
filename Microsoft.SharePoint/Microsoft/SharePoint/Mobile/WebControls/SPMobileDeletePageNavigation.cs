using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B9 RID: 9657
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDeletePageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17007120 RID: 28960
		// (get) Token: 0x06017928 RID: 96552 RVA: 0x008F8E38 File Offset: 0x008F7038
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "delete.aspx";
			}
		}

		// Token: 0x06017929 RID: 96553 RVA: 0x008F8E40 File Offset: 0x008F7040
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string urlWithListId = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(urlWithListId))
			{
				return SPMobileUtility.AppendListItemId(urlWithListId, this.ListItem, this.SharePointContext);
			}
			return base.GenerateUrl();
		}

		// Token: 0x17007121 RID: 28961
		// (get) Token: 0x0601792A RID: 96554 RVA: 0x008F8E80 File Offset: 0x008F7080
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowDelete(this.ListItem);
			}
		}
	}
}
