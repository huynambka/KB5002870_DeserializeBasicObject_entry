using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileServiceAudienceStatisticsWebPart : UserProfileServiceStatisticsWebPartBase
{
	private bool m_isPartitioned;

	protected string m_strNumAudiences;

	protected string m_strNumAudiencesUncompiled;

	protected string m_strAudienceCompStatus;

	protected string m_strAudienceCompSche;

	protected string m_strAudienceCompTime;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!m_HideWebpart)
		{
			StopProcessingRequestIfNotNeeded();
			writer.WriteLine("<table width=\"100%\" cellspacing='0' cellpadding='0' border='0'>");
			string sectionTitle = StringResourceManager.GetString((LocStringId)7816);
			UserProfileServiceStatisticsWebPartBase.RenderSectionHeader(sectionTitle, writer);
			RenderSectionContents(writer);
			writer.WriteLine("</table>");
		}
	}

	internal override void _LoadStatusAndSettings()
	{
		if (!ProfileAdminPage.CurrentApplicationProxy.CheckAdministrationAccess(UserProfileApplicationAdminRights.ManageAudiences))
		{
			m_HideWebpart = true;
			return;
		}
		SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)ProfileAdminPage.CurrentApplicationProxy);
		m_isPartitioned = partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription && SPContext.Current.Site.WebApplication.IsAdministrationWebApplication;
		SiteContext si = new SiteContext(ProfileAdminPage.CurrentApplicationProxy);
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		checked
		{
			if (m_isPartitioned)
			{
				foreach (SqlSessionSchemaPair profileDatabaseSqlSession in currentApplicationProxy.GetProfileDatabaseSqlSessions())
				{
					int num = 0;
					int num2 = 0;
					using (SqlCommand sqlCommand = new SqlCommand())
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.SetCommandText(profileDatabaseSqlSession.SchemaName, "profile_Admin_GetAudienceStatistics");
						SqlParameter sqlParameter = sqlCommand.Parameters.Add(new SqlParameter("@audienceCount", SqlDbType.Int));
						sqlParameter.Direction = ParameterDirection.Output;
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add(new SqlParameter("@uncompiledAudienceCount", SqlDbType.Int));
						sqlParameter2.Direction = ParameterDirection.Output;
						profileDatabaseSqlSession.Session.ExecuteNonQuery(sqlCommand);
						num += (int)sqlParameter.Value;
						num2 += (int)sqlParameter2.Value;
					}
					m_strNumAudiences = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(num, si, 0);
					m_strNumAudiencesUncompiled = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(num2, si, 0);
				}
			}
			else
			{
				m_strNumAudiences = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(audiences.Count, si, 0);
				m_strNumAudiencesUncompiled = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ToStringWithNumberFormat(AudienceUIGlobal.GetUnCompiledCount(audiences), si, 0);
			}
			if (!ProfileAdminPage.IsTenantAdmin)
			{
				AudienceCompilationJob job = ProfileAdminPage.CurrentApplication.GetJob<AudienceCompilationJob>();
				m_strAudienceCompSche = Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetScheduleString(job);
			}
			bool compileInProgress = audiences.CompileInProgress;
			m_strAudienceCompStatus = _GetCompileStatus(compileInProgress, Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus.Ready);
			m_strAudienceCompTime = _GetCompileTime(compileInProgress, audiences);
		}
	}

	private void RenderSectionContents(HtmlTextWriter writer)
	{
		string text = StringResourceManager.GetString((LocStringId)7817);
		string text2 = StringResourceManager.GetString((LocStringId)7818);
		string text3 = StringResourceManager.GetString((LocStringId)7819);
		string text4 = StringResourceManager.GetString((LocStringId)7820);
		string text5 = StringResourceManager.GetString((LocStringId)7821);
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(text, (TextWriter)writer);
		writer.WriteLine("</td><td>");
		SPHttpUtility.HtmlEncode(m_strNumAudiences, (TextWriter)writer);
		writer.WriteLine("</td></tr>");
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(text2, (TextWriter)writer);
		writer.WriteLine("</td><td>");
		SPHttpUtility.HtmlEncode(m_strNumAudiencesUncompiled, (TextWriter)writer);
		writer.WriteLine("</td></tr>");
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(text3, (TextWriter)writer);
		writer.WriteLine("</td><td>");
		SPHttpUtility.HtmlEncode(m_strAudienceCompStatus, (TextWriter)writer);
		writer.WriteLine("</td></tr>");
		if (!ProfileAdminPage.IsTenantAdmin)
		{
			writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
			SPHttpUtility.HtmlEncode(text4, (TextWriter)writer);
			writer.WriteLine("</td><td>");
			SPHttpUtility.HtmlEncode(m_strAudienceCompSche, (TextWriter)writer);
			writer.WriteLine("</td></tr>");
		}
		writer.Write("<tr class=\"ms-profilebody\"><td height=\"16px\">");
		SPHttpUtility.HtmlEncode(text5, (TextWriter)writer);
		writer.WriteLine("</td><td>");
		SPHttpUtility.HtmlEncode(m_strAudienceCompTime, (TextWriter)writer);
		writer.WriteLine("</td></tr>");
	}

	private static string _GetCompileStatus(bool fIsCompileInProgress, Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.ScheduleTaskStatus status)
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

	private static string _GetCompileTime(bool fIsCompileInProgress, AudienceCollection AudColl)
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

	private static string _DateTimeDisplay(DateTime dt)
	{
		if (Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.IsDateTimeValid(dt))
		{
			SiteInfo siteInfo = SiteInfo.GetSiteInfo();
			return SearchCommon.FormatUTCTimeToTodayYesterdayLong(siteInfo, dt.ToUniversalTime());
		}
		return StringResourceManager.GetString((LocStringId)3479);
	}
}
