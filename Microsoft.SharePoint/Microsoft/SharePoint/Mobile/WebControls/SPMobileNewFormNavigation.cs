using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B5 RID: 9653
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileNewFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017918 RID: 96536 RVA: 0x008F8BDC File Offset: 0x008F6DDC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string newFormUrl = SPMobileUtility.GetNewFormUrl(this.View, this.SharePointContext);
			return SPMobileUtility.TryAppendParentIdQueryStringsFromCurrentUrl(newFormUrl);
		}

		// Token: 0x17007118 RID: 28952
		// (get) Token: 0x06017919 RID: 96537 RVA: 0x008F8C03 File Offset: 0x008F6E03
		protected override bool DisplayNavigation
		{
			get
			{
				return (!this.List.HasExternalDataSource || this.List.DataSource.SupportsCreate) && this.AllowNew(this.List);
			}
		}

		// Token: 0x17007119 RID: 28953
		// (get) Token: 0x0601791A RID: 96538 RVA: 0x008F8C34 File Offset: 0x008F6E34
		protected override string ContentTypeUrl
		{
			get
			{
				SPContentType defaultContentType = SPMobileUtility.GetDefaultContentType(this.List);
				if (defaultContentType == null)
				{
					return base.ContentTypeUrl;
				}
				return defaultContentType.MobileNewFormUrl;
			}
		}
	}
}
