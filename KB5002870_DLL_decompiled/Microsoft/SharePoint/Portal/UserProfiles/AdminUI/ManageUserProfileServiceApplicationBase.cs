using System;
using System.Drawing;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManageUserProfileServiceApplicationBase : ProfileAdminPage
{
	internal const string ID_ACTION = "__PAGEACTION__";

	internal const string ACTION_START = "START";

	internal const string ACTION_STOP = "STOP";

	internal const string JobIdQueryString = "JobId";

	protected LabelLoc lblProxyError;

	private string m_applicationId = string.Empty;

	internal string ApplicationId
	{
		get
		{
			if (string.IsNullOrEmpty(m_applicationId) && (SPPersistedObject)null != (SPPersistedObject)(object)ProfileAdminPage.CurrentApplication)
			{
				m_applicationId = ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Id.ToString();
			}
			return m_applicationId;
		}
		set
		{
			m_applicationId = value;
		}
	}

	protected void SetPageStrings()
	{
		ApplicationId = SPRequestParameterUtility.GetValueCheckType<Guid>(HttpContext.Current.Request, "ApplicationID");
		string text = (((SPPersistedObject)(object)ProfileAdminPage.CurrentApplication != (SPPersistedObject)null) ? ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Name : string.Empty);
		PageTitle1.EncodedText += SPHttpUtility.HtmlEncode(text);
		PageHeader1.EncodedText += SPHttpUtility.HtmlEncode(text);
	}

	protected override void OnPreRender(EventArgs e)
	{
		string text = "__appendapplicationidandnavigate__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, _AppendApplicationIdAndNavigateJS());
		}
		if (!ProfileAdminPage.IsTenantAdmin && !ProfileAdminPage.CurrentApplicationProxy.IsUpscaleILMUsed)
		{
			string text2 = "___appendjobidandnavigatetojobscheduler__";
			if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text2))
			{
				SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text2, _AppendJobIdAndNavigateToJobSchedulerJS());
			}
		}
		string text3 = "__appendapplicationidandsetpermissions__";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text3))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text3, _AppendApplicationIdAndOpenPermissionsDialogJS());
		}
		SPPageContentManager.RegisterHiddenField((Page)(object)this, "__PAGEACTION__", "");
		string text4 = "_POSTLINKJS_";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text4))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text4, _GeneratePostLinkJS());
		}
		base.OnPreRender(e);
	}

	protected void TestProxyConnection()
	{
		if ((!ProfileAdminPage.IsTenantAdmin && (SPPersistedObject)(object)UserProfileApplicationProxy.GetProxy(ProfileAdminPage.CurrentApplication) == (SPPersistedObject)null) || (SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy == (SPPersistedObject)null)
		{
			lblProxyError.TextLocId = (LocStringId)8054;
			lblProxyError.ForeColor = Color.Red;
		}
	}

	private string _GeneratePostLinkJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = "?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ApplicationId);
		stringBuilder.Append("\r\n\t\t\tfunction PostWithAction(target, action)\r\n\t\t\t{\t\r\n\t\t\t\tif (target == null) \r\n                                {\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__PAGEACTION__") + "\"].value = action; \r\n                                     document.forms[0].submit();\r\n                                }\r\n                                else\r\n                                {\r\n                                    document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__PAGEACTION__") + "\"].value = action; \r\n                                     " + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(new PostBackOptions((Control)(object)this, string.Empty, "Audience_Sched.aspx" + text, autoPostBack: false, requiresJavaScriptProtocol: false, trackFocus: false, clientSubmit: true, performValidation: false, string.Empty)) + ";\r\n                                }\r\n\t\t\t}\r\n            ");
		return stringBuilder.ToString();
	}

	private string _AppendApplicationIdAndNavigateJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n\t\t\tfunction AppendApplicationIdAndNavigate(url)\r\n\t\t\t{\r\n                            window.location = url + \"" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ApplicationId) + "\";\r\n\t\t\t}\r\n            ");
		return stringBuilder.ToString();
	}

	private static string _AppendJobIdAndNavigateToJobSchedulerJS()
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		if (currentApplicationProxy.IsUpscaleILMUsed)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		Guid guid = Guid.Empty;
		if (!currentApplicationProxy.NoILMUsed)
		{
			UserProfileImportJob job = ProfileAdminPage.CurrentApplication.GetJob<UserProfileImportJob>();
			if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
			{
				guid = ((SPPersistedObject)job).Id;
			}
		}
		else
		{
			UserProfileADImportJob job2 = ProfileAdminPage.CurrentApplication.GetJob<UserProfileADImportJob>();
			if ((SPPersistedObject)(object)job2 != (SPPersistedObject)null)
			{
				guid = ((SPPersistedObject)job2).Id;
			}
		}
		stringBuilder.Append("\r\n\t\t\tfunction AppendJobIdAndNavigateToJobScheduler(url)\r\n\t\t\t{\r\n                            window.location = url + \"" + SPHttpUtility.UrlKeyValueEncode("JobId", guid.ToString()) + "\";\r\n\t\t\t}\r\n            ");
		return stringBuilder.ToString();
	}

	private string _AppendApplicationIdAndOpenPermissionsDialogJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                        function DoSetPermissions(url)\r\n                        {\r\n                            EnsureScriptFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog', function () {\r\n                                var permissionDialogOptions = {width:550, height:450};\r\n                                SP.UI.ModalDialog.commonModalDialogOpen(url + \"" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ApplicationId) + "\", \r\n                                    permissionDialogOptions, \r\n                                    DialogCallback, \r\n                                    null);\r\n                            });\r\n                        }\r\n\r\n                        function DialogCallback(dialogResult, returnValue)\r\n                        {       \r\n                        }\r\n\r\n            ");
		return stringBuilder.ToString();
	}

	private void RegisterLinkJavascript(Guid siteId, Guid listId, string functionName)
	{
		//IL_00b1: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if (siteId == Guid.Empty || listId == Guid.Empty)
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				SPList val2 = rootWeb.Lists[listId];
				string text = rootWeb.Url + val2.DefaultViewUrl;
				string text2 = "function " + functionName + "() { window.location.href = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'; }";
				SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "__" + functionName + "__", text2);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(964128119u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ManageUserProfileServiceApplication: Failed to load Links list location ({0}), may not exist: {1}.", listId.ToString(), ex2);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(964128120u, ULSCat.msoulscat_SPS_UserProfiles, ex3, "ManageUserProfileServiceApplication: Failed to load Links list location ({0}).", listId.ToString());
		}
	}
}
