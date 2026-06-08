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
public class SPMobileGroupBoardEventListSaveNavigation : SPMobileSaveNavigation
{
	public override string RedirectUrl
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string text = GroupBoardMobileUtility.AppendDate(base.RedirectUrl, GroupBoardMobileUtility.GetCurrentDate());
			if (!SPUtility.IsAnonymousAccess)
			{
				int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
			}
			return text;
		}
	}

	public override bool TrySaveItem()
	{
		if (List.BaseTemplate == SPListTemplateType.Events && PageType == PAGETYPE.PAGE_NEWFORM && List.ContentTypesEnabled && List.ContentTypes.Count > 0)
		{
			ListItem["ContentTypeId"] = List.ContentTypes[0].Id;
		}
		return base.TrySaveItem();
	}
}
