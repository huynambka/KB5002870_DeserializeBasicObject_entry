using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261E RID: 9758
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileThumbnailViewListFieldIterator : SPMobileComponent
	{
		// Token: 0x1700727F RID: 29311
		// (get) Token: 0x06017BE5 RID: 97253 RVA: 0x00902F54 File Offset: 0x00901154
		public override string TemplateName
		{
			get
			{
				bool flag = this.IsFolderItem();
				if (!this.IsView)
				{
					return base.TemplateName;
				}
				if (!flag)
				{
					return "MobileThumbnailViewItemIterator";
				}
				return "MobileSimpleViewFolderIterator";
			}
		}
	}
}
