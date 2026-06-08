using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002672 RID: 9842
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileNewFormNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017D46 RID: 97606 RVA: 0x00907C54 File Offset: 0x00905E54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string newFormUrl = SPMobileUtility.GetNewFormUrl(this.View, this.SharePointContext);
			return SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(newFormUrl);
		}

		// Token: 0x170072FC RID: 29436
		// (get) Token: 0x06017D47 RID: 97607 RVA: 0x00907C79 File Offset: 0x00905E79
		protected override bool DisplayNavigation
		{
			get
			{
				return (!this.List.HasExternalDataSource || this.List.DataSource.SupportsCreate) && this.AllowNew(this.List);
			}
		}

		// Token: 0x170072FD RID: 29437
		// (get) Token: 0x06017D48 RID: 97608 RVA: 0x00907CA8 File Offset: 0x00905EA8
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
