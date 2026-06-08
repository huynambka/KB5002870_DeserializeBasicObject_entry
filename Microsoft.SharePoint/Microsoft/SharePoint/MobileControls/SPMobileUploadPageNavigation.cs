using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002691 RID: 9873
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUploadPageNavigation : SPMobileListViewNavigation
	{
		// Token: 0x1700733E RID: 29502
		// (get) Token: 0x06017DD4 RID: 97748 RVA: 0x00909462 File Offset: 0x00907662
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "upload.aspx";
			}
		}

		// Token: 0x06017DD5 RID: 97749 RVA: 0x0090946C File Offset: 0x0090766C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(text) && this.View != null)
			{
				text = SPMobileUtility.AppendViewQueryString(text, this.View.ID);
			}
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.MobileContext != null && context.MobileContext.IsInSubFolder && context.MobileContext.CurrentFolder != null)
			{
				text = SPMobileUtility.AppendRootFolderQueryString(text, context.MobileContext.CurrentFolder.ServerRelativeUrl);
			}
			return text;
		}

		// Token: 0x06017DD6 RID: 97750 RVA: 0x009094F8 File Offset: 0x009076F8
		protected override bool AllowNew(SPList list)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.AddListItems;
			return list.DoesUserHavePermissionsForUI(spbasePermissions);
		}

		// Token: 0x1700733F RID: 29503
		// (get) Token: 0x06017DD7 RID: 97751 RVA: 0x00909510 File Offset: 0x00907710
		protected override bool DisplayNavigation
		{
			get
			{
				MobileCapabilities mobileCapabilities = this.Context.Request.Browser as MobileCapabilities;
				return mobileCapabilities != null && this.AllowNew(this.List) && SPMobileUtility.IsFileUploadSupported(mobileCapabilities);
			}
		}
	}
}
