using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025AB RID: 9643
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePageTitle : SPMobileComponent
	{
		// Token: 0x17007102 RID: 28930
		// (get) Token: 0x060178E8 RID: 96488 RVA: 0x008F83A7 File Offset: 0x008F65A7
		public override string DefaultTemplateName
		{
			get
			{
				return "Adv_MobileHomePageTitle";
			}
		}

		// Token: 0x17007103 RID: 28931
		// (get) Token: 0x060178E9 RID: 96489 RVA: 0x008F83B0 File Offset: 0x008F65B0
		public override string TemplateName
		{
			get
			{
				if (string.IsNullOrEmpty(base.TemplateName) || base.TemplateName == this.DefaultTemplateName)
				{
					string text;
					switch (this.PageType)
					{
					case PAGETYPE.PAGE_DIALOGVIEW:
						text = "Adv_MobileErrorPageTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_VIEW:
						text = "Adv_MobileViewTitle";
						if (this.MobileContext.IsInSubFolder)
						{
							text += "WithFolder";
							goto IL_00A2;
						}
						goto IL_00A2;
					case PAGETYPE.PAGE_DISPLAYFORM:
						text = "Adv_MobileDispFormTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORM:
						text = "Adv_MobileEditFormTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORMDIALOG:
						text = "Adv_MobileDeletePageTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_NEWFORM:
						text = "Adv_MobileNewFormTitle";
						goto IL_00A2;
					}
					text = this.DefaultTemplateName;
					IL_00A2:
					base.TemplateName = text;
				}
				return base.TemplateName;
			}
		}
	}
}
