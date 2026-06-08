using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268B RID: 9867
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileHomePageRedirection : SPMobileComponent
	{
		// Token: 0x17007336 RID: 29494
		// (get) Token: 0x06017DC2 RID: 97730 RVA: 0x0090909B File Offset: 0x0090729B
		// (set) Token: 0x06017DC3 RID: 97731 RVA: 0x009090A3 File Offset: 0x009072A3
		public string PageFileName { get; set; }

		// Token: 0x06017DC4 RID: 97732 RVA: 0x009090AC File Offset: 0x009072AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			SPMobileUtility.Redirect(this.Url, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x17007337 RID: 29495
		// (get) Token: 0x06017DC5 RID: 97733 RVA: 0x009090C2 File Offset: 0x009072C2
		private string DefaultPageFileName
		{
			get
			{
				return WebPartMobileUtility.WebPartSummaryViewPage;
			}
		}

		// Token: 0x17007338 RID: 29496
		// (get) Token: 0x06017DC6 RID: 97734 RVA: 0x009090CC File Offset: 0x009072CC
		private string Url
		{
			get
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.PageFileName))
				{
					text = SPMobileUtility.GetPageUrl(this.PageFileName, this.Web);
				}
				else
				{
					string pageUrl = SPMobileUtility.GetPageUrl(this.DefaultPageFileName, this.Web);
					string serverRelativeUrlFromUrl = this.Web.GetServerRelativeUrlFromUrl("default.aspx");
					text = SPMobileUtility.AppendUrlQueryString(pageUrl, serverRelativeUrlFromUrl);
				}
				return SPMobileUtility.AppendRequestQueryStrings(text);
			}
		}
	}
}
