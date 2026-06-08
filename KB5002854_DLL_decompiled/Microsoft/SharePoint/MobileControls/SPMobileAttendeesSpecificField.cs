using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileAttendeesSpecificField : SPMobileUserField
{
	protected override MobileControl CreateControlForNew()
	{
		LabelControl.Text = SPMobileUtility.GetEllipsisString(Web.CurrentUser.Name, base.OptionTextLengthLimit);
		return LabelControl;
	}

	protected override MobileControl CreateControlForEdit()
	{
		return CreateControlForDisplay();
	}

	public override bool TrySaveFieldValue()
	{
		if (PageType != PAGETYPE.PAGE_NEWFORM || ListItem == null || SPUtility.IsAnonymousAccess)
		{
			return false;
		}
		ListItem[InternalName] = GroupBoardMobileUtility.GetCurrentUserId();
		return true;
	}

	protected override BaseValidator[] CreateValidators()
	{
		return null;
	}
}
