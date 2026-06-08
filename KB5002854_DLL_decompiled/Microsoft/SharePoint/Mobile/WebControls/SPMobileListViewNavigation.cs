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
public class SPMobileListViewNavigation : SPMobileLinkNavigation
{
	public override string Text
	{
		get
		{
			if (!string.IsNullOrEmpty(base.Text))
			{
				return base.Text;
			}
			string text = ((List != null) ? List.Title : string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (AppendWebTitleToText && Web != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNavigationTextWithWebTitle");
				string ellipsisString = SPMobileUtility.GetEllipsisString(Web.Title, base.WebTitleLimit);
				return string.Format(invariantCulture, format, new object[2] { text, ellipsisString });
			}
			return text;
		}
		set
		{
			base.Text = value;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (List.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
			{
				return null != View;
			}
			return false;
		}
	}

	protected override string GenerateUrl()
	{
		string viewUrl = SPMobileUtility.GetViewUrl(List, View, SharePointContext, MobileContext.CurrentFolder);
		if (string.IsNullOrEmpty(viewUrl))
		{
			return string.Empty;
		}
		return viewUrl;
	}
}
