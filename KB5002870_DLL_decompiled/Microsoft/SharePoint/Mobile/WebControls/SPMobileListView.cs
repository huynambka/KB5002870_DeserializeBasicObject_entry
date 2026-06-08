using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListView : SPMobileComponent
{
	protected override string TextLengthLimitKey => "mobile_viewtitlelimit";

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			string title = View.Title;
			return !string.IsNullOrEmpty(title) && TextLengthLimit > 0 && title.Length > TextLengthLimit;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (List != null && View != null)
		{
			Controls.Clear();
			Control control = null;
			string text = View.Title;
			if (NeedEllipsisRendering)
			{
				text = GetEllipsisString(View.Title);
			}
			if (Linkable)
			{
				Link link = new Link();
				link.Text = text;
				link.NavigateUrl = SPMobileUtility.GetViewUrl(List, View);
				control = link;
			}
			else
			{
				System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
				label.Text = text;
				control = label;
			}
			Controls.Add(control);
		}
	}
}
