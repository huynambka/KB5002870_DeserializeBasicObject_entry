using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A9 RID: 9897
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileFileUploadBrowserInputValidator : global::System.Web.UI.MobileControls.CustomValidator
	{
		// Token: 0x06017E51 RID: 97873 RVA: 0x0090B145 File Offset: 0x00909345
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			base.ServerValidate += this.ValidateFile;
		}

		// Token: 0x1700737A RID: 29562
		// (get) Token: 0x06017E52 RID: 97874 RVA: 0x0090B160 File Offset: 0x00909360
		// (set) Token: 0x06017E53 RID: 97875 RVA: 0x0090B168 File Offset: 0x00909368
		internal HtmlInputFile TargetControl { get; set; }

		// Token: 0x1700737B RID: 29563
		// (get) Token: 0x06017E54 RID: 97876 RVA: 0x0090B171 File Offset: 0x00909371
		// (set) Token: 0x06017E55 RID: 97877 RVA: 0x0090B179 File Offset: 0x00909379
		internal bool AllowEmptyFilePath { get; set; }

		// Token: 0x06017E56 RID: 97878 RVA: 0x0090B184 File Offset: 0x00909384
		private void ValidateFile(object sender, ServerValidateEventArgs args)
		{
			if (this.TargetControl == null)
			{
				args.IsValid = false;
				return;
			}
			if (this.TargetControl.PostedFile == null)
			{
				args.IsValid = this.AllowEmptyFilePath;
				return;
			}
			string fileName = Path.GetFileName(this.TargetControl.PostedFile.FileName);
			if (this.AllowEmptyFilePath && string.IsNullOrEmpty(fileName))
			{
				return;
			}
			if (!SPUrlUtility.IsLegalFileName(fileName))
			{
				args.IsValid = false;
				return;
			}
			string fileExtension = SPMobileUtility.GetFileExtension(fileName);
			SPWeb web = SPContext.Current.Web;
			if (web.Site.WebApplication.BlockedFileExtensions.Contains(fileExtension))
			{
				base.ErrorMessage = SPResource.GetString("UploadFileBlocked", new object[0]);
				args.IsValid = false;
				return;
			}
			args.IsValid = this.TargetControl.PostedFile.ContentLength > 0;
		}
	}
}
