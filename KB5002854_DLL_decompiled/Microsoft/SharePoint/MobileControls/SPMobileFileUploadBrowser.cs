using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileFileUploadBrowser : MobileControl
{
	private HtmlInputFile m_inputFileControl;

	private SPMobileFileUploadBrowserInputValidator m_uploadFileValidator;

	internal HtmlInputFile InputFileControl
	{
		get
		{
			if (m_inputFileControl == null)
			{
				m_inputFileControl = new HtmlInputFile();
				if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					m_inputFileControl.Attributes["dir"] = "ltr";
				}
			}
			return m_inputFileControl;
		}
	}

	public string ErrorMessage { get; set; }

	internal SPMobileFileUploadBrowserInputValidator UploadFileValidator
	{
		get
		{
			if (m_uploadFileValidator == null)
			{
				m_uploadFileValidator = new SPMobileFileUploadBrowserInputValidator
				{
					ControlToValidate = InputFileControl.ID,
					TargetControl = InputFileControl,
					ErrorMessage = ErrorMessage
				};
			}
			return m_uploadFileValidator;
		}
	}

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Mobile_FileUpload";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Add(InputFileControl);
		Controls.Add(new SPMobileLabel
		{
			Text = string.Empty
		});
		Controls.Add(UploadFileValidator);
	}
}
