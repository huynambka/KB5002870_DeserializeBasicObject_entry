using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002658 RID: 9816
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePageContents : SPMobileComponent
	{
		// Token: 0x170072C3 RID: 29379
		// (get) Token: 0x06017CCB RID: 97483 RVA: 0x0090662C File Offset: 0x0090482C
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileHomePageContents";
			}
		}

		// Token: 0x170072C4 RID: 29380
		// (get) Token: 0x06017CCC RID: 97484 RVA: 0x00906634 File Offset: 0x00904834
		public override string TemplateName
		{
			get
			{
				if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == this.DefaultTemplateName)
				{
					string text = null;
					if (this.IsView)
					{
						switch (SPMobileUtility.GetViewMode())
						{
						case SPMobilePageViewMode.Simple:
							text = "MobileSimpleViewContents";
							break;
						case SPMobilePageViewMode.Detail:
							text = "MobileViewContents";
							break;
						case SPMobilePageViewMode.Thumbnail:
							text = "MobileThumbnailViewContents";
							break;
						}
					}
					else if (this.IsForm)
					{
						switch (this.PageType)
						{
						case PAGETYPE.PAGE_DISPLAYFORM:
							text = "MobileDispFormContents";
							break;
						case PAGETYPE.PAGE_EDITFORM:
							text = "MobileEditFormContents";
							break;
						case PAGETYPE.PAGE_NEWFORM:
							text = "MobileNewFormContents";
							break;
						}
					}
					else if (this.PageType == PAGETYPE.PAGE_DIALOGVIEW)
					{
						text = "MobileErrorPageContents";
					}
					else if (this.PageType == PAGETYPE.PAGE_EDITFORMDIALOG)
					{
						text = "MobileDeletePageContents";
					}
					else
					{
						text = this.DefaultTemplateName;
					}
					base.TemplateName = text;
				}
				return base.TemplateName;
			}
		}
	}
}
