using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200262C RID: 9772
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFolder : SPMobileComponent
	{
		// Token: 0x06017C2C RID: 97324 RVA: 0x00904320 File Offset: 0x00902520
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.MobileContext.CurrentFolder == null)
			{
				return;
			}
			this.Controls.Clear();
			Label label = new Label();
			label.Text = this.MobileContext.CurrentFolder.Name;
			label.BreakAfter = this.BreakAfter;
			this.Controls.Add(label);
		}
	}
}
