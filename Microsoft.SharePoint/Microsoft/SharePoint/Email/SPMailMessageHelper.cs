using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x0200153C RID: 5436
	internal static class SPMailMessageHelper
	{
		// Token: 0x0600DE39 RID: 56889 RVA: 0x00576320 File Offset: 0x00574520
		internal static CultureInfo GetBestMatchCultureInfoForUser(SPWeb web, SPUser user)
		{
			List<string> list = new List<string>();
			foreach (object obj in SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
			{
				SPLanguage splanguage = (SPLanguage)obj;
				if (splanguage.LCID >= 0)
				{
					try
					{
						CultureInfo cultureInfo = new CultureInfo(splanguage.LCID);
						list.Add(cultureInfo.Name);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(20735818U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.GetBestMatchCultureInfoForUser: exception for language.LCID {0}", new object[] { splanguage.LCID });
					}
				}
			}
			List<string> list2 = new List<string>();
			if (user != null)
			{
				foreach (object obj2 in user.LanguageSettings.PreferredDisplayLanguagesNoClient)
				{
					SPLanguage splanguage2 = (SPLanguage)obj2;
					if (splanguage2.LCID >= 0)
					{
						try
						{
							CultureInfo cultureInfo2 = new CultureInfo(splanguage2.LCID);
							list2.Add(cultureInfo2.Name);
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(20735819U, SPMailMessageHelper.EmailUlsCategory, ex2, "SPMailMessageHelper.GetBestMatchCultureInfoForUser: exception for language.LCID {0}", new object[] { splanguage2.LCID });
						}
					}
				}
			}
			CultureInfo cultureInfo3 = new CultureInfo((int)web.Language);
			string text;
			if (SPLanguageSettings.TryDetermineLanguage(list.ToArray(), list2.ToArray(), out text))
			{
				cultureInfo3 = new CultureInfo(text);
			}
			return cultureInfo3;
		}

		// Token: 0x0600DE3A RID: 56890 RVA: 0x005764DC File Offset: 0x005746DC
		internal static CultureInfo GetEmailCultureForRecipient(SPWeb web, string recipientAddress)
		{
			SPUser spuser = null;
			SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, recipientAddress, SPPrincipalType.User, SPPrincipalSource.All, null, true);
			if (spprincipalInfo != null)
			{
				try
				{
					spuser = web.AllUsers[spprincipalInfo.LoginName];
				}
				catch (SPException)
				{
					spuser = null;
				}
			}
			return SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, spuser);
		}

		// Token: 0x0600DE3B RID: 56891 RVA: 0x0057652C File Offset: 0x0057472C
		private static string GetImageContentTypeFromExtension(string fileExtension)
		{
			string text = SPUtility.GetMimeTypeFromExtension(fileExtension);
			if (string.IsNullOrEmpty(text) || !text.StartsWith("image", StringComparison.OrdinalIgnoreCase))
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600DE3C RID: 56892 RVA: 0x0057655C File Offset: 0x0057475C
		internal static Stream CreateImageStreamFromLayoutsFolder(string imageFilename, out string imageContentType)
		{
			imageContentType = null;
			if (string.IsNullOrEmpty(imageFilename))
			{
				return null;
			}
			Stream stream = null;
			try
			{
				imageContentType = SPMailMessageHelper.GetImageContentTypeFromExtension(Path.GetExtension(imageFilename));
				if (!string.IsNullOrEmpty(imageContentType))
				{
					if (SPMailMessageHelper.CachedLayoutsImages.ContainsKey(imageFilename))
					{
						stream = new MemoryStream(SPMailMessageHelper.CachedLayoutsImages[imageFilename]);
					}
					else
					{
						string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\images", SPUtility.ContextCompatibilityLevel);
						string text = Path.Combine(versionedGenericSetupPath, imageFilename);
						FileInfo fileInfo = new FileInfo(text);
						using (FileStream fileStream = fileInfo.OpenRead())
						{
							int num = (int)fileStream.Length;
							byte[] array = new byte[num];
							fileStream.Read(array, 0, num);
							stream = new MemoryStream(array);
							SPMailMessageHelper.CachedLayoutsImages[imageFilename] = array;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(8983374U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.CreateImageStreamFromLayoutsFolder: imageStream not added for image {0}", new object[] { imageFilename });
				imageContentType = string.Empty;
			}
			return stream;
		}

		// Token: 0x0600DE3D RID: 56893 RVA: 0x0057666C File Offset: 0x0057486C
		internal static Stream AddImageAttachmentFromLayoutsFolder(string imageFilename, string imageContentId, List<EmbeddedAttachment> embeddedAttachments)
		{
			string text;
			Stream stream = SPMailMessageHelper.CreateImageStreamFromLayoutsFolder(imageFilename, out text);
			if (stream != null)
			{
				embeddedAttachments.Add(new EmbeddedAttachment(stream, imageContentId, text));
			}
			return stream;
		}

		// Token: 0x0600DE3E RID: 56894 RVA: 0x00576694 File Offset: 0x00574894
		internal static Stream AddImageAttachmentFromContentDatabase(string imageUrl, string imageContentId, List<EmbeddedAttachment> embeddedAttachments)
		{
			if (string.IsNullOrEmpty(imageUrl))
			{
				return null;
			}
			Stream stream = null;
			string text = string.Empty;
			try
			{
				using (SPSite spsite = new SPSite(imageUrl))
				{
					if (SPContext.Current == null || spsite.SiteSubscription == null || spsite.SiteSubscription.Id == SPContext.Current.Site.SiteSubscription.Id)
					{
						using (SPWeb spweb = spsite.OpenWeb())
						{
							Uri uri = new Uri(imageUrl);
							SPFile file = spweb.GetFile(uri.AbsolutePath);
							text = SPMailMessageHelper.GetImageContentTypeFromExtension(Path.GetExtension(file.Name));
							if (!string.IsNullOrEmpty(text))
							{
								using (Stream stream2 = file.OpenBinaryStream())
								{
									stream = new MemoryStream();
									stream2.CopyTo(stream);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
				stream = null;
				text = string.Empty;
			}
			if (stream != null)
			{
				embeddedAttachments.Add(new EmbeddedAttachment(stream, imageContentId, text));
			}
			return stream;
		}

		// Token: 0x0600DE3F RID: 56895 RVA: 0x005767B8 File Offset: 0x005749B8
		internal static Stream AddImageAttachmentFromWebRequest(string imageUrl, string imageContentId, List<EmbeddedAttachment> embeddedAttachments)
		{
			Uri uri;
			if (string.IsNullOrEmpty(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.RelativeOrAbsolute, out uri))
			{
				return null;
			}
			Stream stream = null;
			string text = string.Empty;
			try
			{
				WebRequest webRequest = SPWebRequest.SafeCreate(uri, SPContext.Current);
				webRequest.Credentials = CredentialCache.DefaultCredentials;
				webRequest.Timeout = 5000;
				using (WebResponse response = webRequest.GetResponse())
				{
					using (Stream responseStream = response.GetResponseStream())
					{
						if (response.ContentType.StartsWith("image", StringComparison.OrdinalIgnoreCase))
						{
							text = response.ContentType;
							stream = new MemoryStream();
							responseStream.CopyTo(stream);
							if (stream.Length == 0L)
							{
								stream.Dispose();
								stream = null;
								text = string.Empty;
							}
						}
					}
				}
			}
			catch (Exception)
			{
				stream = null;
				text = string.Empty;
			}
			if (stream != null)
			{
				embeddedAttachments.Add(new EmbeddedAttachment(stream, imageContentId, text));
			}
			return stream;
		}

		// Token: 0x0600DE40 RID: 56896 RVA: 0x005768BC File Offset: 0x00574ABC
		internal static void SendMailMessage(SPSite site, MailMessage mailMessage, bool useEws = false)
		{
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
			{
				SPMailMessageHelper.SendMailMessage(spsmtpClient, mailMessage, useEws);
			}
		}

		// Token: 0x0600DE41 RID: 56897 RVA: 0x005768F4 File Offset: 0x00574AF4
		internal static void SendMailMessage(SPWebApplication webApp, MailMessage mailMessage, bool useEws = false)
		{
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(webApp))
			{
				SPMailMessageHelper.SendMailMessage(spsmtpClient, mailMessage, useEws);
			}
		}

		// Token: 0x0600DE42 RID: 56898 RVA: 0x0057692C File Offset: 0x00574B2C
		internal static void SendMailMessage(SPSmtpClient smtpClient, MailMessage mailMessage, bool useEws)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMailMessageHelper.SendMailMessage", TaggingUtilities.ReserveTag(8732943U), TaggingUtilities.ReserveTag(8732944U), TaggingUtilities.ReserveTag(8732945U), SPLogType.Diagnostic, null))
			{
				SPMailMessageHelper.ResetAttachmentStreams(mailMessage);
				if (useEws && SPMailMessageHelper.ShouldSendViaEws(mailMessage, null, true))
				{
					SPMailMessageHelper.CreateHeaders(mailMessage);
					bool flag = false;
					bool flag2 = SPMailMessageHelper.TrySendMailViaDelegateControl(smtpClient.Site, mailMessage, out flag, null, false);
					if (!flag2)
					{
						if (flag)
						{
							ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836618U), SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailMessage: Falling back to SMTP.");
							SPMailMessageHelper.ResetAttachmentStreams(mailMessage);
							try
							{
								smtpClient.Send(mailMessage);
								spreliabilityMonitor.Success(null);
								goto IL_011F;
							}
							catch (Exception ex)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732948U), ex, null);
								throw;
							}
						}
						string text = "Failed to send an email using EWS and fallback to SMTP is false.";
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836619U), SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, text);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732951U), text, null);
						throw new InvalidOperationException(text);
					}
					spreliabilityMonitor.Success(null);
				}
				else
				{
					try
					{
						smtpClient.Send(mailMessage);
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732952U), ex2, null);
						throw;
					}
				}
				IL_011F:;
			}
		}

		// Token: 0x0600DE43 RID: 56899 RVA: 0x00576A8C File Offset: 0x00574C8C
		internal static bool TrySendMailMessage(SPSite site, MailMessage mailMessage)
		{
			bool flag = false;
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
			{
				SPSmtpClient.EmailStatusCode emailStatusCode;
				flag = SPMailMessageHelper.TrySendMailMessage(spsmtpClient, mailMessage, out emailStatusCode, null, null, false, false, null);
			}
			return flag;
		}

		// Token: 0x0600DE44 RID: 56900 RVA: 0x00576AD8 File Offset: 0x00574CD8
		internal static bool TrySendMailMessage(SPWebApplication webApp, MailMessage mailMessage)
		{
			bool flag = false;
			using (SPSmtpClient spsmtpClient = new SPSmtpClient(webApp))
			{
				SPSmtpClient.EmailStatusCode emailStatusCode;
				flag = SPMailMessageHelper.TrySendMailMessage(spsmtpClient, mailMessage, out emailStatusCode, null, null, false, false, null);
			}
			return flag;
		}

		// Token: 0x0600DE45 RID: 56901 RVA: 0x00576B24 File Offset: 0x00574D24
		internal static bool TrySendMailMessage(SPSmtpClient smtpClient, MailMessage mailMessage, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false, bool doNotSaveCopy = false, string loginFromCurrentUserToken = null)
		{
			SPSmtpClient.EmailStatusCode emailStatusCode;
			return SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage, out emailStatusCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, doNotSaveCopy, loginFromCurrentUserToken);
		}

		// Token: 0x0600DE46 RID: 56902 RVA: 0x00576B44 File Offset: 0x00574D44
		internal static bool TrySendMailMessage(SPSmtpClient smtpClient, MailMessage mailMessage, out SPSmtpClient.EmailStatusCode errorCode, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false, bool doNotSaveCopy = false, string loginFromCurrentUserToken = null)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMailMessageHelper.TrySendMailMessage", TaggingUtilities.ReserveTag(8732953U), TaggingUtilities.ReserveTag(8732954U), TaggingUtilities.ReserveTag(8732955U), SPLogType.Diagnostic, null))
			{
				try
				{
					SPMailMessageHelper.ResetAttachmentStreams(mailMessage);
					SPMailMessageHelper.CreateHeaders(mailMessage);
					bool flag4 = SPMailMessageHelper.ShouldSendViaEws(mailMessage, currentUserInfo, useEwsIfFromCurrentUser);
					if (flag4)
					{
						if (useEwsIfFromCurrentUser && SPMailMessageHelper.ShouldSendEWSRESTForSharingEmails(SPContext.Current, loginFromCurrentUserToken))
						{
							if (currentUserToken == null && currentUserInfo == null)
							{
								ULS.SendTraceTag(20731550U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: CurrentUserToken or CurrentUserInfo is null. Falling back to SMTP.");
								return flag;
							}
							ULS.SendTraceTag(20731551U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.TrySendMailMessage: Environment is SPO. EnableEWSRESTSharingEmails flight is On. Attempting to send email using Outlook Rest API");
							flag = SPOutlookEmailHelper.SendEmailUsingOutlookRest(mailMessage, currentUserToken, currentUserInfo.Value.Email);
							if (!flag)
							{
								flag3 = true;
								ULS.SendTraceTag(20731552U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: Attempt to send via Outlook Rest API Failed. Setting fallback to SMTP to true");
							}
							ULS.SendTraceTag(20731553U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: Sending email through Outlook RestAPI is successful: {0}", new object[] { flag.ToString() });
						}
						else
						{
							flag = SPMailMessageHelper.TrySendMailViaDelegateControl(smtpClient.Site, mailMessage, out flag3, currentUserToken, doNotSaveCopy);
						}
						flag2 = !flag;
						if (!flag && flag3)
						{
							ULS.SendTraceTag(6416010U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailMessage: Falling back to SMTP.");
							SPMailMessageHelper.ResetAttachmentStreams(mailMessage);
							flag = smtpClient.TrySend(mailMessage, out errorCode);
						}
					}
					else
					{
						flag = smtpClient.TrySend(mailMessage, out errorCode);
					}
					if (flag)
					{
						spreliabilityMonitor.Success(null);
					}
					else if (flag2)
					{
						if (flag3)
						{
							string text = "Failed to send an email using EWS and also failed falling back to SMTP.";
							ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836620U), SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, text);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732958U), text, null);
						}
						else
						{
							string text2 = "Failed to send an email using EWS and fallback to SMTP is false.";
							ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836621U), SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, text2);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732961U), text2, null);
						}
					}
					else
					{
						string text3 = "Failed to send an email using SMTP.";
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836622U), SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, text3);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732992U), text3, null);
					}
				}
				catch (Exception ex)
				{
					string text4 = "An exception was encountered while sending an email.";
					ULS.SendExceptionTag(TaggingUtilities.ReserveTag(36836623U), SPMailMessageHelper.EmailUlsCategory, ex, text4, new object[0]);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732995U), ex, null);
				}
			}
			return flag;
		}

		// Token: 0x0600DE47 RID: 56903 RVA: 0x00576DE0 File Offset: 0x00574FE0
		internal static bool IsOutboundMailClientCertificateEnabled()
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OutboundMailClientCertificate, null);
			if (flag)
			{
				ULS.SendTraceTag(8742978U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsOutboundMailClientCertificateEnabled: Returning true - the OutboundMailClientCertificate flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE48 RID: 56904 RVA: 0x00576E14 File Offset: 0x00575014
		internal static bool IsTryAlternateSmtpServerEnabled()
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.TryAlternateSmtpServer, null);
			if (flag)
			{
				ULS.SendTraceTag(8742979U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsTryAlternateSmtpServerEnabled: Returning true - the TryAlternateSmtpServer flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE49 RID: 56905 RVA: 0x00576E48 File Offset: 0x00575048
		internal static bool IsEAIEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EAI);
			if (flag)
			{
				ULS.SendTraceTag(6165272U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEAIEnabled: Returning true - the EAI flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4A RID: 56906 RVA: 0x00576E88 File Offset: 0x00575088
		internal static bool IsEwsForSendEmail_ClientEnabled()
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableEwsForSendEmail_Client, null);
			if (flag)
			{
				ULS.SendTraceTag(8732996U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEwsForSendEmail_ClientEnabled: Returning true - the EnableEwsForSendEmail_Client flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4B RID: 56907 RVA: 0x00576EBC File Offset: 0x005750BC
		internal static bool IsEwsForWorkflowV3EmailEnabled()
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableEwsForWorkflowV3Email, null);
			if (flag)
			{
				ULS.SendTraceTag(8732997U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEwsForWorkflowV3EmailEnabled: Returning true - the EnableEwsForWorkflowV3Email flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4C RID: 56908 RVA: 0x00576EF0 File Offset: 0x005750F0
		internal static bool IsOutboundMailAllowOverrideEnvelopeSenderEnabled()
		{
			bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OutboundMailAllowOverrideEnvelopeSender, null);
			if (flag)
			{
				ULS.SendTraceTag(8942022U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsOutboundMailAllowOverrideEnvelopeSenderEnabled: Returning true - the OutboundMailAllowOverrideEnvelopeSender flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4D RID: 56909 RVA: 0x00576F24 File Offset: 0x00575124
		internal static bool IsOutboundMailPortAndEnableSslEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailPortAndEnableSsl);
			if (!flag)
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot != null)
				{
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OutboundMailPortAndEnableSsl, new KeyValuePair<string, string>[0]);
					if (expFeature != null)
					{
						flag = expFeature.Enabled;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(6420304U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled: Returning true - the OutboundMailPortAndEnableSsl flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4E RID: 56910 RVA: 0x00576F90 File Offset: 0x00575190
		internal static bool IsOutboundMailSmtpAuthenticationEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutboundMailSmtpAuthentication);
			if (!flag)
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot != null)
				{
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OutboundMailSmtpAuthentication, new KeyValuePair<string, string>[0]);
					if (expFeature != null)
					{
						flag = expFeature.Enabled;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(35399779U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled: Returning true - the OutboundMailSmtpAuthentication flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE4F RID: 56911 RVA: 0x00576FFC File Offset: 0x005751FC
		internal static bool IsManagedSmtpClientRequired(SPFarm farm)
		{
			bool flag = farm != null && farm.ServerDebugFlags.Contains(105);
			if (!flag)
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot != null)
				{
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ManagedSmtpClient, new KeyValuePair<string, string>[0]);
					if (expFeature != null)
					{
						flag = expFeature.Enabled;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(6111449U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsManagedSmtpClientRequired: Returning true - the managed SMTP client is required by flight or debug flag settings.");
			}
			return flag;
		}

		// Token: 0x0600DE50 RID: 56912 RVA: 0x00577068 File Offset: 0x00575268
		internal static bool IsFromUser(MailMessage mailMessage, string userEmail)
		{
			bool flag;
			if (mailMessage == null)
			{
				flag = false;
				ULS.SendTraceTag(6361891U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromUser: Message object is null; no From to compare with.");
			}
			else if (mailMessage.From == null)
			{
				flag = false;
				ULS.SendTraceTag(6361920U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromUser: From is null; no From to compare with.");
			}
			else if (string.IsNullOrEmpty(userEmail))
			{
				flag = false;
				ULS.SendTraceTag(6361923U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: user.Email is null or empty; no email to compare with.");
			}
			else
			{
				flag = string.Equals(userEmail, mailMessage.From.Address, StringComparison.OrdinalIgnoreCase);
				ULS.SendTraceTag(6361924U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: Result of comparison: {0}.", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x0600DE51 RID: 56913 RVA: 0x00577114 File Offset: 0x00575314
		private static bool IsFromCurrentUser(MailMessage mailMessage)
		{
			SPContext spcontext = SPContext.Current;
			bool flag;
			if (spcontext == null)
			{
				flag = false;
				ULS.SendTraceTag(6361921U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: SPContext.Current is null; no current user to compare with.");
			}
			else
			{
				SPUser spuser = ((spcontext.Web != null) ? spcontext.Web.CurrentUser : null);
				if (spuser == null)
				{
					flag = false;
					ULS.SendTraceTag(6361922U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: SPContext.Web.CurrentUser is null; no current user to compare with.");
				}
				else
				{
					flag = SPMailMessageHelper.IsFromUser(mailMessage, spuser.Email);
				}
			}
			return flag;
		}

		// Token: 0x0600DE52 RID: 56914 RVA: 0x00577188 File Offset: 0x00575388
		internal static bool IsOutgoingMailDelegateAllowOtherSenderEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailDelegateAllowOtherSender);
			if (!flag)
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot != null)
				{
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OutgoingMailDelegateAllowOtherSender, new KeyValuePair<string, string>[0]);
					if (expFeature != null)
					{
						flag = expFeature.Enabled;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(6361925U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutgoingMailDelegateAllowOtherSenderEnabled: Returning true - the OutgoingMailDelegateAllowOtherSender flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE53 RID: 56915 RVA: 0x005771F4 File Offset: 0x005753F4
		private static bool IsOutgoingMailViaDelegateControlEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
			if (!flag)
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot != null)
				{
					IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OutgoingMailViaDelegateControl, new KeyValuePair<string, string>[0]);
					if (expFeature != null)
					{
						flag = expFeature.Enabled;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(6137536U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutgoingMailViaDelegateControlEnabled: Returning true - the OutgoingMailViaDelegateControl flight is enabled.");
			}
			return flag;
		}

		// Token: 0x0600DE54 RID: 56916 RVA: 0x00577260 File Offset: 0x00575460
		private static bool ShouldSendEWSRESTForSharingEmails(SPContext context, string loginFromCurrentUserToken)
		{
			ULS.SendTraceTag(21067034U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.ShouldSendEWSRESTForSharingEmails: Checking whether EnableEWSRESTForSharingEmails is true for the user");
			ExpFeatureId expFeatureId = ExpFeatureId.EnableEWSRESTForSharingEmails;
			if (context != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(context, expFeatureId);
			}
			VariantConfigurationSnapshot variantConfigurationSnapshot;
			if (loginFromCurrentUserToken != null)
			{
				ULS.SendTraceTag(21067035U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.ShouldSendEWSRESTForSharingEmails: the current user login is {0}", new object[] { loginFromCurrentUserToken });
				variantConfigurationSnapshot = VariantConfiguration.GetNewSnapshot(VariantConfiguration.GetGlobalContext(), new KeyValuePair<string, string>[]
				{
					new KeyValuePair<string, string>("user", loginFromCurrentUserToken)
				});
			}
			else
			{
				variantConfigurationSnapshot = VariantConfiguration.GetGlobalSnapshot();
			}
			if (variantConfigurationSnapshot != null)
			{
				IExpFeatureToggle expFeature = variantConfigurationSnapshot.GetExpFeature<IExpFeatureToggle>(expFeatureId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					return expFeature.Enabled;
				}
			}
			return false;
		}

		// Token: 0x0600DE55 RID: 56917 RVA: 0x0057730C File Offset: 0x0057550C
		private static bool ShouldSendViaEws(MailMessage mailMessage, SPUserInfo? currentUserInfo, bool useEwsIfFromCurrentUser)
		{
			bool flag = false;
			if (!SPMailMessageHelper.IsOutgoingMailViaDelegateControlEnabled())
			{
				flag = false;
				ULS.SendTraceTag(6361926U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Delegate control flight is OFF, so don't send mail via EWS.", new object[] { flag });
			}
			else if (SPMailMessageHelper.IsOutgoingMailDelegateAllowOtherSenderEnabled())
			{
				flag = true;
				ULS.SendTraceTag(6361927U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Allow other sender flight is ON, so always send mail via EWS.");
			}
			else
			{
				if (useEwsIfFromCurrentUser)
				{
					if (currentUserInfo != null)
					{
						flag = SPMailMessageHelper.IsFromUser(mailMessage, currentUserInfo.Value.Email);
					}
					else
					{
						flag = SPMailMessageHelper.IsFromCurrentUser(mailMessage);
					}
				}
				ULS.SendTraceTag(6361928U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Returning {0} (result from IsFromCurrentUser).", new object[] { flag });
			}
			return flag;
		}

		// Token: 0x0600DE56 RID: 56918 RVA: 0x005773C0 File Offset: 0x005755C0
		internal static void ResetAttachmentStreams(MailMessage mailMessage)
		{
			if (mailMessage != null)
			{
				foreach (AlternateView alternateView in mailMessage.AlternateViews)
				{
					foreach (LinkedResource linkedResource in alternateView.LinkedResources)
					{
						SPMailMessageHelper.ResetStream(linkedResource.ContentStream);
					}
				}
			}
		}

		// Token: 0x0600DE57 RID: 56919 RVA: 0x0057744C File Offset: 0x0057564C
		internal static void DisposeAttachmentStreams(MailMessage mailMessage)
		{
			if (mailMessage != null)
			{
				foreach (AlternateView alternateView in mailMessage.AlternateViews)
				{
					foreach (LinkedResource linkedResource in alternateView.LinkedResources)
					{
						linkedResource.ContentStream.Dispose();
					}
				}
			}
		}

		// Token: 0x0600DE58 RID: 56920 RVA: 0x005774D8 File Offset: 0x005756D8
		private static void ResetStream(Stream stream)
		{
			if (stream != null && stream.CanSeek)
			{
				stream.Seek(0L, SeekOrigin.Begin);
			}
		}

		// Token: 0x0600DE59 RID: 56921 RVA: 0x005774F0 File Offset: 0x005756F0
		internal static MailMessage GetSocialNotificationMailMessage(SPWeb web, string senderAddress, string senderName, bool useSenderAddressAsFromAddress, string recipientAddress, CultureInfo recipientCulture, string subject, string sidebarHtml, string descriptionHtml, string customMessageHtml, List<EmbeddedAttachment> embeddedAttachments, string messageCardstr = null)
		{
			if (string.IsNullOrEmpty(recipientAddress))
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableAccessRequestMessageCard) && !string.IsNullOrEmpty(messageCardstr);
			if (flag)
			{
				stringBuilder.Append("<html>");
				stringBuilder.Append("<head>");
				stringBuilder.Append("<script type=\"application/ld+json\" >");
				stringBuilder.Append(messageCardstr);
				stringBuilder.Append("</script></head>");
				stringBuilder.Append("<body>");
			}
			stringBuilder.Append("<style type=\"text/css\">");
			stringBuilder.Append("a { color: #0072bc; text-decoration: none; }");
			stringBuilder.Append("</style>");
			stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" cellpadding=\"8\" style=\"width:100%\" dir=\"{0}\"><tr>", SPResource.GetString(recipientCulture, "DirectionDirValue", new object[0]));
			if (!string.IsNullOrEmpty(sidebarHtml))
			{
				stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\" width=\"0\">", SPResource.GetString(recipientCulture, "AlignLeft", new object[0]));
				stringBuilder.Append(sidebarHtml);
				stringBuilder.Append("</td>");
			}
			stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\">", SPResource.GetString(recipientCulture, "AlignLeft", new object[0]));
			stringBuilder.AppendFormat("<div style=\"font-family: {0}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(recipientCulture, "SharingEmailBodyFontFamily", new object[0]).Replace('"', '\''));
			if (!string.IsNullOrEmpty(customMessageHtml))
			{
				stringBuilder.AppendFormat("<div style=\"margin-bottom: 21px; font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailCustomMessageFontSize", new object[0]));
				stringBuilder.Append(customMessageHtml);
				stringBuilder.Append("</div>");
			}
			if (!string.IsNullOrEmpty(descriptionHtml))
			{
				stringBuilder.AppendFormat("<div style=\"font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailDescriptionFontSize", new object[0]));
				stringBuilder.Append(descriptionHtml);
				stringBuilder.Append("</div>");
			}
			stringBuilder.Append("</div>");
			stringBuilder.Append("</td></tr></table>");
			if (flag)
			{
				stringBuilder.Append("</body></html>");
			}
			MailMessage mailMessage = new MailMessage();
			if (!string.IsNullOrEmpty(senderAddress))
			{
				MailAddress mailAddress = new MailAddress(senderAddress, senderName);
				mailMessage.ReplyToList.Add(mailAddress);
				if (useSenderAddressAsFromAddress)
				{
					mailMessage.From = mailAddress;
				}
			}
			mailMessage.To.Add(recipientAddress);
			mailMessage.Subject = subject;
			mailMessage.Priority = MailPriority.Normal;
			Encoding encoding = Encoding.GetEncoding(web.Site.WebApplication.OutboundMailCodePage);
			AlternateView alternateView = AlternateView.CreateAlternateViewFromString(stringBuilder.ToString(), encoding, "text/html");
			foreach (EmbeddedAttachment embeddedAttachment in embeddedAttachments)
			{
				if (embeddedAttachment.ContentStream != null)
				{
					LinkedResource linkedResource = new LinkedResource(embeddedAttachment.ContentStream, embeddedAttachment.ContentType);
					linkedResource.ContentId = embeddedAttachment.ContentId;
					alternateView.LinkedResources.Add(linkedResource);
				}
			}
			mailMessage.AlternateViews.Add(alternateView);
			return mailMessage;
		}

		// Token: 0x0600DE5A RID: 56922 RVA: 0x005777E8 File Offset: 0x005759E8
		internal static MailMessage GetSocialNotificationMailMessage(int outboundMailCodePage, string senderAddress, string senderName, bool useSenderAddressAsFromAddress, string recipientAddress, CultureInfo recipientCulture, string subject, string sidebarHtml, string descriptionHtml, string customMessageHtml, List<EmbeddedAttachment> embeddedAttachments, string messageCardstr = null)
		{
			if (string.IsNullOrEmpty(recipientAddress))
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableAccessRequestMessageCard) && !string.IsNullOrEmpty(messageCardstr);
			if (flag)
			{
				stringBuilder.Append("<html>");
				stringBuilder.Append("<head>");
				stringBuilder.Append("<script type=\"application/ld+json\" >");
				stringBuilder.Append(messageCardstr);
				stringBuilder.Append("</script></head>");
				stringBuilder.Append("<body>");
			}
			stringBuilder.Append("<style type=\"text/css\">");
			stringBuilder.Append("a { color: #0072bc; text-decoration: none; }");
			stringBuilder.Append("</style>");
			stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" cellpadding=\"8\" style=\"width:100%\" dir=\"{0}\"><tr>", SPResource.GetString(recipientCulture, "DirectionDirValue", new object[0]));
			if (!string.IsNullOrEmpty(sidebarHtml))
			{
				stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\" width=\"0\">", SPResource.GetString(recipientCulture, "AlignLeft", new object[0]));
				stringBuilder.Append(sidebarHtml);
				stringBuilder.Append("</td>");
			}
			stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\">", SPResource.GetString(recipientCulture, "AlignLeft", new object[0]));
			stringBuilder.AppendFormat("<div style=\"font-family: {0}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(recipientCulture, "SharingEmailBodyFontFamily", new object[0]).Replace('"', '\''));
			if (!string.IsNullOrEmpty(customMessageHtml))
			{
				stringBuilder.AppendFormat("<div style=\"margin-bottom: 21px; font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailCustomMessageFontSize", new object[0]));
				stringBuilder.Append(customMessageHtml);
				stringBuilder.Append("</div>");
			}
			if (!string.IsNullOrEmpty(descriptionHtml))
			{
				stringBuilder.AppendFormat("<div style=\"font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailDescriptionFontSize", new object[0]));
				stringBuilder.Append(descriptionHtml);
				stringBuilder.Append("</div>");
			}
			stringBuilder.Append("</div>");
			stringBuilder.Append("</td></tr></table>");
			if (flag)
			{
				stringBuilder.Append("</body></html>");
			}
			MailMessage mailMessage = new MailMessage();
			if (!string.IsNullOrEmpty(senderAddress))
			{
				MailAddress mailAddress = new MailAddress(senderAddress, senderName);
				mailMessage.ReplyToList.Add(mailAddress);
				if (useSenderAddressAsFromAddress)
				{
					mailMessage.From = mailAddress;
				}
			}
			mailMessage.To.Add(recipientAddress);
			mailMessage.Subject = subject;
			mailMessage.Priority = MailPriority.Normal;
			Encoding encoding = Encoding.GetEncoding(outboundMailCodePage);
			AlternateView alternateView = AlternateView.CreateAlternateViewFromString(stringBuilder.ToString(), encoding, "text/html");
			foreach (EmbeddedAttachment embeddedAttachment in embeddedAttachments)
			{
				if (embeddedAttachment.ContentStream != null)
				{
					LinkedResource linkedResource = new LinkedResource(embeddedAttachment.ContentStream, embeddedAttachment.ContentType);
					linkedResource.ContentId = embeddedAttachment.ContentId;
					alternateView.LinkedResources.Add(linkedResource);
				}
			}
			mailMessage.AlternateViews.Add(alternateView);
			return mailMessage;
		}

		// Token: 0x0600DE5B RID: 56923 RVA: 0x00577AD0 File Offset: 0x00575CD0
		internal static MailMessage CreateMailMessage(string replyTo, string[] to, string[] cc, string[] bcc, StringDictionary headersDictionary, string subject, string htmlBody, Encoding bodyEncoding, IEnumerable<AttachedEmailResourceDefinition> attachments, IEnumerable<EmbeddedEmailResourceDefinition> embeddedResources)
		{
			MailMessage mailMessage = new MailMessage();
			SPMailMessageHelper.ProcessOriginators(mailMessage, null, replyTo, null);
			SPMailMessageHelper.ProcessRecipients(mailMessage, to, cc, bcc);
			mailMessage.Subject = subject;
			SPMailMessageHelper.ProcessHeaders(mailMessage, headersDictionary, false);
			foreach (AttachedEmailResourceDefinition attachedEmailResourceDefinition in attachments)
			{
				Attachment attachment = new Attachment(attachedEmailResourceDefinition.ContentStream, attachedEmailResourceDefinition.ContentType);
				if (attachedEmailResourceDefinition.ContentType != null)
				{
					attachment.ContentDisposition.FileName = attachedEmailResourceDefinition.ContentType.Name;
				}
				attachment.TransferEncoding = attachedEmailResourceDefinition.ContentTransferEncoding;
				mailMessage.Attachments.Add(attachment);
			}
			AlternateView alternateView = AlternateView.CreateAlternateViewFromString(htmlBody, bodyEncoding, "text/html");
			foreach (EmbeddedEmailResourceDefinition embeddedEmailResourceDefinition in embeddedResources)
			{
				LinkedResource linkedResource = new LinkedResource(embeddedEmailResourceDefinition.ContentStream, embeddedEmailResourceDefinition.ContentType);
				linkedResource.ContentId = embeddedEmailResourceDefinition.ContentId;
				linkedResource.TransferEncoding = embeddedEmailResourceDefinition.ContentTransferEncoding;
				alternateView.LinkedResources.Add(linkedResource);
			}
			mailMessage.AlternateViews.Add(alternateView);
			if (mailMessage.From == null && mailMessage.Sender == null && mailMessage.ReplyToList.Count == 0)
			{
				ULS.SendTraceTag(6029952U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.CreateMailMessage: Email has no originators");
			}
			return mailMessage;
		}

		// Token: 0x0600DE5C RID: 56924 RVA: 0x00577C4C File Offset: 0x00575E4C
		internal static MailMessage CreateMailMessage(string from, string replyTo, string sender, string[] to, string[] cc, string[] bcc, StringDictionary headersDictionary, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, bool allowFromHeaderOverride)
		{
			MailMessage mailMessage = new MailMessage();
			SPMailMessageHelper.ProcessOriginators(mailMessage, from, replyTo, sender);
			SPMailMessageHelper.ProcessRecipients(mailMessage, to, cc, bcc);
			mailMessage.Subject = subject;
			mailMessage.Body = body;
			mailMessage.IsBodyHtml = isBodyHtml;
			mailMessage.BodyEncoding = Encoding.GetEncoding(bodyCodePage);
			TransferEncoding? transferEncoding;
			if (SPKillSwitch.IsActivated(SPMailMessageHelper.DontForceTransferEncodingInMailMessage, "03/06/2018", "DontForceTransferEncoding") && SPMailMessageHelper.TryGetTransferEncoding(bodyTransferEncoding, out transferEncoding))
			{
				mailMessage.BodyTransferEncoding = transferEncoding.Value;
			}
			SPMailMessageHelper.ProcessHeaders(mailMessage, headersDictionary, allowFromHeaderOverride);
			if (mailMessage.From == null && mailMessage.Sender == null && mailMessage.ReplyToList.Count == 0)
			{
				ULS.SendTraceTag(4511949U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.CreateMailMessage: Email has no originators");
			}
			return mailMessage;
		}

		// Token: 0x0600DE5D RID: 56925 RVA: 0x00577D04 File Offset: 0x00575F04
		internal static void CreateHeaders(MailMessage mailMessage)
		{
			if (mailMessage.Headers.GetValues("X-SpRequestGuid") == null)
			{
				mailMessage.Headers.Add("X-SpRequestGuid", ULS.CorrelationGetVisibleID().ToString());
			}
			if (mailMessage.Headers.GetValues("X-SpMailMessageId") == null)
			{
				string text = Guid.NewGuid().ToString();
				mailMessage.Headers.Add("X-SpMailMessageId", text);
				ULS.SendTraceTag(7439113U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.CreateHeaders: {0} = {1}", new object[] { "X-SpMailMessageId", text });
			}
		}

		// Token: 0x0600DE5E RID: 56926 RVA: 0x00577DA8 File Offset: 0x00575FA8
		internal static MailAddress NewMailAddressFromAddress(MailAddress mailAddress, string newAddress)
		{
			MailAddress mailAddress2 = null;
			if (mailAddress != null)
			{
				SPMailMessageHelper.TryCreateMailAddress(newAddress, mailAddress.DisplayName, "NewMailAddressFromAddress", true, out mailAddress2);
			}
			if (mailAddress2 == null)
			{
				ULS.SendTraceTag(17314385U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.NewMailAddressFromAddress: Attempt to create a new MailAddress failed; falling back to the original one.");
				mailAddress2 = mailAddress;
			}
			return mailAddress2;
		}

		// Token: 0x0600DE5F RID: 56927 RVA: 0x00577DEC File Offset: 0x00575FEC
		private static string GetUserPictureUrl(SPUser user, SPSite site)
		{
			SPListItem itemById = site.RootWeb.SiteUserInfoList.GetItemById(user.ID);
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			bool flag;
			bool flag2;
			SPObjectSharingInformation.GetUserInfoDetails(user, itemById, out text, out text2, out text3, out text4, out text5, out flag, out flag2);
			return text2;
		}

		// Token: 0x0600DE60 RID: 56928 RVA: 0x00577E28 File Offset: 0x00576028
		internal static void AddLayoutsImageLinkedResourcesToHtmlView(AlternateView htmlView, string[] layoutsImages)
		{
			if (layoutsImages != null && layoutsImages.Length != 0)
			{
				try
				{
					foreach (string text in layoutsImages)
					{
						if (!string.IsNullOrEmpty(text))
						{
							string text2;
							Stream stream = SPMailMessageHelper.CreateImageStreamFromLayoutsFolder(text, out text2);
							if (stream != null)
							{
								LinkedResource linkedResource = new LinkedResource(stream, text2);
								linkedResource.ContentId = text;
								htmlView.LinkedResources.Add(linkedResource);
								ULS.SendTraceTag(8983381U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Verbose, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView: Successful added LinkedResource for image {0}.", new object[] { text });
							}
							else
							{
								ULS.SendTraceTag(8983382U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView: imageStream could not be obtained for image {0}.", new object[] { text });
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(8983383U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView failed", new object[0]);
				}
			}
		}

		// Token: 0x0600DE61 RID: 56929 RVA: 0x00577F14 File Offset: 0x00576114
		internal static void AddAlternateViewForUserPictureAttachmentsToMailMessage(MailMessage mailMessage, AlternateView htmlView, SPSite site, string[] userIds)
		{
			SPWeb spweb = null;
			SPSite spsite = null;
			try
			{
				foreach (string text in userIds)
				{
					Stream stream = null;
					string text2 = null;
					string text3 = string.Empty;
					try
					{
						if (text != "0")
						{
							SPUser byID = site.RootWeb.SiteUsers.GetByID(Convert.ToInt32(text));
							text3 = SPMailMessageHelper.GetUserPictureUrl(byID, site);
							if (!string.IsNullOrEmpty(text3))
							{
								if (spweb == null)
								{
									if (spsite != null)
									{
										spsite.Dispose();
										spsite = null;
									}
									spsite = new SPSite(text3);
									if (spsite.SiteSubscription == null || spsite.SiteSubscription.Id == site.SiteSubscription.Id)
									{
										spweb = spsite.OpenWeb();
									}
								}
								if (spweb != null)
								{
									Uri uri = new Uri(text3);
									SPFile file = spweb.GetFile(uri.AbsolutePath);
									text2 = SPMailMessageHelper.GetImageContentTypeFromExtension(Path.GetExtension(file.Name));
									if (!string.IsNullOrEmpty(text2))
									{
										using (Stream stream2 = file.OpenBinaryStream())
										{
											stream = new MemoryStream();
											stream2.CopyTo(stream);
										}
									}
								}
							}
						}
						if (stream == null)
						{
							stream = SPMailMessageHelper.CreateImageStreamFromLayoutsFolder("PersonPlaceholder.96x96x32.png", out text2);
						}
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(8947619U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: imageStream not added for userId {0}", new object[] { text });
						stream = null;
					}
					if (stream != null)
					{
						LinkedResource linkedResource = new LinkedResource(stream, text2);
						linkedResource.ContentId = text;
						htmlView.LinkedResources.Add(linkedResource);
						ULS.SendTraceTag(8947648U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Verbose, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: Successful added LinkedResource for userId {0}.", new object[] { text });
					}
					else
					{
						ULS.SendTraceTag(8983384U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: imageStream could not be obtained for userId {0}.", new object[] { text });
					}
				}
				mailMessage.AlternateViews.Add(htmlView);
				ULS.SendTraceTag(8947649U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: Successful added AlternateView");
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(8947650U, SPMailMessageHelper.EmailUlsCategory, ex2, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage failed", new object[0]);
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Dispose();
				}
				if (spsite != null)
				{
					spsite.Dispose();
				}
			}
		}

		// Token: 0x0600DE62 RID: 56930 RVA: 0x00578198 File Offset: 0x00576398
		private static void ProcessHeaders(MailMessage mailMessage, StringDictionary headersDictionary, bool allowFromHeaderOverride)
		{
			foreach (object obj in headersDictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				string text2 = (string)dictionaryEntry.Value;
				SPMailMessageHelper.ProcessHeader(mailMessage, text, text2, allowFromHeaderOverride);
			}
			mailMessage.Headers.Add("X-Mailer", "Microsoft SharePoint Foundation 2010");
		}

		// Token: 0x0600DE63 RID: 56931 RVA: 0x00578220 File Offset: 0x00576420
		private static void ProcessHeader(MailMessage mailMessage, string name, string value, bool allowFromHeaderOverride)
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				string text;
				switch (text = name.ToUpperInvariant())
				{
				case "CONTENT-TYPE":
				case "CONTENT-TRANSFER-ENCODING":
				case "SUBJECT":
					return;
				case "FROM":
				{
					if (!allowFromHeaderOverride)
					{
						return;
					}
					MailAddress mailAddress = null;
					if (SPMailMessageHelper.TryConvertHeaderToAddress(value, out mailAddress))
					{
						mailMessage.From = mailAddress;
						mailMessage.Sender = mailAddress;
						return;
					}
					return;
				}
				case "IMPORTANCE":
				{
					MailPriority? mailPriority;
					if (SPMailMessageHelper.TryGetMessagePriority(value, out mailPriority))
					{
						mailMessage.Priority = mailPriority.Value;
						return;
					}
					return;
				}
				case "REPLY-TO":
				{
					MailAddress mailAddress2;
					if (SPMailMessageHelper.TryCreateMailAddress(value, "REPLY-TO", true, out mailAddress2) && !mailMessage.ReplyToList.Contains(mailAddress2))
					{
						mailMessage.ReplyToList.Add(mailAddress2);
						return;
					}
					return;
				}
				}
				mailMessage.Headers.Add(name, value);
			}
		}

		// Token: 0x0600DE64 RID: 56932 RVA: 0x00578348 File Offset: 0x00576548
		private static void ProcessOriginators(MailMessage mailMessage, string from, string replyTo, string sender)
		{
			MailAddress mailAddress;
			if (SPMailMessageHelper.TryCreateMailAddress(from, "from", true, out mailAddress))
			{
				mailMessage.From = mailAddress;
			}
			if (SPMailMessageHelper.TryCreateMailAddress(replyTo, "replyTo", true, out mailAddress))
			{
				mailMessage.ReplyToList.Add(mailAddress);
			}
			if (SPMailMessageHelper.TryCreateMailAddress(sender, "sender", true, out mailAddress))
			{
				mailMessage.Sender = mailAddress;
			}
		}

		// Token: 0x0600DE65 RID: 56933 RVA: 0x005783A0 File Offset: 0x005765A0
		private static void ProcessRecipients(MailMessage mailMessage, string[] to, string[] cc, string[] bcc)
		{
			bool flag = false;
			if (to != null)
			{
				foreach (string text in to)
				{
					MailAddress mailAddress;
					if (SPMailMessageHelper.TryCreateMailAddress(text, "to", false, out mailAddress))
					{
						flag = true;
						mailMessage.To.Add(mailAddress);
					}
				}
			}
			if (cc != null)
			{
				foreach (string text2 in cc)
				{
					MailAddress mailAddress;
					if (SPMailMessageHelper.TryCreateMailAddress(text2, "cc", false, out mailAddress))
					{
						flag = true;
						mailMessage.CC.Add(mailAddress);
					}
				}
			}
			if (bcc != null)
			{
				foreach (string text3 in bcc)
				{
					MailAddress mailAddress;
					if (SPMailMessageHelper.TryCreateMailAddress(text3, "bcc", false, out mailAddress))
					{
						flag = true;
						mailMessage.Bcc.Add(mailAddress);
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(4511950U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.ProcessRecipients: Email has no recipients");
			}
		}

		// Token: 0x0600DE66 RID: 56934 RVA: 0x00578484 File Offset: 0x00576684
		private static bool TryConvertHeaderToAddress(string headerValue, out MailAddress result)
		{
			result = null;
			string text = null;
			string text2 = null;
			if (!string.IsNullOrWhiteSpace(headerValue))
			{
				MailAddress mailAddress = null;
				if (SPMailMessageHelper.TryCreateMailAddress(headerValue, "from", false, out mailAddress))
				{
					text = mailAddress.Address;
					if (!string.IsNullOrWhiteSpace(mailAddress.DisplayName))
					{
						Match match = SPMailMessageHelper.encodedMailAddressHeaderRegex.Match(mailAddress.DisplayName);
						if (!match.Success && match.Groups.Count != 3)
						{
							ULS.SendTraceTag(7373771U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TryConvertHeaderToAddress: Header value '{0}' did not match the pattern.", new object[] { headerValue });
							return false;
						}
						string value = match.Groups[1].Value;
						string value2 = match.Groups[2].Value;
						text2 = SPMailMessageHelper.DecodeDisplayName(value, value2);
					}
				}
			}
			if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
			{
				ULS.SendTraceTag(7373772U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TryConvertHeaderToAddress: Header value '{0}' could not be decoded, so null will be returned.", new object[] { headerValue });
			}
			else
			{
				SPMailMessageHelper.TryCreateMailAddress(text, text2, "from", false, out result);
			}
			return result != null;
		}

		// Token: 0x0600DE67 RID: 56935 RVA: 0x00578598 File Offset: 0x00576798
		private static string DecodeDisplayName(string charset, string encodedValue)
		{
			string text = null;
			Encoding encoding = null;
			if (!string.IsNullOrWhiteSpace(charset))
			{
				try
				{
					encoding = Encoding.GetEncoding(charset);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(7373773U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.DecodeDisplayName: Encoding for charset '{0}' could not be found", new object[] { charset });
				}
			}
			if (encoding != null && !string.IsNullOrWhiteSpace(encodedValue))
			{
				byte[] array = null;
				try
				{
					array = Convert.FromBase64String(encodedValue);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(7373774U, SPMailMessageHelper.EmailUlsCategory, ex2, "SPMailMessageHelper.DecodeDisplayName: Encoded value '{0}' is not a base-64 string", new object[] { encodedValue });
				}
				if (array != null)
				{
					try
					{
						text = encoding.GetString(array);
					}
					catch (Exception ex3)
					{
						ULS.SendExceptionTag(7373775U, SPMailMessageHelper.EmailUlsCategory, ex3, "SPMailMessageHelper.DecodeDisplayName: Encoded value '{0}' could not be decoded to a string", new object[] { encodedValue });
					}
				}
			}
			return text;
		}

		// Token: 0x0600DE68 RID: 56936 RVA: 0x00578680 File Offset: 0x00576880
		internal static bool TryCreateMailAddress(string input, out MailAddress result)
		{
			return SPMailMessageHelper.TryCreateMailAddress(input, "input", false, out result);
		}

		// Token: 0x0600DE69 RID: 56937 RVA: 0x00578690 File Offset: 0x00576890
		private static bool TryCreateMailAddress(string input, string argumentName, bool allowNull, out MailAddress result)
		{
			result = null;
			if (!string.IsNullOrWhiteSpace(input))
			{
				try
				{
					result = new MailAddress(input);
					goto IL_0092;
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(4511951U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is invalid.  Exception: {2}", new object[] { argumentName, input, ex });
					goto IL_0092;
				}
			}
			if (input == null)
			{
				if (!allowNull)
				{
					ULS.SendTraceTag(4511952U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address is null.", new object[] { argumentName });
				}
			}
			else
			{
				ULS.SendTraceTag(4511953U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is empty or whitespace.", new object[] { argumentName, input });
			}
			IL_0092:
			return result != null;
		}

		// Token: 0x0600DE6A RID: 56938 RVA: 0x00578748 File Offset: 0x00576948
		private static bool TryCreateMailAddress(string address, string displayName, string argumentName, bool allowNullAddress, out MailAddress result)
		{
			result = null;
			if (!string.IsNullOrWhiteSpace(address))
			{
				try
				{
					result = new MailAddress(address, displayName);
					goto IL_0095;
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(8732998U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is invalid.  Exception: {2}", new object[] { argumentName, address, ex });
					goto IL_0095;
				}
			}
			if (address == null)
			{
				if (!allowNullAddress)
				{
					ULS.SendTraceTag(8732999U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address is null.", new object[] { argumentName });
				}
			}
			else
			{
				ULS.SendTraceTag(8733000U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is empty or whitespace.", new object[] { argumentName, address });
			}
			IL_0095:
			return result != null;
		}

		// Token: 0x0600DE6B RID: 56939 RVA: 0x00578804 File Offset: 0x00576A04
		private static bool TryGetMessagePriority(string input, out MailPriority? result)
		{
			result = null;
			if (!string.IsNullOrWhiteSpace(input))
			{
				string text;
				if ((text = input.ToUpperInvariant()) != null)
				{
					if (text == "HIGH")
					{
						result = new MailPriority?(MailPriority.High);
						goto IL_008E;
					}
					if (text == "NORMAL")
					{
						result = new MailPriority?(MailPriority.Normal);
						goto IL_008E;
					}
					if (text == "LOW")
					{
						result = new MailPriority?(MailPriority.Low);
						goto IL_008E;
					}
				}
				ULS.SendTraceTag(4511954U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryGetMessagePriority: Unrecognized Importance header value '{0}'.", new object[] { input });
			}
			IL_008E:
			return result != null;
		}

		// Token: 0x0600DE6C RID: 56940 RVA: 0x005788A8 File Offset: 0x00576AA8
		private static bool TryGetTransferEncoding(string input, out TransferEncoding? result)
		{
			result = null;
			if (!string.IsNullOrWhiteSpace(input))
			{
				string text;
				if ((text = input.ToUpperInvariant()) != null)
				{
					if (text == "7BIT")
					{
						result = new TransferEncoding?(TransferEncoding.SevenBit);
						goto IL_00AC;
					}
					if (text == "8BIT")
					{
						result = new TransferEncoding?(TransferEncoding.EightBit);
						goto IL_00AC;
					}
					if (text == "BASE64")
					{
						result = new TransferEncoding?(TransferEncoding.Base64);
						goto IL_00AC;
					}
					if (text == "QUOTED-PRINTABLE")
					{
						result = new TransferEncoding?(TransferEncoding.QuotedPrintable);
						goto IL_00AC;
					}
				}
				ULS.SendTraceTag(4511955U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryGetTransferEncoding: Unrecognized transfer encoding value '{0}'.", new object[] { input });
			}
			IL_00AC:
			return result != null;
		}

		// Token: 0x0600DE6D RID: 56941 RVA: 0x00578968 File Offset: 0x00576B68
		private static bool TrySendMailViaDelegateControl(SPSite site, MailMessage mailMessage, out bool fallback, SPUserToken currentUserToken = null, bool doNotSaveCopy = false)
		{
			SPSite spsite = site;
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && site != null && spcontext.Site != null && spcontext.Site.ID == site.ID && ((spcontext.SiteSubscription == null && site.SiteSubscription == null) || (spcontext.SiteSubscription != null && site.SiteSubscription != null && spcontext.SiteSubscription.Id == site.SiteSubscription.Id)))
			{
				spsite = null;
			}
			bool flag = false;
			bool flag2 = true;
			object[] array = new object[] { spsite, mailMessage, flag, flag2, currentUserToken, doNotSaveCopy };
			try
			{
				ULS.SendTraceTag(6137537U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailViaDelegateControl: Calling delegate control.");
				SPWeb spweb = ((spsite != null) ? spsite.RootWeb : null);
				SPMailMessageHelper.SendMailViaDelegateControl(spweb, array);
				flag = (bool)array[2];
				flag2 = (bool)array[3];
				ULS.SendTraceTag(6137538U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailViaDelegateControl: Delegate control return values: Success: {0}; Fallback: {1}.", new object[] { flag, flag2 });
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6137539U, SPMailMessageHelper.EmailUlsCategory, ex, "SPMailMessageHelper.TrySendMailViaDelegateControl: Delegate control call failed.", new object[0]);
			}
			fallback = flag2;
			return flag;
		}

		// Token: 0x0600DE6E RID: 56942 RVA: 0x00578ACC File Offset: 0x00576CCC
		private static void SendMailViaDelegateControl(SPWeb web, object[] mailObject)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "SendMailExtensionControl";
			ULS.SendTraceTag(6568034U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Creating child controls.");
			if (web != null)
			{
				delegateControl.CreateChildControlsInternal(web);
			}
			else
			{
				delegateControl.CreateChildControlsInternal();
			}
			ULS.SendTraceTag(6568035U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Sending object to child controls.");
			delegateControl.CallFormSaveForChildren(mailObject);
			ULS.SendTraceTag(6568064U, SPMailMessageHelper.EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Done.");
		}

		// Token: 0x04008BEB RID: 35819
		internal const string MimeTypeTextHtml = "text/html";

		// Token: 0x04008BEC RID: 35820
		internal const int DelegateIndexSite = 0;

		// Token: 0x04008BED RID: 35821
		internal const int DelegateIndexMailMessage = 1;

		// Token: 0x04008BEE RID: 35822
		internal const int DelegateIndexSuccess = 2;

		// Token: 0x04008BEF RID: 35823
		internal const int DelegateIndexFallback = 3;

		// Token: 0x04008BF0 RID: 35824
		internal const int DelegateIndexCurrentUserToken = 4;

		// Token: 0x04008BF1 RID: 35825
		internal const int DelegateIndexDoNotSaveCopy = 5;

		// Token: 0x04008BF2 RID: 35826
		internal const int DelegateObjOfInterestLength = 5;

		// Token: 0x04008BF3 RID: 35827
		internal const string mailMessageIDKey = "X-SpMailMessageId";

		// Token: 0x04008BF4 RID: 35828
		internal const string correlationIDKey = "X-SpRequestGuid";

		// Token: 0x04008BF5 RID: 35829
		private static ULSCat EmailUlsCategory = ULSCat.msoulscat_WSS_Email;

		// Token: 0x04008BF6 RID: 35830
		private static Regex encodedMailAddressHeaderRegex = new Regex("^=\\?([^\\?]+)\\?B\\?([^\\?]+)\\?=", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// Token: 0x04008BF7 RID: 35831
		private static readonly Guid DontForceTransferEncodingInMailMessage = new Guid("1EA2692A-AE6A-4E67-B201-311C4AB89703");

		// Token: 0x04008BF8 RID: 35832
		internal static string DefaultTextColor = "#444444";

		// Token: 0x04008BF9 RID: 35833
		internal static string SubtleTextColor = "#C6C6C6";

		// Token: 0x04008BFA RID: 35834
		internal static ConcurrentDictionary<string, byte[]> CachedLayoutsImages = new ConcurrentDictionary<string, byte[]>();
	}
}
