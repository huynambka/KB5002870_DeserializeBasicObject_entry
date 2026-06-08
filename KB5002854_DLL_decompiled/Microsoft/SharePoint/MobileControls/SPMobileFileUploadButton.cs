using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFileUploadButton : SPMobileButtonNavigation
{
	private string m_folderUrl;

	private string CurrentFolderServerRelativeUrl
	{
		get
		{
			if (m_folderUrl == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
				if (!string.IsNullOrEmpty(value))
				{
					m_folderUrl = value;
				}
				else
				{
					m_folderUrl = List.RootFolderUrl;
				}
			}
			return m_folderUrl;
		}
	}

	protected override void OnClick(object sender, EventArgs e)
	{
		if (base.MobilePage.IsValid && SPMobileUtility.FindControl("__Mobile_FileUpload", base.Form) is SPMobileFileUploadBrowser { InputFileControl: var inputFileControl })
		{
			SPFile sPFile = SPMobileUtility.UploadFile(Web, CurrentFolderServerRelativeUrl, inputFileControl);
			string editFormUrl = SPMobileUtility.GetEditFormUrl(View, sPFile.Item, SharePointContext);
			SPMobileUtility.Redirect(editFormUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
		}
	}
}
