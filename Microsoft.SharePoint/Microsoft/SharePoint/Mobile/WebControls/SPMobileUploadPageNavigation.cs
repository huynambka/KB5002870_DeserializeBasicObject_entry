using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C7 RID: 9671
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUploadPageNavigation : SPMobileListViewNavigation
	{
		// Token: 0x17007132 RID: 28978
		// (get) Token: 0x0601795B RID: 96603 RVA: 0x008F99F2 File Offset: 0x008F7BF2
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "upload.aspx";
			}
		}

		// Token: 0x0601795C RID: 96604 RVA: 0x008F99FC File Offset: 0x008F7BFC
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

		// Token: 0x0601795D RID: 96605 RVA: 0x008F9A88 File Offset: 0x008F7C88
		protected override bool AllowNew(SPList list)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.AddListItems;
			return list.DoesUserHavePermissionsForUI(spbasePermissions);
		}

		// Token: 0x17007133 RID: 28979
		// (get) Token: 0x0601795E RID: 96606 RVA: 0x008F9A9F File Offset: 0x008F7C9F
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowNew(this.List);
			}
		}
	}
}
