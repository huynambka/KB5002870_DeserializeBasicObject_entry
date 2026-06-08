using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026AF RID: 9903
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWikiWebPartPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017E88 RID: 97928 RVA: 0x0090C1FC File Offset: 0x0090A3FC
		protected override string GenerateUrl()
		{
			string summaryViewPageUrl = WebPartMobileUtility.GetSummaryViewPageUrl(this.Web);
			return SPMobileUtility.AppendUrlQueryString(summaryViewPageUrl, this.TargetPageUrl);
		}

		// Token: 0x17007393 RID: 29587
		// (get) Token: 0x06017E89 RID: 97929 RVA: 0x0090C221 File Offset: 0x0090A421
		protected override bool DisplayNavigation
		{
			get
			{
				return this.AllowView(this.ListItem) && SPMobileUtility.ContainsWebPart(this.TargetPageUrl, this.Web);
			}
		}

		// Token: 0x17007394 RID: 29588
		// (get) Token: 0x06017E8A RID: 97930 RVA: 0x0090C244 File Offset: 0x0090A444
		internal string TargetPageUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_targetPageUrl) && this.Web != null && this.ListItem != null)
				{
					string serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl(this.ListItem.Url);
					return SPHttpUtility.UrlPathEncode(serverRelativeUrlFromUrl, true, true);
				}
				return this.m_targetPageUrl;
			}
		}

		// Token: 0x0400F359 RID: 62297
		private string m_targetPageUrl = string.Empty;
	}
}
