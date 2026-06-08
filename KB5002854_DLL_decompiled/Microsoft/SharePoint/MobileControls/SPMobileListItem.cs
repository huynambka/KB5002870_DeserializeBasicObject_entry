using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
		label.Text = text;
		label.BreakAfter = BreakAfter;
		Controls.Add(label);
	}
}
