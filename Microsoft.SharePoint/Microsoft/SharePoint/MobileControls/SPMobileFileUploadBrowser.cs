using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A7 RID: 9895
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFileUploadBrowser : MobileControl
	{
		// Token: 0x17007375 RID: 29557
		// (get) Token: 0x06017E46 RID: 97862 RVA: 0x0090AF54 File Offset: 0x00909154
		internal HtmlInputFile InputFileControl
		{
			get
			{
				if (this.m_inputFileControl == null)
				{
					this.m_inputFileControl = new HtmlInputFile();
					if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
					{
						this.m_inputFileControl.Attributes["dir"] = "ltr";
					}
				}
				return this.m_inputFileControl;
			}
		}

		// Token: 0x17007376 RID: 29558
		// (get) Token: 0x06017E47 RID: 97863 RVA: 0x0090AFA5 File Offset: 0x009091A5
		// (set) Token: 0x06017E48 RID: 97864 RVA: 0x0090AFAD File Offset: 0x009091AD
		public string ErrorMessage { get; set; }

		// Token: 0x17007377 RID: 29559
		// (get) Token: 0x06017E49 RID: 97865 RVA: 0x0090AFB8 File Offset: 0x009091B8
		internal SPMobileFileUploadBrowserInputValidator UploadFileValidator
		{
			get
			{
				if (this.m_uploadFileValidator == null)
				{
					this.m_uploadFileValidator = new SPMobileFileUploadBrowserInputValidator
					{
						ControlToValidate = this.InputFileControl.ID,
						TargetControl = this.InputFileControl,
						ErrorMessage = this.ErrorMessage
					};
				}
				return this.m_uploadFileValidator;
			}
		}

		// Token: 0x17007378 RID: 29560
		// (get) Token: 0x06017E4A RID: 97866 RVA: 0x0090B009 File Offset: 0x00909209
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_FileUpload";
			}
		}

		// Token: 0x06017E4B RID: 97867 RVA: 0x0090B010 File Offset: 0x00909210
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x06017E4C RID: 97868 RVA: 0x0090B020 File Offset: 0x00909220
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Add(this.InputFileControl);
			this.Controls.Add(new SPMobileLabel
			{
				Text = string.Empty
			});
			this.Controls.Add(this.UploadFileValidator);
		}

		// Token: 0x0400F348 RID: 62280
		private HtmlInputFile m_inputFileControl;

		// Token: 0x0400F349 RID: 62281
		private SPMobileFileUploadBrowserInputValidator m_uploadFileValidator;
	}
}
