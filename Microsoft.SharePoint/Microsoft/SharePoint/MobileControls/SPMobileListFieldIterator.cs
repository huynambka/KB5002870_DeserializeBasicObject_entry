using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261C RID: 9756
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListFieldIterator : SPMobileComponent
	{
		// Token: 0x1700727D RID: 29309
		// (get) Token: 0x06017BE1 RID: 97249 RVA: 0x00902EB0 File Offset: 0x009010B0
		public override string TemplateName
		{
			get
			{
				bool flag = this.IsFolderItem();
				if (this.IsView)
				{
					if (!flag)
					{
						return "MobileItemIterator";
					}
					return "MobileFolderIterator";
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
							return "MobileDisplayItemContents";
						}
						return "MobileDisplayFolderContents";
					}
					else
					{
						if (!flag)
						{
							return "MobileItemContents";
						}
						return "MobileFolderContents";
					}
				}
			}
		}
	}
}
