using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignSitePage : DesignPage
{
	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.Navigation.NavigateFirst();
	}
}
