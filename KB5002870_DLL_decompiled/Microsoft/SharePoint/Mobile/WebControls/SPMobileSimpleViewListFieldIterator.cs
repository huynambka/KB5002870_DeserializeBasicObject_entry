using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileSimpleViewListFieldIterator : SPMobileComponent
{
	public override string TemplateName
	{
		get
		{
			bool flag = IsFolderItem();
			if (IsView)
			{
				if (!flag)
				{
					return "Adv_MobileSimpleViewItemIterator";
				}
				return "Adv_MobileSimpleViewFolderIterator";
			}
			return base.TemplateName;
		}
	}
}
