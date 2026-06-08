using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002584 RID: 9604
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFolder : SPMobileComponent
	{
		// Token: 0x06017823 RID: 96291 RVA: 0x008F4B88 File Offset: 0x008F2D88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.MobileContext.CurrentFolder == null)
			{
				return;
			}
			this.Controls.Clear();
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(this.MobileContext.CurrentFolder.Name);
			this.Controls.Add(label);
		}
	}
}
