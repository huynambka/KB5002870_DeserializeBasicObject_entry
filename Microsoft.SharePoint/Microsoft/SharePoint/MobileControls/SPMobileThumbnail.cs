using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A6 RID: 9894
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileThumbnail : SPMobileComponent
	{
		// Token: 0x06017E44 RID: 97860 RVA: 0x0090AEF0 File Offset: 0x009090F0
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
