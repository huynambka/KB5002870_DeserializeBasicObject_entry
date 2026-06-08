using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePublishNavigation : SPMobilePostsSaveNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (List == null)
			{
				return false;
			}
			if (base.DisplayNavigation)
			{
				return AllowApprove(List);
			}
			return false;
		}
	}

	public override bool TrySaveItem()
	{
		if (List != null && List.EnableModeration)
		{
			string fieldName = "_ModerationStatus";
			ListItem[fieldName] = 0;
		}
		return base.TrySaveItem();
	}
}
