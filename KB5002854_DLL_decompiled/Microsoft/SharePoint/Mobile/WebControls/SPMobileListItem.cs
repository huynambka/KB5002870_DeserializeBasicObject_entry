using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListItem : SPMobileComponent
{
	protected override string TextLengthLimitKey => "mobile_itemtitlelimit";

	internal string ItemTitle
	{
		get
		{
			if (ListItem != null)
			{
				return ListItem.DisplayName;
			}
			return string.Empty;
		}
	}

	protected override bool IsEllipsisRenderingText => true;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		string text = ItemTitle;
		if (NeedEllipsisRendering)
		{
			text = SPMobileUtility.GetEllipsisString(text, TextLengthLimit);
		}
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(text);
		Controls.Add(label);
	}
}
