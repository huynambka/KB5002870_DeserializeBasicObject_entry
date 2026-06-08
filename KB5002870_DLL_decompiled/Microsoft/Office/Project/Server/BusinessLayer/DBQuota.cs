using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DBQuota
{
	private enum QuotaState
	{
		UnderQuota,
		WarningLevel,
		OverQuota
	}

	private static class StringIds
	{
		public const string WarningThresholdExceedSubject = "DBQUOTA_WARNING_THRESHOLD_EXCEEDED_SUBJECT";

		public const string WarningThresholdExceedBody = "DBQUOTA_WARNING_THRESHOLD_EXCEEDED_BODY";

		public const string QuotaExceededSubject = "DBQUOTA_QUOTA_EXCEEDED_SUBJECT";

		public const string QuotaExceededBody = "DBQUOTA_QUOTA_EXCEEDED_BODY";
	}

	private const int PercentageDivider = 100;

	private const string SiteUrlPlaceHolder = "{0}";

	private const string HtmlBodyHeader = "<html><body>";

	private const string HtmlBodyFooter = "</body></html>";

	private const string HtmlHyperLinkFormat = "<a href=\"{0}\">{0}</a>";

	private IDBQuotaDal _dal;

	private IDBQuotaState _state;

	private IDBQuotaNotifications _notification;

	private IPSError _error;

	public static DBQuota GetInstance(IPlatformContext context)
	{
		IDBQuotaDal dBQuota = context.Dal.DBQuota;
		IDBQuotaState instance = DBQuotaState.GetInstance(context);
		IDBQuotaNotifications instance2 = ProjectSiteDBQuotaNotifications.GetInstance(context);
		IPSError error = context.Error;
		return new DBQuota(dBQuota, instance, instance2, error);
	}

	protected DBQuota(IDBQuotaDal dal, IDBQuotaState state, IDBQuotaNotifications notification, IPSError error)
	{
		_dal = dal;
		_state = state;
		_notification = notification;
		_error = error;
	}

	public void CheckAndEnforceDatabaseQuota()
	{
		QuotaState quotaState = CurrentQuotaState();
		switch (quotaState)
		{
		case QuotaState.WarningLevel:
			NotifyContacts("DBQUOTA_WARNING_THRESHOLD_EXCEEDED_SUBJECT", "DBQUOTA_WARNING_THRESHOLD_EXCEEDED_BODY", "database is nearing size limit");
			goto case QuotaState.UnderQuota;
		case QuotaState.UnderQuota:
			if (_state.IsServiceDatabaseOverQuota)
			{
				_state.IsServiceDatabaseOverQuota = false;
			}
			break;
		case QuotaState.OverQuota:
			NotifyContacts("DBQUOTA_QUOTA_EXCEEDED_SUBJECT", "DBQUOTA_QUOTA_EXCEEDED_BODY", "database is over size limit");
			if (SPFarm.IsSPO)
			{
				if (!_state.IsServiceDatabaseOverQuota)
				{
					_state.IsServiceDatabaseOverQuota = true;
				}
			}
			else if (_state.IsServiceDatabaseOverQuota)
			{
				_state.IsServiceDatabaseOverQuota = false;
			}
			break;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Did not expect the quota state {0}.", new object[1] { quotaState }));
		}
	}

	private void NotifyContacts(string subjectStringId, string bodyStringId, string notificationReason)
	{
		string projectSiteUrl = _notification.ProjectSiteUrl;
		if (!_notification.TryGetContactEmails(out var emails))
		{
			ULS.SendTraceTag(1927389u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "Failed to find an e-mail for the site owner or secondard contact for site : {0}. E-mail notification was needed because {1}", projectSiteUrl, notificationReason);
		}
		else
		{
			string subject = string.Format(PSResourceManager.PSI.GetString(subjectStringId), projectSiteUrl);
			string body = FormatHtmlEMailBody(PSResourceManager.PSI.GetString(bodyStringId), projectSiteUrl);
			_notification.SendHtmlNotification(subject, body, emails);
		}
	}

	protected string FormatHtmlEMailBody(string bodyFormat, string siteUrl)
	{
		string separator = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{0}</a>", new object[1] { siteUrl });
		IEnumerable<string> values = from text in bodyFormat.Split(new string[1] { "{0}" }, StringSplitOptions.None)
			select SPHttpUtility.HtmlEncode(text);
		return "<html><body>" + string.Join(separator, values) + "</body></html>";
	}

	private QuotaState CurrentQuotaState()
	{
		IDBQuotaSettings databaseQuotaSettings = _dal.GetDatabaseQuotaSettings();
		if (!databaseQuotaSettings.IsEnabled)
		{
			_error.SendTraceTag(1927390u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Database quotas are currently not enabled.");
			return QuotaState.UnderQuota;
		}
		int num = _dal.CurrentDatabaseSizeMB();
		if (num > databaseQuotaSettings.ReadOnlyMegaByteLimit)
		{
			_error.SendTraceTag(1927391u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Database size {0} MB has exceeded read only limt of {1} MB.", num, databaseQuotaSettings.ReadOnlyMegaByteLimit);
			return QuotaState.OverQuota;
		}
		int num2 = databaseQuotaSettings.ReadOnlyMegaByteLimit * databaseQuotaSettings.ReadOnlyWarningThreshold / 100;
		if (num > num2)
		{
			_error.SendTraceTag(1927392u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "Database size {0} MB has exceeded {1}% of the total read only limt of {2} MB.", num, databaseQuotaSettings.ReadOnlyWarningThreshold, databaseQuotaSettings.ReadOnlyMegaByteLimit);
			return QuotaState.WarningLevel;
		}
		return QuotaState.UnderQuota;
	}
}
