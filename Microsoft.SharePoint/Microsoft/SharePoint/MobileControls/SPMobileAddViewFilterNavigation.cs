using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002680 RID: 9856
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileAddViewFilterNavigation : SPMobileListViewNavigation
	{
		// Token: 0x1700731C RID: 29468
		// (get) Token: 0x06017D84 RID: 97668 RVA: 0x00908794 File Offset: 0x00906994
		protected override bool DisplayNavigation
		{
			get
			{
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
				return string.IsNullOrEmpty(filterFieldQueryString) || string.IsNullOrEmpty(filterValueQueryString);
			}
		}

		// Token: 0x06017D85 RID: 97669 RVA: 0x009087C0 File Offset: 0x009069C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId("viewfilter.aspx", this.List);
			text = SPMobileUtility.AppendViewQueryString(text, this.ViewId);
			SPMobilePageViewMode viewMode = SPMobileUtility.GetViewMode();
			if (viewMode != SPMobilePageViewMode.Simple)
			{
				text = SPMobileUtility.AppendViewModeQueryString(text, viewMode);
			}
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(this.Context, "RootFolder");
			return SPMobileUtility.AppendRootFolderQueryString(text, urlKeyValue);
		}
	}
}
