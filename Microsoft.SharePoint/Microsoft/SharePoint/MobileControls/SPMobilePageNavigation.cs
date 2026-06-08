using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002659 RID: 9817
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePageNavigation : SPMobileComponent
	{
		// Token: 0x170072C5 RID: 29381
		// (get) Token: 0x06017CCE RID: 97486 RVA: 0x00906726 File Offset: 0x00904926
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileHomePageNavigation";
			}
		}

		// Token: 0x170072C6 RID: 29382
		// (get) Token: 0x06017CCF RID: 97487 RVA: 0x00906730 File Offset: 0x00904930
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
						text = "MobileErrorPageNavigation";
						goto IL_00A2;
					case PAGETYPE.PAGE_VIEW:
						text = "MobileViewNavigation";
						if (this.MobileContext.IsInSubFolder)
						{
							text += "WithFolder";
							goto IL_00A2;
						}
						goto IL_00A2;
					case PAGETYPE.PAGE_DISPLAYFORM:
						text = "MobileDispFormNavigation";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORM:
						text = "MobileEditFormNavigation";
						goto IL_00A2;
					case PAGETYPE.PAGE_EDITFORMDIALOG:
						text = "MobileDeleteNavigation";
						goto IL_00A2;
					case PAGETYPE.PAGE_NEWFORM:
						text = "MobileNewFormNavigation";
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
