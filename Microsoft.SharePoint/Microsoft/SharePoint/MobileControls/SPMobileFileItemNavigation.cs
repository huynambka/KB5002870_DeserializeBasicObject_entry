using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200263E RID: 9790
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPMobileFileItemNavigation : SPMobileLink
	{
		// Token: 0x06017C71 RID: 97393 RVA: 0x00904F77 File Offset: 0x00903177
		public SPMobileFileItemNavigation(SPFile file)
		{
			this.m_file = file;
		}

		// Token: 0x06017C72 RID: 97394 RVA: 0x00904F88 File Offset: 0x00903188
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
				ULS.SendTraceTag(1684961840U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileFileItemNavigation.OnLoad: {0} is null.", new object[] { contextWeb });
			}
			string text = SPMobileUtility.GetAbsoluteFileUrl(this.m_file, contextWeb);
			if (!string.IsNullOrEmpty(text))
			{
				text = SPMobileUtility.AppendMobileQueryString(text, true);
			}
			base.Text = this.m_file.Name;
			base.NavigateUrl = text;
		}

		// Token: 0x06017C73 RID: 97395 RVA: 0x0090500C File Offset: 0x0090320C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			int currentPage = base.Form.CurrentPage;
			base.NavigateUrl = SPMobileUtility.AppendSourceQueryString(base.NavigateUrl, currentUrl, currentPage);
		}

		// Token: 0x0400F2EE RID: 62190
		private SPFile m_file;
	}
}
