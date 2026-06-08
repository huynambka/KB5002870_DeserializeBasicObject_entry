using System;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost.UI;

public class AddAccessApp : Page
{
	private const string userActionNewApp = "newApp";

	private const string userActionOpenApp = "openApp";

	protected TextBox AppNameTextBox;

	protected HtmlInputFile OpenAppInputControl;

	protected HtmlForm frmCreateAccessApp;

	protected Button btnCreateAccessApp;

	protected HiddenField userAction;

	private ContextScope contextScope;

	protected void Page_Load(object sender, EventArgs e)
	{
		ValidateUserHasInstallRights();
		frmCreateAccessApp.DefaultButton = btnCreateAccessApp.UniqueID;
		AppNameTextBox.Focus();
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		contextScope = new ContextScope(ApplicationHost.GetRequestContext());
	}

	protected override void OnUnload(EventArgs e)
	{
		contextScope.Dispose();
		base.OnUnload(e);
	}

	protected void CreateAccessApp_Click(object sender, EventArgs e)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		ULS.SendTraceTag(2757397u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AddAccessApp.Create_Click: User action = '{0}'.", userAction.Value);
		string text = string.Format(CultureInfo.InvariantCulture, StringManager.GetString(StringManager.StringId.AccessDeprecationLinkText), new object[1] { "https://go.microsoft.com/fwlink/?linkid=847798" });
		if (!ApplicationHost.IsAccessServicesNewAppEnabled(ApplicationHost.GetRequestUrl().AbsoluteUri))
		{
			ULS.SendTraceTag(22421648u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AddAccessApp.Create_Click: New Access apps is disabled for tenant. Transferring to error page.");
			SPUtility.TransferToSuccessPage(StringManager.GetString(StringManager.StringId.AccessDisallowNewAppError) + text);
			return;
		}
		if (ApplicationHost.IsAccessServicesEnabled(ApplicationHost.GetRequestUrl().AbsoluteUri))
		{
			ValidateUserRequest();
			SPLongOperation val = new SPLongOperation((Page)this);
			try
			{
				val.Begin();
				try
				{
					switch (userAction.Value)
					{
					case "newApp":
						BlankApp();
						break;
					case "openApp":
						OpenExistingApp();
						break;
					default:
						throw new ArgumentException(userAction.Value);
					}
				}
				catch (Exception ex)
				{
					if (!(ex is AccessException) && !(ex is SoapException))
					{
						ULS.SendTraceTag(2883779u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "AddAccessApp.CreateAccessApp_Click: Unexpected exception thrown while creating the Access app. Message: {{{0}}}.", ex);
						throw;
					}
					ULS.SendTraceTag(2883778u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "AddAccessApp.CreateAccessApp_Click: Exception thrown while creating the Access app. Message: {{{0}}}.", ex);
					SPUtility.TransferToErrorPage(ex.Message);
				}
				val.EndScript("window.frameElement.commonModalDialogClose(1, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode("viewlsts.aspx", false)) + "');");
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ULS.SendTraceTag(4813275u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AddAccessApp.Create_Click: Access is disabled for tenant. Transferring to error page.");
		SPUtility.TransferToSuccessPage(StringManager.GetString(StringManager.StringId.AccessOffError) + text);
	}

	private void ValidateUserRequest()
	{
		if (userAction.Value == "newApp" && string.IsNullOrEmpty(AppNameTextBox.Text))
		{
			SPUtility.TransferToErrorPage(SPUtility.GetLocalizedString("$Resources:AccsvcWss,AddAccessAppNameRequired;", "AccsvcWss", SPContext.Current.Web.Language));
		}
		if (userAction.Value == "openApp" && string.IsNullOrEmpty(OpenAppInputControl.Value))
		{
			SPUtility.TransferToErrorPage(SPUtility.GetLocalizedString("$Resources:AccsvcWss,AddAccessAppFileRequired;", "AccsvcWss", SPContext.Current.Web.Language));
		}
	}

	private void BlankApp()
	{
		ULS.SendTraceTag(2929473u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "AddAccessApp.BlankApp: Creating blank app: {0}.", AppNameTextBox.Text);
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "CreateApplicationAsync"))
		{
			AccessServerSession accessServerSession = AccessServerSession.CreateNewStatelessSession();
			CollationInfo collationInfo = new CollationInfo(CultureInfo.CurrentCulture);
			string newDatabaseCollation = accessServerSession.GetNewDatabaseCollation(collationInfo);
			TemplateManager.InstallBlankPackageAndDoNotWait(AppNameTextBox.Text, collationInfo, newDatabaseCollation, ApplicationHost.GetRequestUrl(), isAlchemy: false);
		}
	}

	private void OpenExistingApp()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.WFE, "AddAccessApp:OpenExistingApp");
		try
		{
			HttpPostedFile httpPostedFile = base.Request.Files.Get(0);
			ULS.SendTraceTag(3028937u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "AddAccessApp.OpenExistingApp: FileName={0}; ContentType={1}; Size={2}.", Path.GetFileName(httpPostedFile.FileName), httpPostedFile.ContentType, httpPostedFile.ContentLength);
			TemplateManager.InstallAccessPackageAndDoNotWait(httpPostedFile.InputStream, new Uri(SPContext.Current.Web.Url));
		}
		catch (Exception errorDetails)
		{
			monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
			throw;
		}
	}

	private static void ValidateUserHasInstallRights()
	{
		ULS.SendTraceTag(2883780u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "AddAccessApp.ValidateUserHasInstallRights: Validate that the user has app Install permissions");
		if (!SafeSPContext.CurrentWeb.CheckInstallRights())
		{
			ULS.SendTraceTag(3028938u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "AddAccessApp.ValidateUserHasInstallRights: User does not have sufficient permissions to install apps.");
			SPUtility.TransferToErrorPage(StringManager.GetString(StringManager.StringId.AccessSqlException_PermissionDenied));
		}
	}
}
