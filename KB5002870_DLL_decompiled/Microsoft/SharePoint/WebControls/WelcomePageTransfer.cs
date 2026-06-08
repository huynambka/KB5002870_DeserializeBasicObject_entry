using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WelcomePageTransfer : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs eventArgs)
	{
		base.OnInit(eventArgs);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null)
		{
			string welcomePage = contextWeb.RootFolder.WelcomePage;
			if (!string.IsNullOrEmpty(welcomePage) && welcomePage != "default.aspx")
			{
				SPUtility.Redirect(welcomePage, SPRedirectFlags.Default, Context);
			}
		}
	}
}
