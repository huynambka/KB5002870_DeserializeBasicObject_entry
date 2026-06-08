using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002657 RID: 9815
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePageTitle : SPMobileComponent
	{
		// Token: 0x170072C1 RID: 29377
		// (get) Token: 0x06017CC8 RID: 97480 RVA: 0x00906560 File Offset: 0x00904760
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileHomePageTitle";
			}
		}

		// Token: 0x170072C2 RID: 29378
		// (get) Token: 0x06017CC9 RID: 97481 RVA: 0x00906568 File Offset: 0x00904768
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
						text = "MobileErrorPageTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_VIEW:
						text = "MobileViewTitle";
						if (this.MobileContext.IsInSubFolder)
						{
							text += "WithFolder";
							goto IL_00A2;
						}
						goto IL_00A2;
					case PAGETYPE.PAGE_DISPLAYFORM:
						text = "MobileDispFormTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORM:
						text = "MobileEditFormTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORMDIALOG:
						text = "MobileDeletePageTitle";
						goto IL_00A2;
					case PAGETYPE.PAGE_NEWFORM:
						text = "MobileNewFormTitle";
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
