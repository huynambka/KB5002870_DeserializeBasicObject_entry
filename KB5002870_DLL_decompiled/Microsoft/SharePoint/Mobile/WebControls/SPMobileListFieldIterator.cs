using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListFieldIterator : SPMobileComponent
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
					return "Adv_MobileItemIterator";
				}
				return "Adv_MobileFolderIterator";
			}
			if (IsForm)
			{
				if (PageType == PAGETYPE.PAGE_DISPLAYFORM)
				{
					if (!flag)
					{
						return "Adv_MobileDisplayItemContents";
					}
					return "Adv_MobileDisplayFolderContents";
				}
				if (!flag)
				{
					return "Adv_MobileItemContents";
				}
				return "Adv_MobileFolderContents";
			}
			return base.TemplateName;
		}
	}
}
