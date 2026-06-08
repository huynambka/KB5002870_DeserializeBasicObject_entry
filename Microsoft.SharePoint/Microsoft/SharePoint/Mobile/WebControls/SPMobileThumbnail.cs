using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C9 RID: 9673
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileThumbnail : SPMobileComponent
	{
		// Token: 0x06017964 RID: 96612 RVA: 0x008F9D2C File Offset: 0x008F7F2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.IsFileItem())
			{
				this.Controls.Clear();
				Image image = new Image
				{
					AlternateText = this.ListItem.File.Name,
					ImageUrl = SPMobileUtility.GetThumbnailUrl(this.ListItem)
				};
				this.Controls.Add(image);
			}
		}
	}
}
