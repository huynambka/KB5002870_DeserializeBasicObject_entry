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
public sealed class SPMobilePageTitle : SPMobileComponent
{
	public override string DefaultTemplateName => "MobileHomePageTitle";

	public override string TemplateName
	{
		get
		{
			if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == DefaultTemplateName)
			{
				string text = null;
				switch (PageType)
				{
				case PAGETYPE.PAGE_DIALOGVIEW:
					text = "MobileErrorPageTitle";
					break;
				case PAGETYPE.PAGE_VIEW:
					text = "MobileViewTitle";
					if (MobileContext.IsInSubFolder)
					{
						text += "WithFolder";
					}
					break;
				case PAGETYPE.PAGE_NEWFORM:
					text = "MobileNewFormTitle";
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text = "MobileEditFormTitle";
					break;
				case PAGETYPE.PAGE_EDITFORMDIALOG:
					text = "MobileDeletePageTitle";
					break;
				case PAGETYPE.PAGE_DISPLAYFORM:
					text = "MobileDispFormTitle";
					break;
				default:
					text = DefaultTemplateName;
					break;
				}
				base.TemplateName = text;
			}
			return base.TemplateName;
		}
	}
}
