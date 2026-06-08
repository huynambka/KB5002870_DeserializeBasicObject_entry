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
public sealed class SPMobileCommentsDeletePageNavigation : SPMobileDeletePageNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			int num = -1;
			string value = ListItem["Author"] as string;
			SPField fieldByInternalName = ListItem.Fields.GetFieldByInternalName("Author", bThrowException: false);
			if (fieldByInternalName.GetFieldValue(value) is SPFieldLookupValue sPFieldLookupValue)
			{
				num = sPFieldLookupValue.LookupId;
			}
			if (List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
			{
				if (!List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) && (List.WriteSecurity != 2 || num != Web.CurrentUser.ID))
				{
					return List.WriteSecurity != 2;
				}
				return true;
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override string GenerateUrl()
	{
		string text = base.GenerateUrl();
		if (!string.IsNullOrEmpty(text))
		{
			return MoblogUtility.AppendPostId(text);
		}
		return string.Empty;
	}
}
