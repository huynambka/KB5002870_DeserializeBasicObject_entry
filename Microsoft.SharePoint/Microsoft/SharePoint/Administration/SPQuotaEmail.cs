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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006AF RID: 1711
	internal class SPQuotaEmail
	{
		// Token: 0x06004345 RID: 17221 RVA: 0x00213E94 File Offset: 0x00212094
		internal static void SentWarningQuotaEmail(Guid siteId)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException("SiteId cannot be empty");
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendQuotaWarningEmail", TaggingUtilities.ReserveTag(17581384U), TaggingUtilities.ReserveTag(17581385U), TaggingUtilities.ReserveTag(17581386U), SPLogType.Diagnostic, null))
				{
					using (SPSite spsite = new SPSite(siteId))
					{
						SPWeb rootWeb = spsite.RootWeb;
						string outboundMailSenderAddress = spsite.WebApplication.OutboundMailSenderAddress;
						string siteAdministratorEmails = SPQuotaEmail.GetSiteAdministratorEmails(spsite, rootWeb);
						bool flag = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
						CultureInfo languageCulture = rootWeb.LanguageCulture;
						string @string = SPResource.GetString(languageCulture, "QuotaWarningSubjectLine", new object[0]);
						string text;
						bool flag2;
						SPQuotaEmail.GetLanguageDirection(rootWeb, out text, out flag2);
						string text2 = string.Format(languageCulture, "\r\n<HTML DIR='{0}'>\r\n    <BODY>{1}\r\n    <BR/>\r\n    <BR/>\r\n    {2}\r\n    <OL>\r\n        <LI>{3}<A href='{4}'>{4}</A></LI>\r\n        <LI>{5}</LI>\r\n        <LI>{6}</LI>\r\n    </OL>\r\n    <BR/>\r\n    {7}<A href='{8}'>{8}</A>\r\n    <BR/>\r\n    <BR/>\r\n    </BODY>\r\n</HTML>\r\n", new object[]
						{
							text,
							SPResource.GetString(languageCulture, "QuotaWarningEmailMainText", new object[0]),
							SPResource.GetString(languageCulture, "SPOverStorageEmailBodyStepsHeaderCommon", new object[0]),
							SPResource.GetString(languageCulture, "QuotaWarningEmailGoToSiteText", new object[0]),
							SPQuotaEmail.GetAlertsUrl(spsite),
							SPResource.GetString(languageCulture, "SPOverStorageEmailBodyAction2OneDrive", new object[0]),
							SPResource.GetString(languageCulture, "SiteStatusBarLinkTitle", new object[0]),
							SPResource.GetString(languageCulture, "QuotaWarnViewStorageMetrics", new object[0]),
							string.Format(CultureInfo.InvariantCulture, "{0}/_layouts/storman.aspx", new object[] { SPQuotaEmail.GetAlertsUrl(spsite) })
						});
						if (SPGlobal.IsSPO)
						{
							text2 += SPQuotaEmail.GetFooter(languageCulture, false, flag, flag2);
						}
						try
						{
							if (!SPUtility.SendEmail(rootWeb, outboundMailSenderAddress, siteAdministratorEmails.Split(new char[] { ';' }), null, null, @string, new StringDictionary(), text2, new List<AttachedEmailResourceDefinition>(), new List<EmbeddedEmailResourceDefinition>()))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17581387U), "Failed to send warning email. Check ULS logs for error.", null);
								ULS.SendTraceTag(17581388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send storage warning mail");
							}
							else
							{
								spreliabilityMonitor.Success(null);
							}
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17581389U), ex, null);
							ULS.SendTraceTag(17581390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to send storage warning message. Error message: {0}", new object[] { ex.Message });
							throw;
						}
					}
				}
			});
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x00214124 File Offset: 0x00212324
		internal static void SendOverQuotaEmail(Guid siteId, bool isTenantFull = false)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException("SiteId cannot be empty");
			}
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("SendOverQuotaEmailDetailed", TaggingUtilities.ReserveTag(7341792U), TaggingUtilities.ReserveTag(7341793U), TaggingUtilities.ReserveTag(7341794U), SPLogType.Diagnostic, null))
			{
				string contentType = "text/html";
				string[] otherHeaderNames = null;
				string[] otherHeaderValues = null;
				bool useNewQuotaEmail;
				DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out useNewQuotaEmail);
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite = new SPSite(siteId))
						{
							using (SPWeb rootWeb = spsite.RootWeb)
							{
								string outboundMailSenderAddress = spsite.WebApplication.OutboundMailSenderAddress;
								string text = (isTenantFull ? SPQuotaEmail.GetTenantAdminEmails(spsite.SiteSubscription) : SPQuotaEmail.GetSiteAdministratorEmails(spsite, rootWeb));
								bool flag = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
								string text2;
								bool flag2;
								SPQuotaEmail.GetLanguageDirection(rootWeb, out text2, out flag2);
								CultureInfo languageCulture = rootWeb.LanguageCulture;
								string text3;
								string text4;
								if (isTenantFull)
								{
									SPQuotaEmail.GetTenantFullMessage(languageCulture, spsite, useNewQuotaEmail, flag, flag2, out text3, out text4);
								}
								else
								{
									SPQuotaEmail.GetSubjectAndMessageBody(rootWeb, languageCulture, spsite, useNewQuotaEmail, flag, flag2, out text3, out text4);
								}
								text3 += SPQuotaEmail.GetFooter(languageCulture, useNewQuotaEmail, flag, flag2);
								string text5 = string.Format(CultureInfo.InvariantCulture, "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1}; direction:{3};\">{2}</div>", new object[]
								{
									SPResource.GetString(languageCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\''),
									SPResource.GetString(languageCulture, "SPOverQuotaEmailFontSize", new object[0]),
									text3,
									text2
								});
								try
								{
									spsite.Request.SendMail(rootWeb.Url, outboundMailSenderAddress, text, text4, contentType, string.Empty, string.Empty, ref otherHeaderNames, ref otherHeaderValues, false, text5);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(6325589U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.SendOverQuotaEmail: Unmanaged SPRequest.SendMail failed. Error message: {0}", new object[] { ex2.Message });
									monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341795U), ex2, null);
									throw;
								}
							}
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6325590U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPUtility.SendOverQuotaEmail: Cannot send over quota email for site withid {0}; Exception {3}, error message: {1}, stack {2}", new object[]
					{
						siteId,
						ex.Message,
						ex.StackTrace,
						ex.GetType()
					});
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341824U), ex, null);
					throw;
				}
				monitor.Success(null);
			}
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x002142A4 File Offset: 0x002124A4
		internal static string GetSiteAdministratorEmails(SPSite site, SPWeb web)
		{
			List<string> list = new List<string>();
			foreach (object obj in web.SiteAdministrators)
			{
				SPUser spuser = (SPUser)obj;
				if (spuser.IsSiteAdmin && spuser.Email != null)
				{
					list.Add(spuser.Email);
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

		// Token: 0x06004348 RID: 17224 RVA: 0x00214390 File Offset: 0x00212590
		internal static void SendQuotaRequestToSPOAdmin(SPSite site, string from)
		{
			bool flag;
			DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.SPOQuotaNotifications, null, Guid.Empty, out flag);
			string text = string.Empty;
			string text2 = string.Empty;
			string tenantAdminEmails = SPQuotaEmail.GetTenantAdminEmails(site.SiteSubscription);
			string text3;
			bool flag2;
			SPQuotaEmail.GetLanguageDirection(site.RootWeb, out text3, out flag2);
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
			string text4;
			settings.TryGetAdminProperty("PortalUrl", out text4);
			CultureInfo languageCulture;
			string text5;
			using (SPSite tenantAdminSite = SPUtility.GetTenantAdminSite(site.SiteSubscription))
			{
				languageCulture = tenantAdminSite.RootWeb.LanguageCulture;
				text5 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/online/SiteCollections.aspx", new object[]
				{
					tenantAdminSite.RootWeb.Url,
					SPUtility.GetLayoutsFolder(tenantAdminSite.RootWeb)
				});
			}
			try
			{
				if (string.IsNullOrEmpty(from))
				{
					from = site.WebApplication.OutboundMailSenderAddress;
				}
				text = SPResource.GetString(languageCulture, "SPRequestQuotaEmailTitle", new object[0]);
				bool flag3 = SPFarm.Local != null && (SPFarm.Local.IsCNHosted ?? false);
				if (flag)
				{
					StringBuilder stringBuilder = new StringBuilder();
					double num = (double)site.StorageUsed / 1073741824.0;
					double num2 = (double)site.StorageQuota / 1073741824.0;
					string text6 = string.Format(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailBodyMessage", new object[0]), new object[]
					{
						num.ToString("#.##", languageCulture),
						num2.ToString("#.##", languageCulture)
					});
					string text7 = string.Format(languageCulture, HttpUtility.HtmlEncode(SPResource.GetString(languageCulture, "SPRequestQuotaEmailTakeAction1", new object[0])), new object[]
					{
						string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "512323" }),
						"</a>"
					});
					stringBuilder.Append(SPQuotaEmail.GetHeader(languageCulture, flag3, SPResource.GetString(languageCulture, "SPRequestQuotaEmailHeader", new object[0]), false));
					stringBuilder.Append(SPQuotaEmail.GetBodyMessageHtml(languageCulture, flag2, text6, site.Url));
					stringBuilder.Append(SPQuotaEmail.GetActionsHtml(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailActionsSectionTitle", new object[0]), flag2, new string[] { text7 }));
					stringBuilder.Append(SPQuotaEmail.GetActionButtonHtml(languageCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailButtonText", new object[0]), text5, flag2));
					text2 = stringBuilder.ToString();
				}
				else
				{
					string text8 = string.Format(CultureInfo.InvariantCulture, " style='font-size:{0};' ", new object[] { SPResource.GetString(languageCulture, "SPOverQuotaEmailSmallerFontSize", new object[0]) });
					text2 = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(languageCulture, "SPRequestQuotaEmailBody", new object[0]), new object[]
					{
						HttpUtility.HtmlEncode(text4),
						HttpUtility.HtmlEncode(site.Url),
						"<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text5) + "'>",
						"</a>",
						text8
					});
				}
				text2 += SPQuotaEmail.GetFooter(languageCulture, flag, flag3, flag2);
				text2 = string.Format(CultureInfo.InvariantCulture, "<div dir=\"{3}\" style=\"font-family:{0}; font-size:{1};\">{2}</div>", new object[]
				{
					SPResource.GetString(languageCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\''),
					SPResource.GetString(languageCulture, "SPOverQuotaEmailFontSize", new object[0]),
					text2,
					text3
				});
				StringDictionary stringDictionary = new StringDictionary();
				stringDictionary.Add("to", tenantAdminEmails);
				stringDictionary.Add("from", from);
				stringDictionary.Add("subject", text);
				stringDictionary.Add("content-type", "text/html");
				if (SPUtility.SendEmail(site.RootWeb, stringDictionary, text2))
				{
					ULS.SendTraceTag(7341825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully sent storage increase request to admins");
				}
				else
				{
					ULS.SendTraceTag(7341826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send storage increase request to admins");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6387802U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send email to tenant admin of site:{0} .Error message:{1}", new object[]
				{
					site.Url,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x0021481C File Offset: 0x00212A1C
		private static string GetHeader(CultureInfo webCulture, bool isCNHosted, string headerText, bool isOneDriveEmailTemplate)
		{
			return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n            <TD width='580' valign='middle' style=\"padding: 20px 0px 10px; color: rgb(255, 255, 255); font-size: {2}; font-family: {5};\" bgcolor='#00188f'>\r\n                {1}\r\n                <H1 style='padding: 0px; color: rgb(255, 255, 255); line-height: 38px; font-size: {3}; font-weight: {4};'>{0}</H1></TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#00188f'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", new object[]
			{
				HttpUtility.HtmlEncode(headerText),
				isCNHosted ? string.Empty : (isOneDriveEmailTemplate ? "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15_Microsoft_Logo.png' border='0' />" : "\r\n<IMG width='140' height='31' style='padding: 0px;' alt='Office 365' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_W15P2_Office365.png' border='0' />"),
				SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize", new object[0]),
				SPResource.GetString(webCulture, "SPOverStorageEmailHeaderFontSize", new object[0]),
				SPResource.GetString(webCulture, "SPOverStorageEmailHeaderFontWeight", new object[0]),
				SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\'')
			});
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x002148BC File Offset: 0x00212ABC
		private static string GetBodyMessageHtml(CultureInfo webCulture, bool isLeftToRight, string messageText, string messageText2 = "")
		{
			return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n        <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding: 20px 0px 0px 0px; line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n              <P>{0}</P>{1}\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", new object[]
			{
				HttpUtility.HtmlEncode(messageText),
				HttpUtility.HtmlEncode(messageText2),
				SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageFontSize", new object[0]),
				isLeftToRight ? "left" : "right",
				SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\'')
			});
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x00214934 File Offset: 0x00212B34
		private static string GetActionsHtml(CultureInfo webCulture, string sectionTitle, bool isLeftToRight, params string[] actions)
		{
			string text = string.Empty;
			if (actions != null && actions.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text2 in actions)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[] { "<li>", text2, "</li>" });
				}
				text = stringBuilder.ToString();
			}
			return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n  <TBODY>\r\n      <TR>\r\n            <TD width='20'></TD>\r\n            <TD width='580' align='{3}' valign='top' style=\"padding:0px 0px 20px 0px ;line-height: 16px; font-size: {2}; font-family: {4};\"'>\r\n                <P>{0}\r\n                    <ol>\r\n                        {1}\r\n                    </ol>\r\n                </P>\r\n            </TD>\r\n            <TD width='20'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", new object[]
			{
				HttpUtility.HtmlEncode(sectionTitle),
				text,
				SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageFontSize", new object[0]),
				isLeftToRight ? "left" : "right",
				SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\'')
			});
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x00214A14 File Offset: 0x00212C14
		private static string GetActionButtonHtml(CultureInfo webCulture, string buttonText, string buttonUrl, bool isLeftToRight)
		{
			return string.Format(webCulture, "\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0'>\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' >\r\n            </TD>\r\n            <TD  width='100' align='{2}' valign='middle' style='padding: 10px 10px 10px 10px; line-height: 16px;' bgcolor='#00188f'>\r\n                <a href='{1}' title='{0}' style=\"text-decoration: none; color: rgb(249, 249, 249);font-family: {3};\"><center>{0}</center></a>\r\n            </TD>\r\n            <TD width='140' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", new object[]
			{
				HttpUtility.HtmlEncode(buttonText),
				HttpUtility.HtmlEncode(buttonUrl),
				isLeftToRight ? "left" : "right",
				SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\'')
			});
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x00214A78 File Offset: 0x00212C78
		private static string GetFooter(CultureInfo webCulture, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight)
		{
			string text = string.Empty;
			if (SPFarm.Local != null)
			{
				string @string = SPResource.GetString(webCulture, "SPUnmonitoredEmail", new object[0]);
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				if (!isCNHosted)
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "391214" });
					text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "391212" });
					text4 = SPResource.GetString(webCulture, "SPOverQuotaEmailContentFooter", new object[0]);
				}
				else
				{
					text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "391215" });
					text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "391216" });
					text4 = SPResource.GetString(webCulture, "SPOverQuotaEmailContentFooterGallatin", new object[0]);
				}
				if (useNewQuotaEmail)
				{
					text = string.Format(webCulture, "\r\n<br/><br/>\r\n<TABLE width='600' align='center' border='0' cellspacing='0' cellpadding='0' style=\"font-family: {6};\">\r\n    <TBODY>\r\n        <TR>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255);' bgcolor='#e0e0e0'></TD>\r\n            <TD width='480' align='{4}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                <P style='padding: 0px;'>{0}</P>\r\n                <p style='padding: 0px;'><span >{1}</span></p>\r\n            </TD>\r\n            <TD width='120' align='{5}' valign='middle' style='padding: 20px 0px; line-height: 16px;  font-size: {3};' bgcolor='#e0e0e0' colspan='2'>\r\n                {2}\r\n            </TD>\r\n            <TD width='20' valign='middle' style='padding: 20px 0px 0px; color: rgb(255, 255, 255); font-size: {3};' bgcolor='#e0e0e0'></TD>\r\n        </TR>\r\n    </TBODY>\r\n</TABLE>", new object[]
					{
						string.Format(webCulture, @string, new object[] { text2, "</a>", text3, "</a>" }),
						HttpUtility.HtmlEncode(text4),
						(!isCNHosted) ? "\r\n<IMG width='68' height='30' alt='Microsoft' src='http://image.email.microsoftonline.com/lib/fe95157074600c7e7c/m/1/33337_logo_microsoft_black.png' border='0' />" : string.Empty,
						SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize", new object[0]),
						isLeftToRight ? "left" : "right",
						isLeftToRight ? "right" : "left",
						SPResource.GetString(webCulture, "SPOverQuotaEmailFontFamily", new object[0]).Replace('"', '\'')
					});
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat(webCulture, @string, new object[] { text2, "</a>", text3, "</a>" });
					stringBuilder.AppendLine();
					stringBuilder.AppendLine("<br/>");
					stringBuilder.Append(text4);
					text = string.Format(CultureInfo.InvariantCulture, "<span>{0}</span>", new object[] { stringBuilder });
				}
			}
			else
			{
				ULS.SendTraceTag(6325591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to add footer to over quota email. SPFarm.Local is null");
			}
			return text;
		}

		// Token: 0x0600434E RID: 17230 RVA: 0x00214CD0 File Offset: 0x00212ED0
		private static void GetSubjectAndMessageBody(SPWeb rootWeb, CultureInfo webCulture, SPSite site, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight, out string messageBody, out string subject)
		{
			string text = string.Empty;
			string alertsUrl = SPQuotaEmail.GetAlertsUrl(site);
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				alertsUrl,
				SPUtility.GetLayoutsFolder(site)
			});
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/RecycleBin.aspx?lsrc=oqmsg", new object[] { text2 });
			string text4 = string.Format(CultureInfo.InvariantCulture, "{0}/storman.aspx?lsrc=oqmsg", new object[] { text2 });
			double num = (double)site.StorageUsed / 1073741824.0;
			double num2 = (double)site.StorageQuota / 1073741824.0;
			StringBuilder stringBuilder = new StringBuilder();
			if (num2 >= num)
			{
				ULS.SendTraceTag(6325592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot send over quota notification email for site: {0}. error message: disk used ({1}GB) is not greater than disk quota ({2}GB).", new object[] { site.SiteId, num, num2 });
				throw new InvalidOperationException();
			}
			if (rootWeb.WebTemplateId == 21)
			{
				if (useNewQuotaEmail)
				{
					bool flag = num2 >= 1024.0;
					subject = SPResource.GetString(webCulture, "SPOverStorageEmailSubjectOneDrive", new object[0]);
					double num3 = (flag ? (num2 / 1024.0) : num2);
					string text5 = (flag ? SPResource.GetString(webCulture, "SPOverStorageEmailHeaderOneDriveTB", new object[0]) : SPResource.GetString(webCulture, "SPOverStorageEmailHeaderOneDriveGB", new object[0]));
					string text6 = string.Format(webCulture, text5, new object[] { num3.ToString("#", webCulture) });
					string text7 = string.Format(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageOneDrive", new object[0]), new object[0]);
					string text8 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction3OneDrive", new object[0])), new object[]
					{
						string.Format("<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", "511800"),
						"</a>"
					});
					stringBuilder.Append(SPQuotaEmail.GetHeader(webCulture, isCNHosted, text6, true));
					stringBuilder.Append(SPQuotaEmail.GetBodyMessageHtml(webCulture, isLeftToRight, text7, ""));
					stringBuilder.Append(SPQuotaEmail.GetActionsHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyStepsHeaderCommon", new object[0]), isLeftToRight, new string[]
					{
						HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction1OneDrive", new object[0])),
						HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction2OneDrive", new object[0])),
						text8
					}));
					stringBuilder.Append(SPQuotaEmail.GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailButtonTextOneDrive", new object[0]), alertsUrl, isLeftToRight));
				}
				else
				{
					subject = SPResource.GetString(webCulture, "SPOverQuotaEmailTitleOneDrive", new object[0]);
					stringBuilder.Append(SPResource.GetString(webCulture, "SPOverQuotaEmailContentOneDrive", new object[0]));
					text = SPResource.GetString(webCulture, "SPOverQuotaActionSkyDrive", new object[0]);
				}
			}
			else if (useNewQuotaEmail)
			{
				subject = SPResource.GetString(webCulture, "SPOverStorageEmailSubjectOther", new object[0]);
				string text9 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction1Other", new object[0])), new object[]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "511801" }),
					"</a>"
				});
				string text10 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction2Other", new object[0])), new object[]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "511800" }),
					"</a>"
				});
				string text11 = string.Format(webCulture, HttpUtility.HtmlEncode(SPResource.GetString(webCulture, "SPOverStorageEmailBodyAction3Other", new object[0])), new object[]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href=\"https://go.microsoft.com/fwlink/?LinkId={0}\">", new object[] { "511802" }),
					"</a>"
				});
				stringBuilder.Append(SPQuotaEmail.GetHeader(webCulture, isCNHosted, SPResource.GetString(webCulture, "SPOverStorageEmailHeader", new object[0]), false));
				stringBuilder.Append(SPQuotaEmail.GetBodyMessageHtml(webCulture, isLeftToRight, SPResource.GetString(webCulture, "SPOverStorageEmailBodyMessageOther", new object[0]), ""));
				stringBuilder.Append(SPQuotaEmail.GetActionsHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailBodyStepsHeaderCommon", new object[0]), isLeftToRight, new string[] { text9, text10, text11 }));
				stringBuilder.Append(SPQuotaEmail.GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "SPOverStorageEmailButtonTextOther", new object[0]), text4, isLeftToRight));
			}
			else
			{
				subject = SPResource.GetString(webCulture, "SPOverQuotaEmailTitleOther", new object[0]);
				stringBuilder.Append(SPResource.GetString(webCulture, "SPOverQuotaEmailContentOther", new object[0]));
				text = SPResource.GetString(webCulture, "SPOverQuotaActionOther", new object[0]);
			}
			if (!useNewQuotaEmail)
			{
				double num4 = (double)site.StorageUsed / 1048576.0;
				double num5 = (double)site.StorageQuota / 1048576.0;
				stringBuilder.AppendFormat(webCulture, SPResource.GetString(webCulture, "SPOverQuotaEmailContentShared", new object[0]), new object[]
				{
					HttpUtility.HtmlEncode(alertsUrl),
					text,
					"<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text3) + "'>",
					"<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text4) + "'>",
					num4.ToString("#.###", site.RootWeb.Locale),
					num5.ToString("#.###", site.RootWeb.Locale),
					SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize", new object[0]),
					"</a>"
				});
			}
			messageBody = stringBuilder.ToString();
		}

		// Token: 0x0600434F RID: 17231 RVA: 0x002152C4 File Offset: 0x002134C4
		private static void GetTenantFullMessage(CultureInfo webCulture, SPSite site, bool useNewQuotaEmail, bool isCNHosted, bool isLeftToRight, out string messageBody, out string subject)
		{
			StringBuilder stringBuilder = new StringBuilder();
			long num = 1024L;
			double num2 = (double)site.SiteSubscription.DiskUsedMB / 1073741824.0;
			double num3 = (double)site.SiteSubscription.StoragePurchasedMB / (double)num;
			if (useNewQuotaEmail)
			{
				subject = SPResource.GetString(webCulture, "TenantOverStorageEmailSubject", new object[0]);
				string text;
				using (SPSite tenantAdminSite = SPUtility.GetTenantAdminSite(site.SiteSubscription))
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/online/SiteCollections.aspx", new object[]
					{
						tenantAdminSite.RootWeb.Url,
						SPUtility.GetLayoutsFolder(tenantAdminSite.RootWeb)
					});
				}
				string text2 = string.Format(webCulture, SPResource.GetString(webCulture, "TenantOverStorageEmailMessage", new object[0]), new object[]
				{
					num2.ToString("#.##", webCulture),
					num3.ToString("#.##", webCulture)
				});
				stringBuilder.Append(SPQuotaEmail.GetHeader(webCulture, isCNHosted, SPResource.GetString(webCulture, "SPOverStorageEmailHeader", new object[0]), false));
				stringBuilder.Append(SPQuotaEmail.GetBodyMessageHtml(webCulture, isLeftToRight, text2, ""));
				stringBuilder.Append(SPQuotaEmail.GetActionButtonHtml(webCulture, SPResource.GetString(webCulture, "TenantOverStorageEmailButtonText", new object[0]), text, isLeftToRight));
			}
			else
			{
				subject = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailSubject", new object[0]);
				stringBuilder.Append(SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailBody", new object[0]));
				string text3 = SPHttpUtility.HtmlEncode(site.Url);
				string @string = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailActionDelete", new object[] { "<a href='#'>", "</a>" });
				string string2 = SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailActionBuy", new object[] { "<a href='#'>", "</a>", "<a href='#'>", "</a>" });
				stringBuilder.AppendFormat(webCulture, "\r\n<br/>\r\n{0}\r\n<br/>\r\n<b>{1}</b> \r\n<ul>\r\n<li>{2}</li> \r\n<li>{3}</li>\r\n</ul>\r\n<br/>\r\n<br/>\r\n<span style='font-size:{4};'>{5}</span>\r\n<br/>\r\n", new object[]
				{
					text3,
					SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailTakeAction", new object[0]),
					@string,
					string2,
					SPResource.GetString(webCulture, "SPOverQuotaEmailSmallerFontSize", new object[0]),
					SPResource.GetString(webCulture, "TenantOverStoragePurchasedEmailAdminFooter", new object[0])
				});
			}
			messageBody = stringBuilder.ToString();
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x00215538 File Offset: 0x00213738
		internal static string GetTenantAdminEmails(SPSiteSubscription siteSubscription)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetTenantAdminGroupMemberEmails", TaggingUtilities.ReserveTag(7341827U), TaggingUtilities.ReserveTag(7341828U), TaggingUtilities.ReserveTag(7341829U), SPLogType.Diagnostic, null))
			{
				if (siteSubscription == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341830U), "Site subscription is null", null);
					return string.Empty;
				}
				try
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					string text = null;
					settings.TryGetAdminProperty("UserAccountDirectoryPath", out text);
					if (string.IsNullOrEmpty(text))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341831U), string.Format("Property {0} was not found in SPSiteSubscriptionSettings.", "UserAccountDirectoryPath"), null);
						return string.Empty;
					}
					string text2 = string.Format(CultureInfo.InvariantCulture, "LDAP://{0}", new object[] { text });
					using (DirectorySearcher directorySearcher = new DirectorySearcher())
					{
						directorySearcher.PageSize = 1000;
						directorySearcher.SearchScope = SearchScope.OneLevel;
						directorySearcher.ReferralChasing = ReferralChasingOption.All;
						directorySearcher.SearchRoot = new DirectoryEntry(text2);
						directorySearcher.Filter = "(&(objectCategory=group)(msOnline-WellKnownObject=tenantadmins))";
						directorySearcher.PropertiesToLoad.AddRange(new string[] { "distinguishedName" });
						SearchResult searchResult;
						try
						{
							searchResult = directorySearcher.FindOne();
						}
						catch (DirectoryServicesCOMException ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341832U), ex, null);
							return string.Empty;
						}
						if (searchResult == null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341833U), "Failed to find tenant admin group.", null);
							return string.Empty;
						}
						string text3 = searchResult.Properties["distinguishedName"][0].ToString();
						if (string.IsNullOrEmpty(text3))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341834U), "Failed to find tenant admin group distinguished name.", null);
							return string.Empty;
						}
						directorySearcher.Filter = string.Format(CultureInfo.InvariantCulture, "(&(objectCategory=user)(memberOf={0}))", new object[] { text3 });
						directorySearcher.PropertiesToLoad.Clear();
						directorySearcher.PropertiesToLoad.AddRange(new string[] { "mail" });
						using (SearchResultCollection searchResultCollection = directorySearcher.FindAll())
						{
							if (searchResultCollection.Count == 0)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7341835U), "Failed to find tenant admin group members.", null);
								return string.Empty;
							}
							bool flag = true;
							foreach (object obj in searchResultCollection)
							{
								SearchResult searchResult2 = (SearchResult)obj;
								string text4 = string.Empty;
								ResultPropertyValueCollection resultPropertyValueCollection = searchResult2.Properties["mail"];
								if (resultPropertyValueCollection != null && resultPropertyValueCollection.Count > 0)
								{
									text4 = resultPropertyValueCollection[0].ToString();
								}
								if (!string.IsNullOrEmpty(text4))
								{
									if (flag)
									{
										stringBuilder.Append(text4);
										flag = false;
									}
									else
									{
										stringBuilder.AppendFormat(",{0}", text4);
									}
								}
							}
						}
						spreliabilityMonitor.Success(null);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6325593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get emails of tenant admin group members tenant {0}.Error message:{1}", new object[]
					{
						siteSubscription.Id.ToString(),
						ex2.ToString()
					});
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7341836U), ex2, null);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x00215940 File Offset: 0x00213B40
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

		// Token: 0x06004352 RID: 17234 RVA: 0x00215970 File Offset: 0x00213B70
		private static string GetAlertsUrl(SPSite site)
		{
			if (site.WebApplication.UseExternalUrlZoneForAlerts && site.WebApplication.ExternalUrlZone != null)
			{
				SPUrlZone value = site.WebApplication.ExternalUrlZone.Value;
				StringBuilder stringBuilder = new StringBuilder(site.WebApplication.GetResponseUri(value).OriginalString);
				stringBuilder.Append(SPUtilityInternal.GetServerRelUrlFromFullUrl(site.Url));
				return stringBuilder.ToString().TrimEnd(new char[] { '/' });
			}
			return site.Url;
		}
	}
}
