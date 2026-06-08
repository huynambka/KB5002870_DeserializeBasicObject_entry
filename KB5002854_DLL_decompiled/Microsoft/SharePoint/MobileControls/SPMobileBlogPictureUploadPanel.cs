using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBlogPictureUploadPanel : SPMobileComponent
{
	public string ErrorMessage { get; set; }

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Context.Request.Browser is MobileCapabilities capabilities)
			{
				return SPMobileUtility.IsFileUploadSupported(capabilities);
			}
			return base.Visible;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		SPMobileLabel sPMobileLabel = new SPMobileLabel();
		sPMobileLabel.Text = SPResource.GetString("MoblogPhotoLabel");
		sPMobileLabel.Font.Bold = BooleanOption.True;
		SPMobileFileUploadBrowser sPMobileFileUploadBrowser = new SPMobileFileUploadBrowser();
		sPMobileFileUploadBrowser.UploadFileValidator.AllowEmptyFilePath = true;
		sPMobileFileUploadBrowser.UploadFileValidator.ErrorMessage = ErrorMessage;
		Controls.Add(sPMobileLabel);
		Controls.Add(sPMobileFileUploadBrowser);
	}
}
