using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FB6 RID: 12214
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class WebPartMobilePageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x17009830 RID: 38960
		// (get) Token: 0x0601D930 RID: 121136 RVA: 0x00A30890 File Offset: 0x00A2EA90
		// (set) Token: 0x0601D931 RID: 121137 RVA: 0x00A30898 File Offset: 0x00A2EA98
		public bool LinkToDetailView
		{
			get
			{
				return this.m_linkToDetailView;
			}
			set
			{
				this.m_linkToDetailView = value;
			}
		}

		// Token: 0x0601D932 RID: 121138 RVA: 0x00A308A4 File Offset: 0x00A2EAA4
		protected override string GenerateUrl()
		{
			string text = string.Empty;
			if (this.LinkToDetailView)
			{
				WebPartMobilePage webPartMobilePage = base.MobilePage as WebPartMobilePage;
				if (webPartMobilePage != null)
				{
					string selectedWebPartId = webPartMobilePage.SelectedWebPartId;
					text = WebPartMobileUtility.GetDetailViewPageUrl(this.Web, selectedWebPartId);
				}
			}
			else
			{
				string targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
				string webRelativeUrlFromUrl = this.Web.GetWebRelativeUrlFromUrl(targetWebPartPageUrl, false, false);
				string text2 = this.Web.Url + '/' + webRelativeUrlFromUrl;
				string text3 = SPHttpUtility.UrlPathEncodeEx(text2, true, true);
				text = SPMobileUtility.AppendMobileQueryString(text3, true);
			}
			return text;
		}

		// Token: 0x04018BDA RID: 101338
		private bool m_linkToDetailView;
	}
}
