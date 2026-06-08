using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002665 RID: 9829
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDeletePageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x170072EA RID: 29418
		// (get) Token: 0x06017D11 RID: 97553 RVA: 0x009072D5 File Offset: 0x009054D5
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "delete.aspx";
			}
		}

		// Token: 0x06017D12 RID: 97554 RVA: 0x009072DC File Offset: 0x009054DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string urlWithListId = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(urlWithListId))
			{
				return SPMobileUtility.AppendListItemId(urlWithListId, this.ListItem, this.SharePointContext);
			}
			return base.GenerateUrl();
		}

		// Token: 0x170072EB RID: 29419
		// (get) Token: 0x06017D13 RID: 97555 RVA: 0x0090731C File Offset: 0x0090551C
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowDelete(this.ListItem);
			}
		}
	}
}
