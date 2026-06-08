using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C2 RID: 9666
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileHomePageRedirection : SPMobileComponent
	{
		// Token: 0x1700712B RID: 28971
		// (get) Token: 0x0601794B RID: 96587 RVA: 0x008F9665 File Offset: 0x008F7865
		// (set) Token: 0x0601794C RID: 96588 RVA: 0x008F966D File Offset: 0x008F786D
		public string PageFileName { get; set; }

		// Token: 0x0601794D RID: 96589 RVA: 0x008F9676 File Offset: 0x008F7876
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			SPMobileUtility.Redirect(this.Url, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x1700712C RID: 28972
		// (get) Token: 0x0601794E RID: 96590 RVA: 0x008F968C File Offset: 0x008F788C
		private string DefaultPageFileName
		{
			get
			{
				return WebPartMobileUtility.WebPartSummaryViewPage;
			}
		}

		// Token: 0x1700712D RID: 28973
		// (get) Token: 0x0601794F RID: 96591 RVA: 0x008F9694 File Offset: 0x008F7894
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
