using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileAttendeesSpecificField : SPMobileUserField
{
	protected override Control CreateControlForNew()
	{
		LabelControl.Text = Web.CurrentUser.Name;
		return LabelControl;
	}

	protected override Control CreateControlForEdit()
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
