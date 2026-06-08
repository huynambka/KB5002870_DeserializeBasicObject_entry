using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261D RID: 9757
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileSimpleViewListFieldIterator : SPMobileComponent
	{
		// Token: 0x1700727E RID: 29310
		// (get) Token: 0x06017BE3 RID: 97251 RVA: 0x00902F18 File Offset: 0x00901118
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
					return "MobileSimpleViewItemIterator";
				}
				return "MobileSimpleViewFolderIterator";
			}
		}
	}
}
