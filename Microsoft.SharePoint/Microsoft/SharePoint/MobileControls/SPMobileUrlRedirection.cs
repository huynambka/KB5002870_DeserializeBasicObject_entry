using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002689 RID: 9865
	[Obsolete("Use SPMobileHomePageRedirection instead.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileUrlRedirection : SPMobileComponent
	{
		// Token: 0x17007331 RID: 29489
		// (get) Token: 0x06017DB5 RID: 97717 RVA: 0x00908F04 File Offset: 0x00907104
		public string DefaultPageFileName
		{
			get
			{
				return "default.aspx";
			}
		}

		// Token: 0x17007332 RID: 29490
		// (get) Token: 0x06017DB6 RID: 97718 RVA: 0x00908F0B File Offset: 0x0090710B
		// (set) Token: 0x06017DB7 RID: 97719 RVA: 0x00908F2C File Offset: 0x0090712C
		public string PageFileName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_PageFileName))
				{
					this.m_PageFileName = this.DefaultPageFileName;
				}
				return this.m_PageFileName;
			}
			set
			{
				this.m_PageFileName = value;
			}
		}

		// Token: 0x17007333 RID: 29491
		// (get) Token: 0x06017DB8 RID: 97720 RVA: 0x00908F38 File Offset: 0x00907138
		// (set) Token: 0x06017DB9 RID: 97721 RVA: 0x00908F96 File Offset: 0x00907196
		public string Url
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Url))
				{
					string text = SPMobileUtility.GetApplicationPath(this.Web) + this.PageFileName;
					if (SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest())
					{
						text = SPMobileUtility.AppendMobileQueryString(text, false);
					}
					else
					{
						text = SPMobileUtility.AppendMobileQueryString(text, true);
					}
					this.m_Url = SPHttpUtility.UrlPathEncode(text, true, true);
				}
				return this.m_Url;
			}
			set
			{
				this.m_Url = value;
			}
		}

		// Token: 0x06017DBA RID: 97722 RVA: 0x00908F9F File Offset: 0x0090719F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			SPMobileUtility.Redirect(this.Url, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x0400F32C RID: 62252
		private string m_PageFileName = string.Empty;

		// Token: 0x0400F32D RID: 62253
		private string m_Url = string.Empty;
	}
}
