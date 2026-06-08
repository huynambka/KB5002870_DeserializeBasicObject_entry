using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002682 RID: 9858
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileClearViewFilterNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017D8A RID: 97674 RVA: 0x009088CC File Offset: 0x00906ACC
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetViewUrl(this.List, this.View, this.SharePointContext, this.MobileContext.CurrentFolder);
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
			if (viewMode != SPMobilePageViewMode.Simple)
			{
				text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
			}
			return text;
		}

		// Token: 0x1700731E RID: 29470
		// (get) Token: 0x06017D8B RID: 97675 RVA: 0x0090891C File Offset: 0x00906B1C
		protected override bool DisplayNavigation
		{
			get
			{
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
				return !string.IsNullOrEmpty(filterFieldQueryString) && !string.IsNullOrEmpty(filterValueQueryString);
			}
		}
	}
}
