using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A8 RID: 9896
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileFileUploadButton : SPMobileButtonNavigation
	{
		// Token: 0x17007379 RID: 29561
		// (get) Token: 0x06017E4E RID: 97870 RVA: 0x0090B074 File Offset: 0x00909274
		private string CurrentFolderServerRelativeUrl
		{
			get
			{
				if (this.m_folderUrl == null)
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
					if (!string.IsNullOrEmpty(value))
					{
						this.m_folderUrl = value;
					}
					else
					{
						this.m_folderUrl = this.List.RootFolderUrl;
					}
				}
				return this.m_folderUrl;
			}
		}

		// Token: 0x06017E4F RID: 97871 RVA: 0x0090B0C8 File Offset: 0x009092C8
		protected override void OnClick(object sender, EventArgs e)
		{
			if (!base.MobilePage.IsValid)
			{
				return;
			}
			SPMobileFileUploadBrowser spmobileFileUploadBrowser = SPMobileUtility.FindControl("__Mobile_FileUpload", base.Form) as SPMobileFileUploadBrowser;
			if (spmobileFileUploadBrowser != null)
			{
				HtmlInputFile inputFileControl = spmobileFileUploadBrowser.InputFileControl;
				SPFile spfile = SPMobileUtility.UploadFile(this.Web, this.CurrentFolderServerRelativeUrl, inputFileControl);
				string editFormUrl = SPMobileUtility.GetEditFormUrl(this.View, spfile.Item, this.SharePointContext);
				SPMobileUtility.Redirect(editFormUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x0400F34B RID: 62283
		private string m_folderUrl;
	}
}
