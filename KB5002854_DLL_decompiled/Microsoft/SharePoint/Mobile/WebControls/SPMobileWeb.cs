using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
