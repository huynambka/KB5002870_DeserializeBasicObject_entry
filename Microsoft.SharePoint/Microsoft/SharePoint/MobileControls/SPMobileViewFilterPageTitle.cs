using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200262D RID: 9773
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileViewFilterPageTitle : SPMobileComponent
	{
		// Token: 0x06017C2E RID: 97326 RVA: 0x00904384 File Offset: 0x00902584
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.View == null)
			{
				return;
			}
			this.Controls.Clear();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string @string = SPResource.GetString("MobileViewFilterPageTitle", new object[0]);
			Label label = new Label
			{
				Text = string.Format(invariantCulture, @string, new object[] { this.View.Title }),
				BreakAfter = this.BreakAfter
			};
			this.Controls.Add(label);
		}
	}
}
