using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002683 RID: 9859
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileEditFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017D8D RID: 97677 RVA: 0x00908950 File Offset: 0x00906B50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string editFormUrl = SPMobileUtility.GetEditFormUrl(this.View, this.Item, this.SharePointContext);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(editFormUrl);
		}

		// Token: 0x1700731F RID: 29471
		// (get) Token: 0x06017D8E RID: 97678 RVA: 0x0090897B File Offset: 0x00906B7B
		protected override bool DisplayNavigation
		{
			get
			{
				return (!this.List.HasExternalDataSource || this.List.DataSource.SupportsUpdate) && this.AllowEdit(this.ListItem);
			}
		}

		// Token: 0x17007320 RID: 29472
		// (get) Token: 0x06017D8F RID: 97679 RVA: 0x009089AA File Offset: 0x00906BAA
		protected override string ContentTypeUrl
		{
			get
			{
				if (this.ListItem == null || this.ListItem.ContentType == null)
				{
					return base.ContentTypeUrl;
				}
				return this.ListItem.ContentType.MobileEditFormUrl;
			}
		}
	}
}
