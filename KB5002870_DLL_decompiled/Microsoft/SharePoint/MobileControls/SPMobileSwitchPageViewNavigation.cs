using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileSwitchPageViewNavigation : SPMobileListViewNavigation
{
	private SPMobilePageViewMode m_viewMode;

	public SPMobilePageViewMode ViewMode
	{
		get
		{
			return m_viewMode;
		}
		set
		{
			m_viewMode = value;
		}
	}

	public override string Text
	{
		get
		{
			if (ViewMode == SPMobilePageViewMode.Detail)
			{
				return SPResource.GetString("MobileDetailViewNavigationText");
			}
			if (ViewMode == SPMobilePageViewMode.Thumbnail)
			{
				return SPResource.GetString("MobileThumbnailViewNavigationText");
			}
			return SPResource.GetString("MobileSimpleViewNavigationText");
		}
	}

	protected override bool DisplayNavigation => ViewMode != SPMobileUtility.GetViewMode();

	protected override string GenerateUrl()
	{
		string text = base.GenerateUrl();
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (ViewMode != SPMobilePageViewMode.Simple)
		{
			text = SPMobileUtility.AppendViewModeQueryString(text, ViewMode);
		}
		return text;
	}
}
