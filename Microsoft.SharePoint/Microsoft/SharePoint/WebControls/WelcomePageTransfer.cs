using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200224D RID: 8781
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WelcomePageTransfer : SPControl
	{
		// Token: 0x0601582C RID: 88108 RVA: 0x00843298 File Offset: 0x00841498
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
		}

		// Token: 0x0601582D RID: 88109 RVA: 0x0084329C File Offset: 0x0084149C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs eventArgs)
		{
			base.OnInit(eventArgs);
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb == null)
			{
				return;
			}
			string welcomePage = contextWeb.RootFolder.WelcomePage;
			if (!string.IsNullOrEmpty(welcomePage) && welcomePage != "default.aspx")
			{
				SPUtility.Redirect(welcomePage, SPRedirectFlags.Default, this.Context);
			}
		}
	}
}
