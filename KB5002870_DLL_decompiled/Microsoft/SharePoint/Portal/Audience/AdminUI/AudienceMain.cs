using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AudienceMain : ProfileAdminPage
{
	internal const string QueryString_Error = "ErrorText";

	internal const string ID_ACTION = "__PAGEACTION__";

	internal const string ACTION_START = "START";

	internal const string ACTION_STOP = "STOP";

	protected PageLevelError PageLevelError1;

	protected ControlPanelHyperLink lnkStart;

	protected ControlPanelHyperLink lnkStop;

	protected ControlPanelStatusRow seNumAud;

	protected ControlPanelStatusRow seNumUncompiled;

	protected ControlPanelStatusRow seCompStatus;

	protected ControlPanelStatusRow seCompTime;

	protected ControlPanelStatusRow seCompSche;

	protected ControlPanelStatusRow seCompErr;

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			lnkStart.NavigateUrl = "javascript:PostWithAction('" + SPHttpUtility.NoEncode("Audience_Sched.aspx") + "','" + SPHttpUtility.NoEncode("START") + "');";
			lnkStop.NavigateUrl = "javascript:PostWithAction(null,'" + SPHttpUtility.NoEncode("STOP") + "');";
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ErrorText");
			if (value != null && value.Length > 0)
			{
				PageLevelError1.ErrorText = value;
			}
			_ProcessRequestForm();
			_LoadStatusAndSettings();
			((LayoutsPageBase)this).OnLoad(e);
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (Exception ex2)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593443u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceMain.OnLoad(): {0}.", ex2);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterHiddenField((Page)(object)this, "__PAGEACTION__", "");
		string text = "_POSTLINKJS_";
		if (!SPPageContentManager.IsClientScriptBlockRegistered((Page)(object)this, text))
		{
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), text, _GeneratePostLinkJS());
		}
		base.OnPreRender(e);
	}

	private string _GeneratePostLinkJS()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(HttpContext.Current.Request, "ApplicationID");
		string text = "?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", valueCheckType);
		stringBuilder.Append("\r\n\t\t\tfunction PostWithAction(target, action)\r\n\t\t\t{\t\r\n\t\t\t\tif (target == null) \r\n                                {\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__PAGEACTION__") + "\"].value = action; \r\n                                     document.forms[0].submit();\r\n                                }\r\n                                else\r\n                                {\r\n\r\n                                     document.forms[0].elements[\"" + SPHttpUtility.NoEncode("__PAGEACTION__") + "\"].value = action; \r\n                                     " + ((Control)(object)this).Page.ClientScript.GetPostBackEventReference(new PostBackOptions((Control)(object)this, string.Empty, "Audience_Sched.aspx" + text, autoPostBack: false, requiresJavaScriptProtocol: false, trackFocus: false, clientSubmit: true, performValidation: false, string.Empty)) + ";\r\n                                }\r\n\t\t\t}\r\n            ");
		return stringBuilder.ToString();
	}

	private void _ProcessRequestForm()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "__PAGEACTION__", (SPRequestParameterSource)1);
		string text;
		if (value != null && (text = value.Trim()) != null && text == "STOP")
		{
			Stop();
		}
	}

	private void Stop()
	{
		if (!((SPPersistedObject)(object)ProfileAdminPage.CurrentApplicationProxy != (SPPersistedObject)null))
		{
			return;
		}
		try
		{
			SPUtility.ValidateFormDigest();
			using SqlCommand sqlCommand = new SqlCommand();
			string dbSchema;
			SqlSession profileDatabaseSqlSession = ProfileAdminPage.CurrentApplicationProxy.GetProfileDatabaseSqlSession(ProfileAdminPage.CurrentPartitionId, out dbSchema);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "orgle_job_stop");
			profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593444u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceMain.Stop(): {0}.", ex);
		}
	}

	private void _LoadStatusAndSettings()
	{
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		bool compileInProgress = audiences.CompileInProgress;
		SiteContext currentSiteContext = ProfileAdminPage.CurrentSiteContext;
		Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus scheduleTaskStatus = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus.Unknown;
		uint num = 0u;
		seNumAud.Value1 = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(audiences.Count, currentSiteContext, 0);
		seNumUncompiled.Value1 = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(AudienceUIGlobal.GetUnCompiledCount(audiences), currentSiteContext, 0);
		seCompTime.Value1 = _GetCompileTime(compileInProgress, audiences);
		AudienceCompilationJob job = ProfileAdminPage.CurrentApplication.GetJob<AudienceCompilationJob>();
		seCompSche.Value1 = Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetScheduleString(job);
		seCompStatus.Value1 = _GetCompileStatus(compileInProgress, Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus.Ready);
		seCompSche.Value1NavigateUrl = "Audience_Sched.aspx";
		if (num != 0)
		{
			seCompErr.Value1LocId = (LocStringId)2951;
			seCompErr.Value1Color = "red";
		}
		else if (audiences.LastCompileError == null || audiences.LastCompileError.Trim().Length == 0)
		{
			seCompErr.Value1 = StringResourceManager.GetString((LocStringId)2766);
		}
		else
		{
			seCompErr.Value1 = audiences.LastCompileError;
			seCompErr.Value1Color = "red";
		}
		lnkStart.Visible = scheduleTaskStatus != Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus.Running && !compileInProgress;
		lnkStop.Visible = !lnkStart.Visible;
	}

	private string _GetCompileStatus(bool fIsCompileInProgress, Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus status)
	{
		if (fIsCompileInProgress)
		{
			return StringResourceManager.GetString((LocStringId)2758);
		}
		if (Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus.Running == status)
		{
			return StringResourceManager.GetString((LocStringId)2759);
		}
		return StringResourceManager.GetString((LocStringId)2757);
	}

	private string _GetCompileTime(bool fIsCompileInProgress, AudienceCollection AudColl)
	{
		string text = null;
		if (fIsCompileInProgress)
		{
			DateTime lastCompileStartTime = AudColl.LastCompileStartTime;
			text = _DateTimeDisplay(lastCompileStartTime);
			if (!Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.IsDateTimeValid(lastCompileStartTime))
			{
				return text;
			}
			return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2761), new object[1] { text });
		}
		DateTime lastCompileFinishTime = AudColl.LastCompileFinishTime;
		text = _DateTimeDisplay(lastCompileFinishTime);
		if (!Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.IsDateTimeValid(lastCompileFinishTime))
		{
			return text;
		}
		return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2762), new object[1] { text });
	}

	private string _DateTimeDisplay(DateTime dtInUTC)
	{
		if (Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.IsDateTimeValid(dtInUTC))
		{
			SiteInfo siteInfo = SiteInfo.GetSiteInfo();
			return siteInfo.FormatShortDateAndTimeFromUniversalTime(dtInUTC);
		}
		return StringResourceManager.GetString((LocStringId)2763);
	}
}
