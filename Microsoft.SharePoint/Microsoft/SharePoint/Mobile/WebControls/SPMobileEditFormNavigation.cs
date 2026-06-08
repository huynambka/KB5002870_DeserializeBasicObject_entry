using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B6 RID: 9654
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileEditFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x0601791C RID: 96540 RVA: 0x008F8C65 File Offset: 0x008F6E65
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			return SPMobileUtility.GetEditFormUrl(this.View, this.Item, this.SharePointContext);
		}

		// Token: 0x1700711A RID: 28954
		// (get) Token: 0x0601791D RID: 96541 RVA: 0x008F8C7E File Offset: 0x008F6E7E
		protected override bool DisplayNavigation
		{
			get
			{
				return (!this.List.HasExternalDataSource || this.List.DataSource.SupportsUpdate) && this.AllowEdit(this.ListItem);
			}
		}

		// Token: 0x1700711B RID: 28955
		// (get) Token: 0x0601791E RID: 96542 RVA: 0x008F8CAD File Offset: 0x008F6EAD
		protected override string ContentTypeUrl
		{
			get
			{
				if (this.ListItem == null || this.ListItem.ContentType == null)
				{
					return base.ContentTypeUrl;
				}
				return this.ListItem.ContentType.MobileEditFormUrl;
			}
		}
	}
}
