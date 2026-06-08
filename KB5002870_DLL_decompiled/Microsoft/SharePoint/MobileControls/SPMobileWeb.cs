using System;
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
public sealed class SPMobileWeb : SPMobileComponent
{
	protected override string TextLengthLimitKey => "mobile_webtitlelimit";

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			string title = Web.Title;
			return !string.IsNullOrEmpty(title) && TextLengthLimit > 0 && title.Length > TextLengthLimit;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Web != null)
		{
			Controls.Clear();
			Label label = new Label();
			label.Text = Web.Title;
			if (NeedEllipsisRendering)
			{
				label.Text = GetEllipsisString(Web.Title);
			}
			label.BreakAfter = BreakAfter;
			Controls.Add(label);
		}
	}
}
