using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal static class TranslationEmail
{
	private const string ParagraphHtml = "<p style=\"font-family:segoe ui\">{0}</p>";

	private const string ItalicsHtml = "<i>{0}</i>";

	private const string HyperlinkHtml = "<a href=\"{0}\">{1}</a>";

	internal static void SendManualMachineTranslationSingleSuccessEmail(SPListItem item, List<string> recipients)
	{
		SendSuccessEmail("TranslationSuccessEmailSubject", "ManualMachineTranslationSingleSuccessEmail", recipients, item);
	}

	internal static void SendManualMachineTranslationSingleNoContentEmail(SPListItem item, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationSingleNoContentEmail", recipients, item);
	}

	internal static void SendManualMachineTranslationSingleFailureEmail(SPListItem item, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationSingleFailureEmail", recipients, item);
	}

	internal static void SendManualMachineTranslationBulkSuccessEmail(SPList list, List<string> recipients)
	{
		SendSuccessEmail("TranslationSuccessEmailSubject", "ManualMachineTranslationBulkSuccessEmail", recipients, list);
	}

	internal static void SendManualMachineTranslationBulkNoContentEmail(SPList list, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationBulkNoContentEmail", recipients, list);
	}

	internal static void SendManualMachineTranslationBulkFailureEmail(SPList list, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationBulkFailureEmail", recipients, list);
	}

	internal static void SendImportSingleSuccessEmail(SPListItem item, List<string> recipients)
	{
		SendSuccessEmail("TranslationSuccessEmailSubject", "ImportSingleSuccessEmail", recipients, item);
	}

	internal static void SendImportSingleFailureEmail(SPListItem item, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ImportSingleFailureEmail", recipients, item);
	}

	internal static void SendImportBulkSuccessEmail(SPList list, List<string> recipients)
	{
		SendSuccessEmail("TranslationSuccessEmailSubject", "ImportBulkSuccessEmail", recipients, list);
	}

	internal static void SendImportBulkFailureEmail(SPList list, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ImportBulkFailureEmail", recipients, list);
	}

	internal static void SendImportPackageRejectedFailureEmail(SPWeb web, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ImportPackageRejectedFailureEmail", recipients, web);
	}

	internal static void SendExportSingleNoContentEmail(SPListItem item, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationSingleNoContentEmail", recipients, item);
	}

	internal static void SendExportSingleFailureEmail(SPListItem item, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ExportSingleFailureEmail", recipients, item);
	}

	internal static void SendExportBulkNoContentEmail(SPList list, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ManualMachineTranslationBulkNoContentEmail", recipients, list);
	}

	internal static void SendExportBulkFailureEmail(SPList list, List<string> recipients)
	{
		SendFailureEmail("FailureEmailSubject", "ExportBulkFailureEmail", recipients, list);
	}

	internal static void SendExportFolderSuccessEmail(SPFolder folder, SPWeb targetWeb, List<string> recipients)
	{
		CommonUtilities.ConfirmNotNull((object)folder, "folder");
		CommonUtilities.ConfirmNotNull((object)targetWeb, "targetWeb");
		CommonUtilities.ConfirmNotNull((object)recipients, "recipients");
		string url = folder.ParentWeb.Site.MakeFullUrl(folder.ServerRelativeUrl);
		string name = folder.Name;
		SendResultEmailCore("ExportSuccessEmailSubject", "ExportFolderSuccessEmail", recipients, targetWeb, url, name, SendSuccessEmailCore);
	}

	private static void SendSuccessEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPListItem item)
	{
		SendResultEmail(subjectResourceId, bodyResourceId, recipients, item, SendSuccessEmailCore);
	}

	private static void SendFailureEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPListItem item)
	{
		SendResultEmail(subjectResourceId, bodyResourceId, recipients, item, SendFailureEmailCore);
	}

	private static void SendSuccessEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPList list)
	{
		SendResultEmail(subjectResourceId, bodyResourceId, recipients, list, SendSuccessEmailCore);
	}

	private static void SendFailureEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPList list)
	{
		SendResultEmail(subjectResourceId, bodyResourceId, recipients, list, SendFailureEmailCore);
	}

	private static void SendFailureEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPWeb web)
	{
		SendResultEmail(subjectResourceId, bodyResourceId, recipients, web, SendFailureEmailCore);
	}

	private static void SendResultEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPListItem item, Action<string, string, List<string>, SPWeb, string, string> sendResultEmailCore)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)recipients, "recipients");
		string url = CommonUtilities.ConcatUrls(item.Web.Url, item.Url);
		string display = ((!string.IsNullOrWhiteSpace(item.Title)) ? item.Title : item.Name);
		SendResultEmailCore(subjectResourceId, bodyResourceId, recipients, item.Web, url, display, sendResultEmailCore);
	}

	private static void SendResultEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPList list, Action<string, string, List<string>, SPWeb, string, string> sendResultEmailCore)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)recipients, "recipients");
		string url = list.ParentWeb.Site.MakeFullUrl(list.DefaultViewUrl);
		string title = list.Title;
		SendResultEmailCore(subjectResourceId, bodyResourceId, recipients, list.ParentWeb, url, title, sendResultEmailCore);
	}

	private static void SendResultEmail(string subjectResourceId, string bodyResourceId, List<string> recipients, SPWeb web, Action<string, string, List<string>, SPWeb, string, string> sendResultEmailCore)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)recipients, "recipients");
		string url = web.Url;
		string display = ((!string.IsNullOrEmpty(web.Title)) ? web.Title : web.Name);
		SendResultEmailCore(subjectResourceId, bodyResourceId, recipients, web, url, display, sendResultEmailCore);
	}

	private static void SendResultEmailCore(string subjectResourceId, string bodyResourceId, List<string> recipients, SPWeb web, string url, string display, Action<string, string, List<string>, SPWeb, string, string> sendResultEmailCore)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslationEmail.SendResultEmail", 2000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			sendResultEmailCore(subjectResourceId, bodyResourceId, recipients, web, url, display);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SendSuccessEmailCore(string subjectResourceId, string bodyResourceId, List<string> recipients, SPWeb web, string url, string display)
	{
		if (ShouldSendEmail(web, recipients, out var pubWeb, out var cvs))
		{
			string subject = GetSubject(subjectResourceId, pubWeb, cvs);
			string successBody = GetSuccessBody(bodyResourceId, url, display, web.Site);
			SendEmail(web, recipients, subject, successBody);
		}
	}

	private static void SendFailureEmailCore(string subjectResourceId, string bodyResourceId, List<string> recipients, SPWeb web, string url, string display)
	{
		if (ShouldSendEmail(web, recipients, out var pubWeb, out var cvs))
		{
			string subject = GetSubject(subjectResourceId, pubWeb, cvs);
			string failureBody = GetFailureBody(bodyResourceId, url, display, web.Site);
			SendEmail(web, recipients, subject, failureBody);
		}
	}

	private static void SendEmail(SPWeb web, List<string> recipients, string subject, string body)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)recipients, "recipients");
		recipients.Sort();
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			for (int i = 0; i < recipients.Count; i++)
			{
				string text = recipients[i];
				if (!string.IsNullOrWhiteSpace(text) && (i == 0 || text != recipients[i - 1]))
				{
					try
					{
						CommonUtilities.ValidateEmailAddresses(text);
						stringBuilder.Append(text + ";");
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1639311u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationEmail.SendEmail: Failed to validate email address '{0}'.  Address discarded.", text);
					}
				}
			}
			if (stringBuilder.Length != 0)
			{
				SendEmail(web, stringBuilder.ToString(), subject, body);
			}
		}
	}

	private static void SendEmail(SPWeb web, string recipients, string subject, string body)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNullOrEmptyString(recipients, "recipients");
		ULS.SendTraceTag(1639312u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationEmail.SendEmail: Sending email.");
		CommonUtilities.SendEmail(web, recipients, subject, body, "text/html");
	}

	private static bool ShouldSendEmail(SPWeb web, List<string> recipients, out PublishingWeb pubWeb, out CachedVariationSettings cvs)
	{
		pubWeb = null;
		cvs = null;
		if (recipients.Count == 0 || !PublishingWeb.IsPublishingWeb(web))
		{
			return false;
		}
		pubWeb = PublishingWeb.GetPublishingWeb(web);
		if (!pubWeb.IsInVariationHierarchy || pubWeb.IsInVariationSourceHierarchy)
		{
			return false;
		}
		cvs = CachedVariationSettings.CreateVariationSettings(pubWeb.Web.Site);
		return cvs.SendNotificationEmail;
	}

	private static string GetSubject(string subjectResourceId, PublishingWeb pubWeb, CachedVariationSettings cvs)
	{
		return TranslationResources.GetFormattedString(subjectResourceId, pubWeb.Label.Title, CommonUtilities.ConvertToAbsoluteUrl(cvs.RootPublishingWebUrl, pubWeb.Web.Site, true));
	}

	private static string GetSuccessBody(string resourceId, string url, string display, SPSite site)
	{
		string formattedString = TranslationResources.GetFormattedString("SuccessEmailBody", GetTranslationStateUrl(site));
		return GetBodyCore(resourceId, url, display, formattedString);
	}

	private static string GetFailureBody(string resourceId, string url, string display, SPSite site)
	{
		string formattedString = TranslationResources.GetFormattedString("FailureEmailBody", GetVariationsLogUrl(site), GetTranslationStateUrl(site));
		return GetBodyCore(resourceId, url, display, formattedString);
	}

	private static string GetBodyCore(string resourceId, string url, string display, string resultBody)
	{
		string formattedString = TranslationResources.GetFormattedString(resourceId, BuildHyperlinkHtml(url, display));
		string text = TranslationResources.GetString("DoNotRespondEmailBody");
		text = BuildItalicsHtml(text);
		return BuildParagraphHtml(formattedString) + BuildParagraphHtml(resultBody) + BuildParagraphHtml(text);
	}

	private static string BuildParagraphHtml(string paragraph)
	{
		return string.Format(CultureInfo.InvariantCulture, "<p style=\"font-family:segoe ui\">{0}</p>", new object[1] { paragraph });
	}

	private static string BuildItalicsHtml(string text)
	{
		return string.Format(CultureInfo.InvariantCulture, "<i>{0}</i>", new object[1] { text });
	}

	private static string BuildHyperlinkHtml(string url, string display)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2] { url, display });
	}

	private static string GetVariationsLogUrl(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		string url = CommonUtilities.ConvertToAbsoluteUrl(SiteAdminUrls.GetUrl((SiteAdminPages)37, site.RootWeb), site, true);
		string display = TranslationResources.GetString("VariationLogsEmailDisplay");
		return BuildHyperlinkHtml(url, display);
	}

	private static string GetTranslationStateUrl(SPSite site)
	{
		string url = CommonUtilities.ConvertToAbsoluteUrl("Translation Status", site, true);
		string display = TranslationResources.GetString("TranslationStateEmailDisplay");
		return BuildHyperlinkHtml(url, display);
	}
}
