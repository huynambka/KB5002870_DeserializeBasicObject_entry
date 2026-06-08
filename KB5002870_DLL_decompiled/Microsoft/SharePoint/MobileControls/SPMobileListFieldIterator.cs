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
					return "MobileItemIterator";
				}
				return "MobileFolderIterator";
			}
			if (IsForm)
			{
				if (PageType == PAGETYPE.PAGE_DISPLAYFORM)
				{
					if (!flag)
					{
						return "MobileDisplayItemContents";
					}
					return "MobileDisplayFolderContents";
				}
				if (!flag)
				{
					return "MobileItemContents";
				}
				return "MobileFolderContents";
			}
			return base.TemplateName;
		}
	}
}
