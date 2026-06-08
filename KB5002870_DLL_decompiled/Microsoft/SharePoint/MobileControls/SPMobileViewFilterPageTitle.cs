using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileViewFilterPageTitle : SPMobileComponent
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (View != null)
		{
			Controls.Clear();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string format = SPResource.GetString("MobileViewFilterPageTitle");
			Label label = new Label();
			label.Text = string.Format(invariantCulture, format, new object[1] { View.Title });
			label.BreakAfter = BreakAfter;
			Label child = label;
			Controls.Add(child);
		}
	}
}
