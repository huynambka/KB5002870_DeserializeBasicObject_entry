using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002594 RID: 9620
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileFileItemNavigation : SPMobileStripLink
	{
		// Token: 0x06017889 RID: 96393 RVA: 0x008F6934 File Offset: 0x008F4B34
		public SPMobileFileItemNavigation(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x0601788A RID: 96394 RVA: 0x008F6944 File Offset: 0x008F4B44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.m_file == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(603996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileFileItemNavigation.OnLoad: {0} is null.", new object[] { contextWeb });
			}
			string text = SPMobileUtility.GetAbsoluteFileUrl(this.m_file, contextWeb);
			if (!string.IsNullOrEmpty(text))
			{
				text = SPMobileUtility.AppendMobileQueryString(text, true);
				base.NavigateUrl = text;
			}
			if (!string.IsNullOrEmpty(this.m_file.Name))
			{
				this.Text = this.m_file.Name;
				this.ImageUrl = SPMobileUtility.GetMobileIconUrl(this.Text);
			}
		}

		// Token: 0x0601788B RID: 96395 RVA: 0x008F69EC File Offset: 0x008F4BEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			base.NavigateUrl = SPMobileUtility.AppendSourceQueryString(base.NavigateUrl, currentUrl);
		}

		// Token: 0x0400F22C RID: 61996
		private SPFile m_file;
	}
}
