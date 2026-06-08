using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002572 RID: 9586
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldIterator : SPMobileComponent
	{
		// Token: 0x170070AE RID: 28846
		// (get) Token: 0x060177C1 RID: 96193 RVA: 0x008F2BE8 File Offset: 0x008F0DE8
		public override string TemplateName
		{
			get
			{
				bool flag = this.IsFolderItem();
				if (this.IsView)
				{
					if (!flag)
					{
						return "Adv_MobileItemIterator";
					}
					return "Adv_MobileFolderIterator";
				}
				else
				{
					if (!this.IsForm)
					{
						return base.TemplateName;
					}
					if (this.PageType == PAGETYPE.PAGE_DISPLAYFORM)
					{
						if (!flag)
						{
							return "Adv_MobileDisplayItemContents";
						}
						return "Adv_MobileDisplayFolderContents";
					}
					else
					{
						if (!flag)
						{
							return "Adv_MobileItemContents";
						}
						return "Adv_MobileFolderContents";
					}
				}
			}
		}
	}
}
