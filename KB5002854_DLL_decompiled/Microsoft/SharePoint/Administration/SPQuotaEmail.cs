using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.DirectoryServices;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPQuotaEmail
{
	internal static void SentWarningQuotaEmail(Guid siteId)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException("SiteId cannot be empty");
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendQuotaWarningEmail", TaggingUtilities.ReserveTag(17581384u), TaggingUtilities.ReserveTag(17581385u), TaggingUtilities.ReserveTag(17581386u), SPLogType.Diagnostic);
			using SPSite sPSite = new SPSite(siteId);
			SPWeb rootWeb = sPSite.RootWeb;
			string outboundMailSenderAddress = sPSite.WebApplication.OutboundMailSenderAddress;
			string siteAdministratorEmails = GetSiteAdministratorEmails(sPSite, rootWeb);
			bool isCNHosted = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
			CultureInfo languageCulture = rootWeb.LanguageCulture;
			string subject = SPResource.GetString(languageCulture, "QuotaWarningSubjectLine");
			GetLanguageDirection(rootWeb, out var direction, out var isLeftToRight);
			string text = string.Format(languageCulture, "\r\n<HTML DIR='{0}'>\r\n    <BODY>{1}\r\n    <BR/>\r\n    <BR/>\r\n    {2}\r\n    <OL>\r\n        <LI>{3}<A href='{4}'>{4}</A></LI>\r\n        <LI>{5}</LI>\r\n        <LI>{6}</LI>\r\n    </OL>\r\n    <BR/>\r\n    {7}<A href='{8}'>{8}</A>\r\n    <BR/>\r\n    <BR/>\r\n    </BODY>\r\n</HTML>\r\n", direction, SPResource.GetString(languageCulture, "QuotaWarningEmailMainText"), SPResource.GetString(languageCulture, "SPOverStorageEmailBodyStepsHeaderCommon"), SPResource.GetString(languageCulture, "QuotaWarningEmailGoToSiteText"), GetAlertsUrl(sPSite), SPResource.GetString(languageCulture, "SPOverStorageEmailBodyAction2OneDrive"), SPResource.GetString(languageCulture, "SiteStatusBarLinkTitle"), SPResource.GetString(languageCulture, "QuotaWarnViewStorageMetrics"), string.Format(CultureInfo.InvariantCulture, "{0}/_layouts/storman.aspx", new object[1] { GetAlertsUrl(sPSite) }));
			if (SPGlobal.IsSPO)
			{
				text += GetFooter(languageCulture, useNewQuotaEmail: false, isCNHosted, isLeftToRight);
			}
			try
			{
				if (!SPUtility.SendEmail(rootWeb, outboundMailSenderAddress, siteAdministratorEmails.Split(';'), null, null, subject, new StringDictionary(), text, new List<AttachedEmailResourceDefinition>(), new List<EmbeddedEmailResourceDefinition>()))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17581387u), "Failed to send warning email. Check ULS logs for error.");
					ULS.SendTraceTag(17581388u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send storage warning mail");
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17581389u), ex);
				ULS.SendTraceTag(17581390u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send storage warning message. Error message: {0}", ex.Message);
				throw;
			}
		});
	}

	internal static void SendOverQuotaEmail(Guid siteId, bool isTenantFull = false)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException("SiteId cannot be empty");
		}
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("SendOverQuotaEmailDetailed", TaggingUtilities.ReserveTag(7341792u), TaggingUtilities.ReserveTag(7341793u), TaggingUtilities.ReserveTag(7341794u), SPLogType.Diagnostic);
		try
		{
			string contentType = "text/html";
			string[] otherHeaderNames = null;
			string[] otherHeaderValues = null;
			DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out var useNewQuotaEmail);
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(siteId);
					using SPWeb sPWeb = sPSite.RootWeb;
					string outboundMailSenderAddress = sPSite.WebApplication.OutboundMailSenderAddress;
					string bstrTo = (isTenantFull ? GetTenantAdminEmails(sPSite.SiteSubscription) : GetSiteAdministratorEmails(sPSite, sPWeb));
					bool isCNHosted = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
					GetLanguageDirection(sPWeb, out var direction, out var isLeftToRight);
					CultureInfo languageCulture = sPWeb.LanguageCulture;
					string subject;
					string messageBody;
					if (isTenantFull)
					{
						GetTenantFullMessage(languageCulture, sPSite, useNewQuotaEmail, isCNHosted, isLeftToRight, out messageBody, out subject);
					}
					else
					{
						GetSubjectAndMessageBody(sPWeb, languageCulture, sPSite, useNewQuotaEmail, isCNHosted, isLeftToRight, out messageBody, out subject);
					}
					messageBody += GetFooter(languageCulture, useNewQuotaEmail, isCNHosted, isLeftToRight);
					string bstrHTMLBody = string.Format(CultureInfo.InvariantCulture, "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1}; direction:{3};\">{2}</div>", SPResource.GetString(languageCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''), SPResource.GetString(languageCulture, "SPOverQuotaEmailFontSize"), messageBody, direction);
					try
					{
						sPSite.Request.SendMail(sPWeb.Url, outboundMailSenderAddress, bstrTo, subject, contentType, string.Empty, string.Empty, ref otherHeaderNames, ref otherHeaderValues, bIncludeFooter: false, bstrHTMLBody);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(6325589u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.SendOverQuotaEmail: Unmanaged SPRequest.SendMail failed. Error message: {0}", ex2.Message);
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341795u), ex2);
						throw;
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6325590u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.SendOverQuotaEmail: Cannot send over quota email for site withid {0}; Exception {3}, error message: {1}, stack {2}", siteId, ex.Message, ex.StackTrace, ex.GetType());
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341824u), ex);
				throw;
			}
			monitor.Success();
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	internal static string GetSiteAdministratorEmails(SPSite site, SPWeb web)
	{
		List<string> list = new List<string>();
		foreach (SPUser siteAdministrator in web.SiteAdministrators)
		{
			if (siteAdministrator.IsSiteAdmin && siteAdministrator.Email != null)
			{
				list.Add(siteAdministrator.Email);
			}
		}
		string text = ((site.Owner != null) ? site.Owner.Email : string.Empty);
		string text2 = ((site.SecondaryContact != null) ? site.SecondaryContact.Email : string.Empty);
		if (!string.IsNullOrEmpty(text) && !list.Contains(text))
		{
			list.Add(text);
		}
		if (!string.IsNullOrEmpty(text2) && !list.Contains(text2))
		{
			list.Add(text2);
		}
		return string.Join(";", list);
	}

	internal static void SendQuotaRequestToSPOAdmin(SPSite site, string from)
	{
		DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out var isEnabled);
		string empty = string.Empty;
		string empty2 = string.Empty;
		string tenantAdminEmails = GetTenantAdminEmails(site.SiteSubscription);
		GetLanguageDirection(site.RootWeb, out var direction, out var isLeftToRight);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
		settings.TryGetAdminProperty("PortalUrl", out string value);
		CultureInfo languageCulture;
		string text;
		using (SPSite sPSite = SPUtility.GetTenantAdminSite(site.SiteSubscription))
		{
			languageCulture = sPSite.RootWeb.LanguageCulture;
			text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/online/SiteCollections.aspx", new object[2]
			{
				sPSite.RootWeb.Url,
				SPUtility.GetLayoutsFolder(sPSite.RootWeb)
			});
		}
		try
		{
			if (string.IsNullOrEmpty(from))
			{
				from = site.WebApplication.OutboundMailSenderAddress;
			}
			empty = SPResource.GetString(languageCulture, "SPRequestQuotaEmailTitle");
			bool isCNHosted = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
			if (isEnabled)
			{
				StringBuilder stringBuilder = new StringBuilder();
				double num = (double)site.StorageUsed / 1073741824.0;
				double num2 = (double)site.StorageQuota / 1073741824.0;
				string messageText = string.Format(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailBodyMessage"), new object[2]
				{
					num.ToString("#.##", languageCulture),
					num2.ToString("#.##", languageCulture)
				});
				string text2 = string.Format(languageCulture, HttpUtility.HtmlEncode(SPResource.GetString(languageCulture, "SPRequestQuotaEmailTakeAction1")), new object[2]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "512323" }),
					"</a>"
				});
				stringBuilder.Append(GetHeader(languageCulture, isCNHosted, SPResource.GetString(languageCulture, "SPRequestQuotaEmailHeader"), isOneDriveEmailTemplate: false));
				stringBuilder.Append(GetBodyMessageHtml(languageCulture, isLeftToRight, messageText, site.Url));
				stringBuilder.Append(GetActionsHtml(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailActionsSectionTitle"), isLeftToRight, text2));
				stringBuilder.Append(GetActionButtonHtml(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailButtonText"), text, isLeftToRight));
				empty2 = stringBuilder.ToString();
			}
			else
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, " style='font-size:{0};' ", new object[1] { SPResource.GetString(languageCulture, "SPOverQuotaEmailSmallerFontSize") });
				empty2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailBody"), HttpUtility.HtmlEncode(value), HttpUtility.HtmlEncode(site.Url), "<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "'>", "</a>", text3);
			}
			empty2 += GetFooter(languageCulture, isEnabled, isCNHosted, isLeftToRight);
			empty2 = string.Format(CultureInfo.InvariantCulture, "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1};\">{2}</div>", SPResource.GetString(languageCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''), SPResource.GetString(languageCulture, "SPOverQuotaEmailFontSize"), empty2, direction);
			StringDictionary stringDictionary = new StringDictionary();
			stringDictionary.Add("to", tenantAdminEmails);
			stringDictionary.Add("from", from);
			stringDictionary.Add("subject", empty);
			stringDictionary.Add("content-type", "text/html");
			if (SPUtility.SendEmail(site.RootWeb, stringDictionary, empty2))
			{
				ULS.SendTraceTag(7341825u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully sent storage increase request to admins");
			}
			else
			{
				ULS.SendTraceTag(7341826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send storage increase request to admins");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6387802u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send email to tenant admin of site:{0} .Error message:{1}", site.Url, ex.ToString());
			throw;
		}
	}

	private static string GetHeader(CultureInfo webCulture, bool isCNHosted, string headerText, bool isOneDriveEmailTemplate)
	{
		return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n            <TD width='580' valign='middle' style=\"padding: 20px 0px 10px; color: rgb(255, 255, 255); font-size: {2}; font-family: {5};\" bgcolor='#00188f'>\r\n                {1}\r\n                <H1 style='padding: 0px; color: rgb(255, 255, 255); line-height: 38px; font-size: {3}; font-weight: {4};'>{0}</H1></TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", HttpUtility.HtmlEncode(headerText), isCNHosted ? string.Empty : (isOneDriveEmailTemplate ? "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15_Microsoft_Logo.png' border='0' />" : "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Office 365' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15P2_Office365.png' border='0' />"), SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize"), SPResource.GetString(webCulture, "SPOverStorageEmailHeaderFontSize"), SPResource.GetString(webCulture, "SPOverStorageEmailHeaderFontWeight"), SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''));
	}

	private static string GetBodyMessageHtml(CultureInfo webCulture, bool isLeftToRight, string messageText, string messageText2 = "")
	{
		return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n        <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding: 20px 0px 0px 0px; line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n              <P>{0}</P>{1}\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", HttpUtility.HtmlEncode(messageText), HttpUtility.HtmlEncode(messageText2), SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageFontSize"), isLeftToRight ? "left" : "right", SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''));
	}

	private static string GetActionsHtml(CultureInfo webCulture, string sectionTitle, bool isLeftToRight, params string[] actions)
	{
		string text = string.Empty;
		if (actions != null && actions.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text2 in actions)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { "<li>", text2, "</li>" });
			}
			text = stringBuilder.ToString();
		}
		return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n      <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding:0px 0px 20px 0px ;line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n                <P>{0}\r\n                    <ol>\r\n                        {1}\r\n                    </ol>\r\n                </P>\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", HttpUtility.HtmlEncode(sectionTitle), text, SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageFontSize"), isLeftToRight ? "left" : "right", SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''));
	}

	private static string GetActionButtonHtml(CultureInfo webCulture, string buttonText, string buttonUrl, bool isLeftToRight)
	{
		return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' >\r\n            </TD>\r\n            <TD  width='100' align='{2}' valign='middle' style='padding: 10px 10px 10px 10px; line-height: 16px;' bgcolor='#00188f'>\r\n                <a href='{1}' title='{0}' style=\"text-decoration: none; color: rgb(249, 249, 249);font-family: {3};\"><center>{0}</center></a>\r\n            </TD>\r\n            <TD width='140' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", HttpUtility.HtmlEncode(buttonText), HttpUtility.HtmlEncode(buttonUrl), isLeftToRight ? "left" : "right", SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''));
	}

	private static string GetFooter(CultureInfo webCulture, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight)
	{
		string result = string.Empty;
		if (SPFarm.Local != null)
		{
			string format = SPResource.GetString(webCulture, "SPUnmonitoredEmail");
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			if (!isCNHosted)
			{
				empty = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "391214" });
				empty2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "391212" });
				empty3 = SPResource.GetString(webCulture, "SPOverQuotaEmailContentFooter");
			}
			else
			{
				empty = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "391215" });
				empty2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "391216" });
				empty3 = SPResource.GetString(webCulture, "SPOverQuotaEmailContentFooterGallatin");
			}
			if (useNewQuotaEmail)
			{
				result = string.Format(webCulture, "\r\n<br/><br/>\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0' style=\"font-family: {6};\">\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#e0e0e0'></TD>\r\n            <TD width='480' align='{4}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                <P style='padding: 0px;'>{0}</P>\r\n                <p style='padding: 0px;'><span >{1}</span></p>\r\n            </TD>\r\n            <TD width='120' align='{5}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                {2}\r\n            </TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255); font-size: {3};' bgcolor='#e0e0e0'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", string.Format(webCulture, format, empty, "</a>", empty2, "</a>"), HttpUtility.HtmlEncode(empty3), (!isCNHosted) ? "\r\n<IMG width='68' height='30' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_logo_microsoft_black.png' border='0' />" : string.Empty, SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize"), isLeftToRight ? "left" : "right", isLeftToRight ? "right" : "left", SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily").Replace('"', '\''));
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(webCulture, format, empty, "</a>", empty2, "</a>");
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("<br/>");
				stringBuilder.Append(empty3);
				result = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[1] { stringBuilder });
			}
		}
		else
		{
			ULS.SendTraceTag(6325591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to add footer to over quota email. SPFarm.Local is null");
		}
		return result;
	}

	private static void GetSubjectAndMessageBody(SPWeb rootWeb, CultureInfo webCulture, SPSite site, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight, out string messageBody, out string subject)
	{
		string text = string.Empty;
		string alertsUrl = GetAlertsUrl(site);
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			alertsUrl,
			SPUtility.GetLayoutsFolder(site)
		});
		string urlAttributeToEncode = string.Format(CultureInfo.InvariantCulture, "{0}/RecycleBin.aspx?lsrc=oqmsg", new object[1] { text2 });
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/storman.aspx?lsrc=oqmsg", new object[1] { text2 });
		double num = (double)site.StorageUsed / 1073741824.0;
		double num2 = (double)site.StorageQuota / 1073741824.0;
		StringBuilder stringBuilder = new StringBuilder();
		if (num2 >= num)
		{
			ULS.SendTraceTag(6325592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send over quota notification email for site: {0}. error message: disk used ({1}GB) is not greater than disk quota ({2}GB).", site.SiteId, num, num2);
			throw new InvalidOperationException();
		}
		if (rootWeb.WebTemplateId == 21)
		{
			if (useNewQuotaEmail)
			{
				bool flag = num2 >= 1024.0;
				subject = SPResource.GetString(webCulture, "SPOverStorageEmailSubjectOneDrive");
				double num3 = (flag ? (num2 / 1024.0) : num2);
				string format = (flag ? SPResource.GetString(webCulture, "SPOverStorageEmailHeaderOneDriveTB") : SPResource.GetString(webCulture, "SPOverStorageEmailHeaderOneDriveGB"));
				string headerText = string.Format(webCulture, format, new object[1] { num3.ToString("#", webCulture) });
				string messageText = string.Format(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageOneDrive"));
				string text4 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction3OneDrive")), new object[2]
				{
					string.Format("<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", "511800"),
					"</a>"
				});
				stringBuilder.Append(GetHeader(webCulture, isCNHosted, headerText, isOneDriveEmailTemplate: true));
				stringBuilder.Append(GetBodyMessageHtml(webCulture, isLeftToRight, messageText));
				stringBuilder.Append(GetActionsHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyStepsHeaderCommon"), isLeftToRight, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction1OneDrive")), HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction2OneDrive")), text4));
				stringBuilder.Append(GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailButtonTextOneDrive"), alertsUrl, isLeftToRight));
			}
			else
			{
				subject = SPResource.GetString(webCulture, "SPOverQuotaEmailTitleOneDrive");
				stringBuilder.Append(SPResource.GetString(webCulture, "SPOverQuotaEmailContentOneDrive"));
				text = SPResource.GetString(webCulture, "SPOverQuotaActionSkyDrive");
			}
		}
		else if (useNewQuotaEmail)
		{
			subject = SPResource.GetString(webCulture, "SPOverStorageEmailSubjectOther");
			string text5 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction1Other")), new object[2]
			{
				string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "511801" }),
				"</a>"
			});
			string text6 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction2Other")), new object[2]
			{
				string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "511800" }),
				"</a>"
			});
			string text7 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction3Other")), new object[2]
			{
				string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[1] { "511802" }),
				"</a>"
			});
			stringBuilder.Append(GetHeader(webCulture, isCNHosted, SPResource.GetString(webCulture, "SPOverStorageEmailHeader"), isOneDriveEmailTemplate: false));
			stringBuilder.Append(GetBodyMessageHtml(webCulture, isLeftToRight, SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageOther")));
			stringBuilder.Append(GetActionsHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyStepsHeaderCommon"), isLeftToRight, text5, text6, text7));
			stringBuilder.Append(GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailButtonTextOther"), text3, isLeftToRight));
		}
		else
		{
			subject = SPResource.GetString(webCulture, "SPOverQuotaEmailTitleOther");
			stringBuilder.Append(SPResource.GetString(webCulture, "SPOverQuotaEmailContentOther"));
			text = SPResource.GetString(webCulture, "SPOverQuotaActionOther");
		}
		if (!useNewQuotaEmail)
		{
			double num4 = (double)site.StorageUsed / 1048576.0;
			double num5 = (double)site.StorageQuota / 1048576.0;
			stringBuilder.AppendFormat(webCulture, SPResource.GetString(webCulture, "SPOverQuotaEmailContentShared"), HttpUtility.HtmlEncode(alertsUrl), text, "<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode) + "'>", "<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text3) + "'>", num4.ToString("#.###", site.RootWeb.Locale), num5.ToString("#.###", site.RootWeb.Locale), SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize"), "</a>");
		}
		messageBody = stringBuilder.ToString();
	}

	private static void GetTenantFullMessage(CultureInfo webCulture, SPSite site, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight, out string messageBody, out string subject)
	{
		StringBuilder stringBuilder = new StringBuilder();
		long num = 1024L;
		double num2 = (double)site.SiteSubscription.DiskUsedMB / 1073741824.0;
		double num3 = (double)site.SiteSubscription.StoragePurchasedMB / (double)num;
		if (useNewQuotaEmail)
		{
			subject = SPResource.GetString(webCulture, "TenantOverStorageEmailSubject");
			string buttonUrl;
			using (SPSite sPSite = SPUtility.GetTenantAdminSite(site.SiteSubscription))
			{
				buttonUrl = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/online/SiteCollections.aspx", new object[2]
				{
					sPSite.RootWeb.Url,
					SPUtility.GetLayoutsFolder(sPSite.RootWeb)
				});
			}
			string messageText = string.Format(webCulture, SPResource.GetString(webCulture, "TenantOverStorageEmailMessage"), new object[2]
			{
				num2.ToString("#.##", webCulture),
				num3.ToString("#.##", webCulture)
			});
			stringBuilder.Append(GetHeader(webCulture, isCNHosted, SPResource.GetString(webCulture, "SPOverStorageEmailHeader"), isOneDriveEmailTemplate: false));
			stringBuilder.Append(GetBodyMessageHtml(webCulture, isLeftToRight, messageText));
			stringBuilder.Append(GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "TenantOverStorageEmailButtonText"), buttonUrl, isLeftToRight));
		}
		else
		{
			subject = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailSubject");
			stringBuilder.Append(SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailBody"));
			string text = SPHttpUtility.HtmlEncode(site.Url);
			string text2 = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailActionDelete", "<a href='#'>", "</a>");
			string text3 = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailActionBuy", "<a href='#'>", "</a>", "<a href='#'>", "</a>");
			stringBuilder.AppendFormat(webCulture, "\r\n<br/>\r\n{0}\r\n<br/>\r\n<b>{1}</b> \r\n<ul>\r\n<li>{2}</li> \r\n<li>{3}</li>\r\n</ul>\r\n<br/>\r\n<br/>\r\n<span style='font-size:{4};'>{5}</span>\r\n<br/>\r\n", text, SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailTakeAction"), text2, text3, SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize"), SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailAdminFooter"));
		}
		messageBody = stringBuilder.ToString();
	}

	internal static string GetTenantAdminEmails(SPSiteSubscription siteSubscription)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetTenantAdminGroupMemberEmails", TaggingUtilities.ReserveTag(7341827u), TaggingUtilities.ReserveTag(7341828u), TaggingUtilities.ReserveTag(7341829u), SPLogType.Diagnostic))
		{
			if (siteSubscription == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341830u), "Site subscription is null");
				return string.Empty;
			}
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				string value = null;
				settings.TryGetAdminProperty("UserAccountDirectoryPath", out value);
				if (string.IsNullOrEmpty(value))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341831u), string.Format("Property {0} was not found in SPSiteSubscriptionSettings.", "UserAccountDirectoryPath"));
					return string.Empty;
				}
				string path = string.Format(CultureInfo.InvariantCulture, "LDAP://{0}", new object[1] { value });
				using DirectorySearcher directorySearcher = new DirectorySearcher();
				directorySearcher.PageSize = 1000;
				directorySearcher.SearchScope = SearchScope.OneLevel;
				directorySearcher.ReferralChasing = ReferralChasingOption.All;
				directorySearcher.SearchRoot = new DirectoryEntry(path);
				directorySearcher.Filter = "(&(objectCategory=group)(msOnline-WellKnownObject=tenantadmins))";
				directorySearcher.PropertiesToLoad.AddRange(new string[1] { "distinguishedName" });
				SearchResult searchResult;
				try
				{
					searchResult = directorySearcher.FindOne();
				}
				catch (DirectoryServicesCOMException ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341832u), ex);
					return string.Empty;
				}
				if (searchResult == null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341833u), "Failed to find tenant admin group.");
					return string.Empty;
				}
				string text = searchResult.Properties["distinguishedName"][0].ToString();
				if (string.IsNullOrEmpty(text))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341834u), "Failed to find tenant admin group distinguished name.");
					return string.Empty;
				}
				directorySearcher.Filter = string.Format(CultureInfo.InvariantCulture, "(&(objectCategory=user)(memberOf={0}))", new object[1] { text });
				directorySearcher.PropertiesToLoad.Clear();
				directorySearcher.PropertiesToLoad.AddRange(new string[1] { "mail" });
				using (SearchResultCollection searchResultCollection = directorySearcher.FindAll())
				{
					if (searchResultCollection.Count == 0)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341835u), "Failed to find tenant admin group members.");
						return string.Empty;
					}
					bool flag = true;
					foreach (SearchResult item in searchResultCollection)
					{
						string text2 = string.Empty;
						ResultPropertyValueCollection resultPropertyValueCollection = item.Properties["mail"];
						if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0)
						{
							text2 = resultPropertyValueCollection[0].ToString();
						}
						if (!string.IsNullOrEmpty(text2))
						{
							if (flag)
							{
								stringBuilder.Append(text2);
								flag = false;
							}
							else
							{
								stringBuilder.AppendFormat(",{0}", text2);
							}
						}
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6325593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get emails of tenant admin group members tenant {0}.Error message:{1}", siteSubscription.Id.ToString(), ex2.ToString());
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341836u), ex2);
			}
		}
		return stringBuilder.ToString();
	}

	internal static void GetLanguageDirection(SPWeb web, out string direction, out bool isLeftToRight)
	{
		direction = "ltr";
		isLeftToRight = true;
		if (web.Locale != null && web.Locale.TextInfo.IsRightToLeft)
		{
			direction = "rtl";
			isLeftToRight = false;
		}
	}

	private static string GetAlertsUrl(SPSite site)
	{
		if (site.WebApplication.UseExternalUrlZoneForAlerts && site.WebApplication.ExternalUrlZone.HasValue)
		{
			SPUrlZone value = site.WebApplication.ExternalUrlZone.Value;
			StringBuilder stringBuilder = new StringBuilder(site.WebApplication.GetResponseUri(value).OriginalString);
			stringBuilder.Append(SPUtilityInternal.GetServerRelUrlFromFullUrl(site.Url));
			return stringBuilder.ToString().TrimEnd('/');
		}
		return site.Url;
	}
}
