using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200266D RID: 9837
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsDeleteNavigation : SPMobileDeleteNavigation
	{
		// Token: 0x170072F5 RID: 29429
		// (get) Token: 0x06017D34 RID: 97588 RVA: 0x009079DC File Offset: 0x00905BDC
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string text = "viewcomment.aspx";
				string text2 = SPMobileUtility.GetUrlWithListId(text, this.List);
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = MoblogUtility.AppendPostId(text2);
					text2 = SPMobileUtility.AppendViewModeQueryString(text2, SPMobilePageViewMode.Detail);
				}
				return text2;
			}
		}
	}
}
