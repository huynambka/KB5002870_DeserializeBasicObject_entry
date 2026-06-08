using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002687 RID: 9863
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUpFolderNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017DAB RID: 97707 RVA: 0x00908D2C File Offset: 0x00906F2C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = string.Empty;
			if (this.IsView && this.MobileContext.IsInSubFolder && this.MobileContext.CurrentFolder != null && this.MobileContext.CurrentFolder.ParentFolder != null)
			{
				text = SPMobileUtility.GetViewUrl(this.List, this.View, this.MobileContext.CurrentFolder.ParentFolder);
			}
			return text;
		}
	}
}
