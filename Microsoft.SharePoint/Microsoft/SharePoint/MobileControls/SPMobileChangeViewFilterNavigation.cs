using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002681 RID: 9857
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileChangeViewFilterNavigation : SPMobileListViewNavigation
	{
		// Token: 0x1700731D RID: 29469
		// (get) Token: 0x06017D87 RID: 97671 RVA: 0x0090881C File Offset: 0x00906A1C
		protected override bool DisplayNavigation
		{
			get
			{
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
				return !string.IsNullOrEmpty(filterFieldQueryString) && !string.IsNullOrEmpty(filterValueQueryString);
			}
		}

		// Token: 0x06017D88 RID: 97672 RVA: 0x00908848 File Offset: 0x00906A48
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
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			if (!string.IsNullOrEmpty(filterFieldQueryString))
			{
				string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
				text = SPMobileUtility.AppendFilterFieldQueryString(text, filterFieldQueryString);
				text = SPMobileUtility.AppendFilterValueQueryString(text, filterValueQueryString);
			}
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(this.Context, "RootFolder");
			return SPMobileUtility.AppendRootFolderQueryString(text, urlKeyValue);
		}
	}
}
