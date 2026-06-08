using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDetailViewNavigationText");
			}
			if (ViewMode == SPMobilePageViewMode.Thumbnail)
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileThumbnailViewNavigationText");
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "MobileSimpleViewNavigationText");
		}
	}

	protected override bool DisplayNavigation => ViewMode != (SPMobilePageViewMode)SPMobileUtility.GetViewMode();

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
		int urlKeyValueAsInt = SPMobileUtility.GetUrlKeyValueAsInt(Context, "PageFirstRow");
		if (urlKeyValueAsInt > 0)
		{
			text = SPMobileUtility.AppendQueryString(text, "PageFirstRow", urlKeyValueAsInt.ToString(CultureInfo.CurrentCulture));
		}
		return text;
	}
}
