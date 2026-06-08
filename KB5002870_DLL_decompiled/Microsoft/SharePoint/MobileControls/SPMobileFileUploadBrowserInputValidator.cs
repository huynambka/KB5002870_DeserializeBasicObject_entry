using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileFileUploadBrowserInputValidator : System.Web.UI.MobileControls.CustomValidator
{
	internal HtmlInputFile TargetControl { get; set; }

	internal bool AllowEmptyFilePath { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		base.ServerValidate += ValidateFile;
	}

	private void ValidateFile(object sender, ServerValidateEventArgs args)
	{
		if (TargetControl == null)
		{
			args.IsValid = false;
			return;
		}
		if (TargetControl.PostedFile == null)
		{
			args.IsValid = AllowEmptyFilePath;
			return;
		}
		string fileName = Path.GetFileName(TargetControl.PostedFile.FileName);
		if (AllowEmptyFilePath && string.IsNullOrEmpty(fileName))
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
			base.ErrorMessage = SPResource.GetString("UploadFileBlocked");
			args.IsValid = false;
		}
		else
		{
			args.IsValid = TargetControl.PostedFile.ContentLength > 0;
		}
	}
}
