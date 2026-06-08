using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Mail;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListNotificationHandler
{
	internal enum NotificationCategory
	{
		Started,
		StartFailed,
		Completed,
		CompletedWithError
	}

	private static Dictionary<NotificationCategory, StringManager.StringId> NotificationCategoryToResourceStringId = new Dictionary<NotificationCategory, StringManager.StringId>
	{
		{
			NotificationCategory.Started,
			StringManager.StringId.ExportToSharePointList_Notification_Started
		},
		{
			NotificationCategory.StartFailed,
			StringManager.StringId.ExportToSharePointList_Notification_StartFailed
		},
		{
			NotificationCategory.Completed,
			StringManager.StringId.ExportToSharePointList_Notification_Completed
		},
		{
			NotificationCategory.CompletedWithError,
			StringManager.StringId.ExportToSharePointList_Notification_CompletedWithError
		}
	};

	private SPWeb m_webForExportApp;

	private SPList m_spListForProgress;

	private StringBuilder m_messagesQueued = new StringBuilder();

	private StringBuilder m_messagesHtmlQueued = new StringBuilder();

	private int m_issuesQueued;

	private string m_email;

	private bool m_isValidEmail;

	private string m_appTitle;

	internal ExportToSharePointListNotificationHandler(SPWeb spWebForExportApp, SPList spListForProgress, string appTitle, string email)
	{
		if (spWebForExportApp != null)
		{
			m_webForExportApp = spWebForExportApp;
			m_spListForProgress = spListForProgress;
			m_email = email;
			m_isValidEmail = IsValidEmail(m_email);
			m_appTitle = appTitle;
			ULS.SendTraceTag(22062083u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler ctor: Notification Handler set for email '{0}' (IsValid '{1}') on SharePoint Web '{2}' to Export the App '{3}'.", m_email, m_isValidEmail, m_webForExportApp.Title, m_appTitle);
		}
		else
		{
			ULS.SendTraceTag(22062084u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListNotificationHandler ctor: No valid web object provided to create Notification Handler.");
		}
	}

	internal void QueueMessages(string category, string title, string description)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0}\t{1}\t\t{2}", new object[3] { category, title, description });
		QueueMessages(message);
		string messageHtml = string.Format(CultureInfo.InvariantCulture, "<tr><td style=\"font-weight:bold\">{0}</td><td>{1}</td><td>{2}</td></tr>", new object[3] { category, title, description });
		QueueHtmlMessages(messageHtml);
		m_issuesQueued++;
	}

	internal void QueueMessages(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(22062085u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.QueueMessages: No valid message passed: '{0}'", message);
		}
		else
		{
			ULS.SendTraceTag(22062086u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.QueueMessages: Message queued: '{0}'", message);
			m_messagesQueued.AppendLine(message);
		}
	}

	internal void QueueHtmlMessages(string messageHtml)
	{
		if (string.IsNullOrEmpty(messageHtml))
		{
			ULS.SendTraceTag(22090689u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.QueueMessages: No valid message passed: '{0}'", messageHtml);
		}
		else
		{
			ULS.SendTraceTag(22090690u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.QueueMessages: Message queued: '{0}'", messageHtml);
			m_messagesHtmlQueued.AppendLine(messageHtml);
		}
	}

	internal void SendNotification(NotificationCategory notificationCategory)
	{
		try
		{
			StringManager.StringId stringIdForNotificationCategory = GetStringIdForNotificationCategory(notificationCategory);
			string resourceString = GetResourceString(stringIdForNotificationCategory, m_appTitle);
			string text = BuildNotificationMessageBody(resourceString);
			ULS.SendTraceTag(22062087u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.SendNotification: Prepared E-mail. Subject:'{0}' Body:'{1}'", resourceString, text);
			string text2 = BuildNotificationMessageHTMLBody(resourceString);
			ULS.SendTraceTag(22090691u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.SendNotification: Prepared HTML E-mail. Subject:'{0}' Body:'{1}'", resourceString, text2);
			if (m_isValidEmail && m_webForExportApp != null)
			{
				ULS.SendTraceTag(22062088u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.SendNotification: Sending E-mail");
				SPUtility.SendEmail(m_webForExportApp, false, false, m_email, resourceString, text2);
				ULS.SendTraceTag(22062089u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.SendNotification: E-mail sent");
			}
			else
			{
				ULS.SendTraceTag(22062090u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.SendNotification: Skip Sending E-mail. No valid e-mail or Web To Export App doesn't exist");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22062091u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListNotificationHandler.SendNotification: Unable to create and send notification with exception");
		}
	}

	private string BuildNotificationMessageBody(string subject)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			ULS.SendTraceTag(22062092u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Subject: '{0}'", subject);
			stringBuilder.AppendLine(subject);
			stringBuilder.AppendLine();
			if (m_webForExportApp != null)
			{
				string resourceString = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_SiteForExport, m_webForExportApp.Title);
				stringBuilder.AppendLine(resourceString);
				ULS.SendTraceTag(22062093u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Web Info: '{0}'", resourceString);
				stringBuilder.AppendLine(m_webForExportApp.Url);
				ULS.SendTraceTag(22090692u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Web Url: '{0}'", m_webForExportApp.Url);
			}
			stringBuilder.AppendLine();
			if (m_issuesQueued > 0)
			{
				string resourceString2 = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_IssuesFoundToExportApp, m_appTitle, m_issuesQueued);
				stringBuilder.AppendLine(resourceString2);
				ULS.SendTraceTag(22062095u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Issue Log Header: '{0}'", resourceString2);
				stringBuilder.AppendLine(m_messagesQueued.ToString());
				ULS.SendTraceTag(22062096u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending List of Issues queued: '{0}'", m_messagesQueued.ToString());
			}
			stringBuilder.AppendLine();
			if (m_spListForProgress != null)
			{
				string resourceString3 = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_ProgressListForExport);
				stringBuilder.AppendLine(resourceString3);
				ULS.SendTraceTag(22090693u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Progress Log list Info: '{0}'", resourceString3);
				string fullUrl = SPUtility.GetFullUrl(m_spListForProgress.ParentWeb.Site, m_spListForProgress.DefaultView.ServerRelativeUrl);
				string text = string.Format(CultureInfo.InvariantCulture, "'{0}': '{1}'", new object[2] { m_spListForProgress.Title, fullUrl });
				stringBuilder.AppendLine(text);
				ULS.SendTraceTag(22090694u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Appending Progress Log list Info: '{0}'", text);
			}
			ULS.SendTraceTag(22062098u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Returning message body built", stringBuilder.ToString());
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22062099u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListNotificationHandler.BuildNotificationMessageBody: Unable to build notification with exception");
			return string.Empty;
		}
	}

	private string BuildNotificationMessageHTMLBody(string subject)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			ULS.SendTraceTag(22090695u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Subject: '{0}'", subject);
			stringBuilder.AppendLine("<html><body>");
			stringBuilder.AppendLine("<b>");
			stringBuilder.AppendLine(subject);
			stringBuilder.AppendLine("</b>");
			stringBuilder.AppendLine("<br>");
			stringBuilder.AppendLine("<br>");
			if (m_webForExportApp != null)
			{
				string resourceString = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_SiteForExport, m_webForExportApp.Title);
				stringBuilder.AppendLine(resourceString);
				ULS.SendTraceTag(22090696u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Web Info: '{0}'", resourceString);
				stringBuilder.AppendLine("<br>");
				string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2] { m_webForExportApp.Url, m_webForExportApp.Title });
				stringBuilder.AppendLine(text);
				ULS.SendTraceTag(22090697u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Web Info: '{0}'", text);
				stringBuilder.AppendLine("<br>");
			}
			stringBuilder.AppendLine("<br>");
			if (m_issuesQueued > 0)
			{
				string resourceString2 = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_IssuesFoundToExportApp, m_appTitle, m_issuesQueued);
				stringBuilder.AppendLine(resourceString2);
				stringBuilder.AppendLine("<br>");
				ULS.SendTraceTag(22090698u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Issue Log Header: '{0}'", resourceString2);
				stringBuilder.AppendLine("<table border=1>");
				stringBuilder.AppendLine(m_messagesHtmlQueued.ToString());
				stringBuilder.AppendLine("</table>");
				ULS.SendTraceTag(22090699u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending List of Issues queued: '{0}'", m_messagesHtmlQueued.ToString());
				stringBuilder.AppendLine("<br>");
			}
			if (m_spListForProgress != null)
			{
				string resourceString3 = GetResourceString(StringManager.StringId.ExportToSharePointList_Notification_ProgressListForExport);
				stringBuilder.AppendLine(resourceString3);
				ULS.SendTraceTag(22090700u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Progress Log list Info: '{0}'", resourceString3);
				string fullUrl = SPUtility.GetFullUrl(m_spListForProgress.ParentWeb.Site, m_spListForProgress.DefaultView.ServerRelativeUrl);
				string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2] { fullUrl, m_spListForProgress.Title });
				stringBuilder.AppendLine(text2);
				ULS.SendTraceTag(22090701u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Appending Progress Log list hyperlink: '{0}'", text2);
			}
			stringBuilder.AppendLine("</body>");
			stringBuilder.AppendLine("</html>");
			ULS.SendTraceTag(22090702u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Returning message body built", stringBuilder.ToString());
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22090703u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListNotificationHandler.BuildNotificationMessageHTMLBody: Unable to build notification with exception");
			return string.Empty;
		}
	}

	internal string GetResourceString(StringManager.StringId stringId, params object[] args)
	{
		try
		{
			return StringManager.GetStringWithUICulture(m_webForExportApp.UICulture, stringId, args);
		}
		catch
		{
			ULS.SendTraceTag(22062100u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListNotificationHandler.GetResourceString: Unable to load string resource for StringId '{0}'", stringId);
			return string.Empty;
		}
	}

	private static StringManager.StringId GetStringIdForNotificationCategory(NotificationCategory notificationCategory)
	{
		return NotificationCategoryToResourceStringId[notificationCategory];
	}

	internal static bool IsValidEmail(string email)
	{
		try
		{
			ULS.SendTraceTag(22062102u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.IsValidEmail: Checking E-mail '{0}'", email);
			MailAddress mailAddress = new MailAddress(email);
			bool flag = !string.IsNullOrEmpty(mailAddress.Address);
			ULS.SendTraceTag(22062103u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.IsValidEmail: E-mail '{0}' Valid:[{1}]", email, flag);
			return flag;
		}
		catch
		{
			ULS.SendTraceTag(22062104u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListNotificationHandler.IsValidEmail: E-mail '{0}' is not a valid e-mail address", email);
			return false;
		}
	}
}
