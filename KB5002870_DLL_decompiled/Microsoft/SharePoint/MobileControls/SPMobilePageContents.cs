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
public sealed class SPMobilePageContents : SPMobileComponent
{
	public override string DefaultTemplateName => "MobileHomePageContents";

	public override string TemplateName
	{
		get
		{
			if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == DefaultTemplateName)
			{
				string templateName = null;
				if (IsView)
				{
					switch (SPMobileUtility.GetViewMode())
					{
					case SPMobilePageViewMode.Simple:
						templateName = "MobileSimpleViewContents";
						break;
					case SPMobilePageViewMode.Detail:
						templateName = "MobileViewContents";
						break;
					case SPMobilePageViewMode.Thumbnail:
						templateName = "MobileThumbnailViewContents";
						break;
					}
				}
				else if (!IsForm)
				{
					templateName = ((PageType == PAGETYPE.PAGE_DIALOGVIEW) ? "MobileErrorPageContents" : ((PageType != PAGETYPE.PAGE_EDITFORMDIALOG) ? DefaultTemplateName : "MobileDeletePageContents"));
				}
				else
				{
					switch (PageType)
					{
					case PAGETYPE.PAGE_DISPLAYFORM:
						templateName = "MobileDispFormContents";
						break;
					case PAGETYPE.PAGE_EDITFORM:
						templateName = "MobileEditFormContents";
						break;
					case PAGETYPE.PAGE_NEWFORM:
						templateName = "MobileNewFormContents";
						break;
					}
				}
				base.TemplateName = templateName;
			}
			return base.TemplateName;
		}
	}
}
