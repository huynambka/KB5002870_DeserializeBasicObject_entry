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
			MobileControl mobileControl = null;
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
				mobileControl = link;
			}
			else
			{
				Label label = new Label();
				label.Text = text;
				mobileControl = label;
			}
			mobileControl.BreakAfter = BreakAfter;
			Controls.Add(mobileControl);
		}
	}
}
