using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F9 RID: 13561
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListRecurrenceIcon : SPMobileComponent
	{
		// Token: 0x0601F9AB RID: 129451 RVA: 0x00AF7A57 File Offset: 0x00AF5C57
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.DataBind();
		}

		// Token: 0x0601F9AC RID: 129452 RVA: 0x00AF7A68 File Offset: 0x00AF5C68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (SPMobileUtility.GetBooleanFieldValue(this.Item, "fRecurrence"))
			{
				this.Controls.Add(new Image
				{
					ImageUrl = SPMobileUtility.ItemMobileRecurrentIcon,
					BreakAfter = false
				});
				return;
			}
			if (SPMobileUtility.GetBooleanFieldValue(this.Item, "fRecurrenceException"))
			{
				this.Controls.Add(new Image
				{
					ImageUrl = SPMobileUtility.ItemMobileRecurrentExceptionIcon,
					BreakAfter = false
				});
			}
		}
	}
}
