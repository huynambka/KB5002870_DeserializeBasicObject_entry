using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePageTitle : SPMobileComponent
{
	public override string DefaultTemplateName => "Adv_MobileHomePageTitle";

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
					text = "Adv_MobileErrorPageTitle";
					break;
				case PAGETYPE.PAGE_VIEW:
					text = "Adv_MobileViewTitle";
					if (MobileContext.IsInSubFolder)
					{
						text += "WithFolder";
					}
					break;
				case PAGETYPE.PAGE_NEWFORM:
					text = "Adv_MobileNewFormTitle";
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text = "Adv_MobileEditFormTitle";
					break;
				case PAGETYPE.PAGE_EDITFORMDIALOG:
					text = "Adv_MobileDeletePageTitle";
					break;
				case PAGETYPE.PAGE_DISPLAYFORM:
					text = "Adv_MobileDispFormTitle";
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
