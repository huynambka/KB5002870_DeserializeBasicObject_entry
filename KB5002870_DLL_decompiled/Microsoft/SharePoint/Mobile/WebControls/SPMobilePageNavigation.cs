using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePageNavigation : SPMobileComponent
{
	public override string DefaultTemplateName => "Adv_MobileHomePageNavigation";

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
					text = "Adv_MobileErrorPageNavigation";
					break;
				case PAGETYPE.PAGE_VIEW:
					text = "Adv_MobileViewNavigation";
					if (MobileContext.IsInSubFolder)
					{
						text += "WithFolder";
					}
					break;
				case PAGETYPE.PAGE_NEWFORM:
					text = "Adv_MobileNewFormNavigation";
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text = "Adv_MobileEditFormNavigation";
					break;
				case PAGETYPE.PAGE_EDITFORMDIALOG:
					text = "Adv_MobileDeleteNavigation";
					break;
				case PAGETYPE.PAGE_DISPLAYFORM:
					text = "Adv_MobileDispFormNavigation";
					break;
				case PAGETYPE.PAGE_DEFAULTVIEW:
				{
					string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absolutePath);
					text = ((!fileNameWithoutExtension.Equals("mblwikia", StringComparison.OrdinalIgnoreCase) && !fileNameWithoutExtension.Equals("mblwpa", StringComparison.OrdinalIgnoreCase)) ? DefaultTemplateName : "Adv_WikiMobileSummaryViewNavigation");
					break;
				}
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
