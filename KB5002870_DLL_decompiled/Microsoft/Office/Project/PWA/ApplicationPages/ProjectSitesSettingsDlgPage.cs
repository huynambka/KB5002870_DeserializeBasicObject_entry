using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ProjectSitesSettingsDlgPage : PJWebPage, ICallbackEventHandler
{
	protected byte autoCreateWeb;

	protected bool syncTasksToTaskList;

	private string _callbackResult;

	private WebAdminDataSet dsCurrentProjectSiteSettings;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ProjectSitesSettingsDlg;
		}
	}

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsCallback)
		{
			RegisterCallbackHandler();
		}
		dsCurrentProjectSiteSettings = base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings();
		WebAdminDataSet.WebAdminRow webAdminRow = dsCurrentProjectSiteSettings.WebAdmin[0];
		autoCreateWeb = webAdminRow.WADMIN_AUTO_CREATE_SUBWEBS;
		syncTasksToTaskList = Convert.ToBoolean(webAdminRow.WADMIN_SYNC_TASKS_TO_TASKLIST, CultureInfo.InvariantCulture);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}

	public override void RaiseCallbackEvent(string eventArgument)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			_callbackResult = ((Exception)(object)ex2).Message;
			return;
		}
		if (!TryParse(eventArgument, out var createWeb, out var syncTasks))
		{
			return;
		}
		try
		{
			WebAdminDataSet.WebAdminRow webAdminRow = dsCurrentProjectSiteSettings.WebAdmin[0];
			webAdminRow.WADMIN_AUTO_CREATE_SUBWEBS = createWeb;
			webAdminRow.WADMIN_SYNC_TASKS_TO_TASKLIST = syncTasks;
			PJUtility.SendTraceTag(6574305u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "ProjectSitesSettingsDialog: Attempt to update Project Sites settings to: createWeb={0}, syncTasks={1}", createWeb, syncTasks);
			base.PjContext.PSI.PWAWebService.AdminUpdateServerConfigSettings(dsCurrentProjectSiteSettings);
			_callbackResult = "success";
			PJUtility.SendTraceTag(6574306u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "ProjectSitesSettingsDialog: Project Sites settings have been updated to: createWeb={0}, syncTasks={1}, syncUsers={2}", createWeb, syncTasks);
		}
		catch (SoapException ex3)
		{
			PJUtility.SendTraceTag(6574307u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "ProjectSitesSettingsDialog: An exception occurred while updating the Project Sites settings: {0}", ex3.ToString());
			PSClientError pSClientError = new PSClientError(ex3);
			if (!pSClientError.HasErrors)
			{
				return;
			}
			PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
			for (int i = 0; i < allGeneralErrors.Length; i++)
			{
				switch (allGeneralErrors[i].ErrId)
				{
				case PSErrorID.GeneralDalDatabaseIsReadOnly:
					_callbackResult = PJUtility.GetLocalizedString("UPDATE_FAILED_DATABASE_IS_READONLY");
					break;
				case PSErrorID.GeneralSecurityAccessDenied:
					_callbackResult = PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED");
					break;
				default:
					_callbackResult = HttpUtility.HtmlEncode("\n" + allGeneralErrors[i].ErrId.ToString() + "\n");
					break;
				}
			}
		}
	}

	private void RegisterCallbackHandler()
	{
		string text = "ProjectSitesSettings";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, "\r\n\r\nvar ServerCall = {};\r\nServerCall.UpdateSettings = function (args, context)\r\n{\r\n" + ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "args", "ServerCallback.OnUpdateSettingsSuccess", "context", useAsync: true) + "}\r\n\r\n");
	}

	public override string GetCallbackResult()
	{
		return _callbackResult;
	}

	internal static bool TryParse(string eventArgument, out byte createWeb, out byte syncTasks)
	{
		bool result = true;
		createWeb = 0;
		syncTasks = 0;
		if (!string.IsNullOrEmpty(eventArgument) && eventArgument.Length == 2)
		{
			switch (eventArgument[0])
			{
			case '0':
				createWeb = 0;
				break;
			case '1':
				createWeb = 1;
				break;
			case '2':
				createWeb = 2;
				break;
			default:
				result = false;
				break;
			}
			switch (eventArgument[1])
			{
			case '0':
				syncTasks = 0;
				break;
			case '1':
				syncTasks = 1;
				break;
			default:
				result = false;
				break;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}
}
