using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardEventListNewFormNavigation : SPMobileNewFormNavigation
{
	protected override string PageFileName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "newsr.aspx";
		}
	}

	public override string Text
	{
		get
		{
			if (List.EnablePeopleSelector)
			{
				return SPResource.GetString("MobileNewPersonalScheduleText");
			}
			if (List.BaseTemplate != SPListTemplateType.Events && View.Type.ToUpper(CultureInfo.InvariantCulture) == "CALENDAR")
			{
				return SPResource.GetString("MobileNewItemText");
			}
			return SPResource.GetString("MobileNewScheduleText");
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (SPUtility.IsAnonymousAccess)
			{
				return false;
			}
			return GroupBoardMobileUtility.GetCurrentUserId() == GroupBoardUtility.LogonUser.ID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string text = SPMobileUtility.GetUrlWithListId(PageFileName, List);
		if (!string.IsNullOrEmpty(text))
		{
			if (View != null)
			{
				text = SPMobileUtility.AppendViewQueryString(text, View.ID);
			}
			DateTime currentDate = GroupBoardMobileUtility.GetCurrentDate();
			text = GroupBoardUtility.AppendListItemId(text, ListItem);
			text = GroupBoardMobileUtility.AppendDate(text, currentDate);
			int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
		}
		return base.GenerateUrl();
	}
}
