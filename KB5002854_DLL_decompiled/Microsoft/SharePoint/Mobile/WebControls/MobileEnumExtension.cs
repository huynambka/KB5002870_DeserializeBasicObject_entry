using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MobileEnumExtension
{
	public static bool FValidate(this FCCAction status)
	{
		switch (status)
		{
		case FCCAction.NotRunYet:
		case FCCAction.ByPass:
		case FCCAction.PushFCCJavaScript:
		case FCCAction.RedirectDirectly:
			return true;
		default:
			return false;
		}
	}
}
