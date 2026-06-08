using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025AD RID: 9645
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePageNavigation : SPMobileComponent
	{
		// Token: 0x17007106 RID: 28934
		// (get) Token: 0x060178EF RID: 96495 RVA: 0x008F8592 File Offset: 0x008F6792
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileHomePageNavigation";
			}
		}

		// Token: 0x17007107 RID: 28935
		// (get) Token: 0x060178F0 RID: 96496 RVA: 0x008F859C File Offset: 0x008F679C
		public override string TemplateName
		{
			get
			{
				if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == this.DefaultTemplateName)
				{
					string text;
					switch (this.PageType)
					{
					case PAGETYPE.PAGE_DEFAULTVIEW:
					{
						string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absolutePath);
						if (fileNameWithoutExtension.Equals("mblwikia", StringComparison.OrdinalIgnoreCase) || fileNameWithoutExtension.Equals("mblwpa", StringComparison.OrdinalIgnoreCase))
						{
							text = "Adv_WikiMobileSummaryViewNavigation";
							goto IL_00ED;
						}
						text = this.DefaultTemplateName;
						goto IL_00ED;
					}
					case PAGETYPE.PAGE_DIALOGVIEW:
						text = "Adv_MobileErrorPageNavigation";
						goto IL_00ED;
					case PAGETYPE.PAGE_VIEW:
						text = "Adv_MobileViewNavigation";
						if (this.MobileContext.IsInSubFolder)
						{
							text += "WithFolder";
							goto IL_00ED;
						}
						goto IL_00ED;
					case PAGETYPE.PAGE_DISPLAYFORM:
						text = "Adv_MobileDispFormNavigation";
						goto IL_00ED;
					case PAGETYPE.PAGE_EDITFORM:
						text = "Adv_MobileEditFormNavigation";
						goto IL_00ED;
					case PAGETYPE.PAGE_EDITFORMDIALOG:
						text = "Adv_MobileDeleteNavigation";
						goto IL_00ED;
					case PAGETYPE.PAGE_NEWFORM:
						text = "Adv_MobileNewFormNavigation";
						goto IL_00ED;
					}
					text = this.DefaultTemplateName;
					IL_00ED:
					base.TemplateName = text;
				}
				return base.TemplateName;
			}
		}
	}
}
