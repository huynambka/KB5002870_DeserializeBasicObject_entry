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

namespace Microsoft.SharePoint.Email;

internal static class SPMailMessageHelper
{
	internal const string MimeTypeTextHtml = "text/html";

	internal const int DelegateIndexSite = 0;

	internal const int DelegateIndexMailMessage = 1;

	internal const int DelegateIndexSuccess = 2;

	internal const int DelegateIndexFallback = 3;

	internal const int DelegateIndexCurrentUserToken = 4;

	internal const int DelegateIndexDoNotSaveCopy = 5;

	internal const int DelegateObjOfInterestLength = 5;

	internal const string mailMessageIDKey = "X-SpMailMessageId";

	internal const string correlationIDKey = "X-SpRequestGuid";

	private static ULSCat EmailUlsCategory = ULSCat.msoulscat_WSS_Email;

	private static Regex encodedMailAddressHeaderRegex = new Regex("^=\\?([^\\?]+)\\?B\\?([^\\?]+)\\?=", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Guid DontForceTransferEncodingInMailMessage = new Guid("1EA2692A-AE6A-4E67-B201-311C4AB89703");

	internal static string DefaultTextColor = "#444444";

	internal static string SubtleTextColor = "#C6C6C6";

	internal static ConcurrentDictionary<string, byte[]> CachedLayoutsImages = new ConcurrentDictionary<string, byte[]>();

	internal static CultureInfo GetBestMatchCultureInfoForUser(SPWeb web, SPUser user)
	{
		List<string> list = new List<string>();
		foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(web.Site.CompatibilityLevel))
		{
			if (globalInstalledLanguage.LCID >= 0)
			{
				try
				{
					CultureInfo cultureInfo = new CultureInfo(globalInstalledLanguage.LCID);
					list.Add(cultureInfo.Name);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20735818u, EmailUlsCategory, ex, "SPMailMessageHelper.GetBestMatchCultureInfoForUser: exception for language.LCID {0}", globalInstalledLanguage.LCID);
				}
			}
		}
		List<string> list2 = new List<string>();
		if (user != null)
		{
			foreach (SPLanguage item in user.LanguageSettings.PreferredDisplayLanguagesNoClient)
			{
				if (item.LCID >= 0)
				{
					try
					{
						CultureInfo cultureInfo2 = new CultureInfo(item.LCID);
						list2.Add(cultureInfo2.Name);
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(20735819u, EmailUlsCategory, ex2, "SPMailMessageHelper.GetBestMatchCultureInfoForUser: exception for language.LCID {0}", item.LCID);
					}
				}
			}
		}
		CultureInfo result = new CultureInfo((int)web.Language);
		if (SPLanguageSettings.TryDetermineLanguage(list.ToArray(), list2.ToArray(), out var language))
		{
			result = new CultureInfo(language);
		}
		return result;
	}

	internal static CultureInfo GetEmailCultureForRecipient(SPWeb web, string recipientAddress)
	{
		SPUser user = null;
		SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(web, recipientAddress, SPPrincipalType.User, SPPrincipalSource.All, null, inputIsEmailOnly: true);
		if (sPPrincipalInfo != null)
		{
			try
			{
				user = web.AllUsers[sPPrincipalInfo.LoginName];
			}
			catch (SPException)
			{
				user = null;
			}
		}
		return GetBestMatchCultureInfoForUser(web, user);
	}

	private static string GetImageContentTypeFromExtension(string fileExtension)
	{
		string text = SPUtility.GetMimeTypeFromExtension(fileExtension);
		if (string.IsNullOrEmpty(text) || !text.StartsWith("image", StringComparison.OrdinalIgnoreCase))
		{
			text = null;
		}
		return text;
	}

	internal static Stream CreateImageStreamFromLayoutsFolder(string imageFilename, out string imageContentType)
	{
		imageContentType = null;
		if (string.IsNullOrEmpty(imageFilename))
		{
			return null;
		}
		Stream result = null;
		try
		{
			imageContentType = GetImageContentTypeFromExtension(Path.GetExtension(imageFilename));
			if (!string.IsNullOrEmpty(imageContentType))
			{
				if (CachedLayoutsImages.ContainsKey(imageFilename))
				{
					result = new MemoryStream(CachedLayoutsImages[imageFilename]);
				}
				else
				{
					string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\images", SPUtility.ContextCompatibilityLevel);
					string fileName = Path.Combine(versionedGenericSetupPath, imageFilename);
					FileInfo fileInfo = new FileInfo(fileName);
					using FileStream fileStream = fileInfo.OpenRead();
					int num = (int)fileStream.Length;
					byte[] array = new byte[num];
					fileStream.Read(array, 0, num);
					result = new MemoryStream(array);
					CachedLayoutsImages[imageFilename] = array;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8983374u, EmailUlsCategory, ex, "SPMailMessageHelper.CreateImageStreamFromLayoutsFolder: imageStream not added for image {0}", imageFilename);
			imageContentType = string.Empty;
		}
		return result;
	}

	internal static Stream AddImageAttachmentFromLayoutsFolder(string imageFilename, string imageContentId, List<EmbeddedAttachment> embeddedAttachments)
	{
		string imageContentType;
		Stream stream = CreateImageStreamFromLayoutsFolder(imageFilename, out imageContentType);
		if (stream != null)
		{
			embeddedAttachments.Add(new EmbeddedAttachment(stream, imageContentId, imageContentType));
		}
		return stream;
	}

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
			using SPSite sPSite = new SPSite(imageUrl);
			if (SPContext.Current == null || sPSite.SiteSubscription == null || sPSite.SiteSubscription.Id == SPContext.Current.Site.SiteSubscription.Id)
			{
				using SPWeb sPWeb = sPSite.OpenWeb();
				Uri uri = new Uri(imageUrl);
				SPFile file = sPWeb.GetFile(uri.AbsolutePath);
				text = GetImageContentTypeFromExtension(Path.GetExtension(file.Name));
				if (!string.IsNullOrEmpty(text))
				{
					using Stream stream2 = file.OpenBinaryStream();
					stream = new MemoryStream();
					stream2.CopyTo(stream);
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

	internal static Stream AddImageAttachmentFromWebRequest(string imageUrl, string imageContentId, List<EmbeddedAttachment> embeddedAttachments)
	{
		if (string.IsNullOrEmpty(imageUrl) || !Uri.TryCreate(imageUrl, UriKind.RelativeOrAbsolute, out var result))
		{
			return null;
		}
		Stream stream = null;
		string contentType = string.Empty;
		try
		{
			WebRequest webRequest = SPWebRequest.SafeCreate(result, SPContext.Current);
			webRequest.Credentials = CredentialCache.DefaultCredentials;
			webRequest.Timeout = 5000;
			using WebResponse webResponse = webRequest.GetResponse();
			using Stream stream2 = webResponse.GetResponseStream();
			if (webResponse.ContentType.StartsWith("image", StringComparison.OrdinalIgnoreCase))
			{
				contentType = webResponse.ContentType;
				stream = new MemoryStream();
				stream2.CopyTo(stream);
				if (stream.Length == 0)
				{
					stream.Dispose();
					stream = null;
					contentType = string.Empty;
				}
			}
		}
		catch (Exception)
		{
			stream = null;
			contentType = string.Empty;
		}
		if (stream != null)
		{
			embeddedAttachments.Add(new EmbeddedAttachment(stream, imageContentId, contentType));
		}
		return stream;
	}

	internal static void SendMailMessage(SPSite site, System.Net.Mail.MailMessage mailMessage, bool useEws = false)
	{
		using SPSmtpClient smtpClient = new SPSmtpClient(site);
		SendMailMessage(smtpClient, mailMessage, useEws);
	}

	internal static void SendMailMessage(SPWebApplication webApp, System.Net.Mail.MailMessage mailMessage, bool useEws = false)
	{
		using SPSmtpClient smtpClient = new SPSmtpClient(webApp);
		SendMailMessage(smtpClient, mailMessage, useEws);
	}

	internal static void SendMailMessage(SPSmtpClient smtpClient, System.Net.Mail.MailMessage mailMessage, bool useEws)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMailMessageHelper.SendMailMessage", TaggingUtilities.ReserveTag(8732943u), TaggingUtilities.ReserveTag(8732944u), TaggingUtilities.ReserveTag(8732945u), SPLogType.Diagnostic);
		ResetAttachmentStreams(mailMessage);
		if (useEws && ShouldSendViaEws(mailMessage, null, useEwsIfFromCurrentUser: true))
		{
			CreateHeaders(mailMessage);
			bool fallback = false;
			if (TrySendMailViaDelegateControl(smtpClient.Site, mailMessage, out fallback))
			{
				sPReliabilityMonitor.Success();
				return;
			}
			if (fallback)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836618u), EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailMessage: Falling back to SMTP.");
				ResetAttachmentStreams(mailMessage);
				try
				{
					smtpClient.Send(mailMessage);
					sPReliabilityMonitor.Success();
					return;
				}
				catch (Exception ex)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732948u), ex);
					throw;
				}
			}
			string text = "Failed to send an email using EWS and fallback to SMTP is false.";
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836619u), EmailUlsCategory, ULSTraceLevel.Monitorable, text);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732951u), text);
			throw new InvalidOperationException(text);
		}
		try
		{
			smtpClient.Send(mailMessage);
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732952u), ex2);
			throw;
		}
	}

	internal static bool TrySendMailMessage(SPSite site, System.Net.Mail.MailMessage mailMessage)
	{
		bool flag = false;
		using SPSmtpClient smtpClient = new SPSmtpClient(site);
		SPSmtpClient.EmailStatusCode errorCode;
		return TrySendMailMessage(smtpClient, mailMessage, out errorCode);
	}

	internal static bool TrySendMailMessage(SPWebApplication webApp, System.Net.Mail.MailMessage mailMessage)
	{
		bool flag = false;
		using SPSmtpClient smtpClient = new SPSmtpClient(webApp);
		SPSmtpClient.EmailStatusCode errorCode;
		return TrySendMailMessage(smtpClient, mailMessage, out errorCode);
	}

	internal static bool TrySendMailMessage(SPSmtpClient smtpClient, System.Net.Mail.MailMessage mailMessage, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false, bool doNotSaveCopy = false, string loginFromCurrentUserToken = null)
	{
		SPSmtpClient.EmailStatusCode errorCode;
		return TrySendMailMessage(smtpClient, mailMessage, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, doNotSaveCopy, loginFromCurrentUserToken);
	}

	internal static bool TrySendMailMessage(SPSmtpClient smtpClient, System.Net.Mail.MailMessage mailMessage, out SPSmtpClient.EmailStatusCode errorCode, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false, bool doNotSaveCopy = false, string loginFromCurrentUserToken = null)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool fallback = false;
		errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMailMessageHelper.TrySendMailMessage", TaggingUtilities.ReserveTag(8732953u), TaggingUtilities.ReserveTag(8732954u), TaggingUtilities.ReserveTag(8732955u), SPLogType.Diagnostic))
		{
			try
			{
				ResetAttachmentStreams(mailMessage);
				CreateHeaders(mailMessage);
				if (ShouldSendViaEws(mailMessage, currentUserInfo, useEwsIfFromCurrentUser))
				{
					if (useEwsIfFromCurrentUser && ShouldSendEWSRESTForSharingEmails(SPContext.Current, loginFromCurrentUserToken))
					{
						if (currentUserToken == null && !currentUserInfo.HasValue)
						{
							ULS.SendTraceTag(20731550u, EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: CurrentUserToken or CurrentUserInfo is null. Falling back to SMTP.");
							return flag;
						}
						ULS.SendTraceTag(20731551u, EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.TrySendMailMessage: Environment is SPO. EnableEWSRESTSharingEmails flight is On. Attempting to send email using Outlook Rest API");
						flag = SPOutlookEmailHelper.SendEmailUsingOutlookRest(mailMessage, currentUserToken, currentUserInfo.Value.Email);
						if (!flag)
						{
							fallback = true;
							ULS.SendTraceTag(20731552u, EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: Attempt to send via Outlook Rest API Failed. Setting fallback to SMTP to true");
						}
						ULS.SendTraceTag(20731553u, EmailUlsCategory, ULSTraceLevel.High, "SPMailMessageHelper.TrySendMailMessage: Sending email through Outlook RestAPI is successful: {0}", flag.ToString());
					}
					else
					{
						flag = TrySendMailViaDelegateControl(smtpClient.Site, mailMessage, out fallback, currentUserToken, doNotSaveCopy);
					}
					flag3 = !flag;
					if (!flag && fallback)
					{
						ULS.SendTraceTag(6416010u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailMessage: Falling back to SMTP.");
						ResetAttachmentStreams(mailMessage);
						flag = smtpClient.TrySend(mailMessage, out errorCode);
					}
				}
				else
				{
					flag = smtpClient.TrySend(mailMessage, out errorCode);
				}
				if (flag)
				{
					sPReliabilityMonitor.Success();
				}
				else if (flag3)
				{
					if (fallback)
					{
						string text = "Failed to send an email using EWS and also failed falling back to SMTP.";
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836620u), EmailUlsCategory, ULSTraceLevel.Monitorable, text);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732958u), text);
					}
					else
					{
						string text2 = "Failed to send an email using EWS and fallback to SMTP is false.";
						ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836621u), EmailUlsCategory, ULSTraceLevel.Monitorable, text2);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732961u), text2);
					}
				}
				else
				{
					string text3 = "Failed to send an email using SMTP.";
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(36836622u), EmailUlsCategory, ULSTraceLevel.Monitorable, text3);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732992u), text3);
				}
			}
			catch (Exception ex)
			{
				string output = "An exception was encountered while sending an email.";
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(36836623u), EmailUlsCategory, ex, output);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8732995u), ex);
			}
		}
		return flag;
	}

	internal static bool IsOutboundMailClientCertificateEnabled()
	{
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OutboundMailClientCertificate);
		if (flag)
		{
			ULS.SendTraceTag(8742978u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsOutboundMailClientCertificateEnabled: Returning true - the OutboundMailClientCertificate flight is enabled.");
		}
		return flag;
	}

	internal static bool IsTryAlternateSmtpServerEnabled()
	{
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.TryAlternateSmtpServer);
		if (flag)
		{
			ULS.SendTraceTag(8742979u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsTryAlternateSmtpServerEnabled: Returning true - the TryAlternateSmtpServer flight is enabled.");
		}
		return flag;
	}

	internal static bool IsEAIEnabled()
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EAI);
		if (flag)
		{
			ULS.SendTraceTag(6165272u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEAIEnabled: Returning true - the EAI flight is enabled.");
		}
		return flag;
	}

	internal static bool IsEwsForSendEmail_ClientEnabled()
	{
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableEwsForSendEmail_Client);
		if (flag)
		{
			ULS.SendTraceTag(8732996u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEwsForSendEmail_ClientEnabled: Returning true - the EnableEwsForSendEmail_Client flight is enabled.");
		}
		return flag;
	}

	internal static bool IsEwsForWorkflowV3EmailEnabled()
	{
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableEwsForWorkflowV3Email);
		if (flag)
		{
			ULS.SendTraceTag(8732997u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsEwsForWorkflowV3EmailEnabled: Returning true - the EnableEwsForWorkflowV3Email flight is enabled.");
		}
		return flag;
	}

	internal static bool IsOutboundMailAllowOverrideEnvelopeSenderEnabled()
	{
		bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OutboundMailAllowOverrideEnvelopeSender);
		if (flag)
		{
			ULS.SendTraceTag(8942022u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPSmtpClient.IsOutboundMailAllowOverrideEnvelopeSenderEnabled: Returning true - the OutboundMailAllowOverrideEnvelopeSender flight is enabled.");
		}
		return flag;
	}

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
			ULS.SendTraceTag(6420304u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutboundMailPortAndEnableSslEnabled: Returning true - the OutboundMailPortAndEnableSsl flight is enabled.");
		}
		return flag;
	}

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
			ULS.SendTraceTag(35399779u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutboundMailSmtpAuthenticationEnabled: Returning true - the OutboundMailSmtpAuthentication flight is enabled.");
		}
		return flag;
	}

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
			ULS.SendTraceTag(6111449u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsManagedSmtpClientRequired: Returning true - the managed SMTP client is required by flight or debug flag settings.");
		}
		return flag;
	}

	internal static bool IsFromUser(System.Net.Mail.MailMessage mailMessage, string userEmail)
	{
		bool flag;
		if (mailMessage == null)
		{
			flag = false;
			ULS.SendTraceTag(6361891u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromUser: Message object is null; no From to compare with.");
		}
		else if (mailMessage.From == null)
		{
			flag = false;
			ULS.SendTraceTag(6361920u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromUser: From is null; no From to compare with.");
		}
		else if (string.IsNullOrEmpty(userEmail))
		{
			flag = false;
			ULS.SendTraceTag(6361923u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: user.Email is null or empty; no email to compare with.");
		}
		else
		{
			flag = string.Equals(userEmail, mailMessage.From.Address, StringComparison.OrdinalIgnoreCase);
			ULS.SendTraceTag(6361924u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: Result of comparison: {0}.", flag);
		}
		return flag;
	}

	private static bool IsFromCurrentUser(System.Net.Mail.MailMessage mailMessage)
	{
		SPContext current = SPContext.Current;
		bool result;
		if (current == null)
		{
			result = false;
			ULS.SendTraceTag(6361921u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: SPContext.Current is null; no current user to compare with.");
		}
		else
		{
			SPUser sPUser = ((current.Web != null) ? current.Web.CurrentUser : null);
			if (sPUser == null)
			{
				result = false;
				ULS.SendTraceTag(6361922u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsFromCurrentUser: SPContext.Web.CurrentUser is null; no current user to compare with.");
			}
			else
			{
				result = IsFromUser(mailMessage, sPUser.Email);
			}
		}
		return result;
	}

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
			ULS.SendTraceTag(6361925u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutgoingMailDelegateAllowOtherSenderEnabled: Returning true - the OutgoingMailDelegateAllowOtherSender flight is enabled.");
		}
		return flag;
	}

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
			ULS.SendTraceTag(6137536u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.IsOutgoingMailViaDelegateControlEnabled: Returning true - the OutgoingMailViaDelegateControl flight is enabled.");
		}
		return flag;
	}

	private static bool ShouldSendEWSRESTForSharingEmails(SPContext context, string loginFromCurrentUserToken)
	{
		ULS.SendTraceTag(21067034u, EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.ShouldSendEWSRESTForSharingEmails: Checking whether EnableEWSRESTForSharingEmails is true for the user");
		ExpFeatureId expFeatureId = ExpFeatureId.EnableEWSRESTForSharingEmails;
		if (context != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context, expFeatureId);
		}
		VariantConfigurationSnapshot variantConfigurationSnapshot;
		if (loginFromCurrentUserToken != null)
		{
			ULS.SendTraceTag(21067035u, EmailUlsCategory, ULSTraceLevel.Medium, "SPMailMessageHelper.ShouldSendEWSRESTForSharingEmails: the current user login is {0}", loginFromCurrentUserToken);
			variantConfigurationSnapshot = VariantConfiguration.GetNewSnapshot(VariantConfiguration.GetGlobalContext(), new KeyValuePair<string, string>("user", loginFromCurrentUserToken));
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

	private static bool ShouldSendViaEws(System.Net.Mail.MailMessage mailMessage, SPUserInfo? currentUserInfo, bool useEwsIfFromCurrentUser)
	{
		bool flag = false;
		if (!IsOutgoingMailViaDelegateControlEnabled())
		{
			flag = false;
			ULS.SendTraceTag(6361926u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Delegate control flight is OFF, so don't send mail via EWS.", flag);
		}
		else if (IsOutgoingMailDelegateAllowOtherSenderEnabled())
		{
			flag = true;
			ULS.SendTraceTag(6361927u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Allow other sender flight is ON, so always send mail via EWS.");
		}
		else
		{
			if (useEwsIfFromCurrentUser)
			{
				flag = ((!currentUserInfo.HasValue) ? IsFromCurrentUser(mailMessage) : IsFromUser(mailMessage, currentUserInfo.Value.Email));
			}
			ULS.SendTraceTag(6361928u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.ShouldSendViaEws: Returning {0} (result from IsFromCurrentUser).", flag);
		}
		return flag;
	}

	internal static void ResetAttachmentStreams(System.Net.Mail.MailMessage mailMessage)
	{
		if (mailMessage == null)
		{
			return;
		}
		foreach (AlternateView alternateView in mailMessage.AlternateViews)
		{
			foreach (LinkedResource linkedResource in alternateView.LinkedResources)
			{
				ResetStream(linkedResource.ContentStream);
			}
		}
	}

	internal static void DisposeAttachmentStreams(System.Net.Mail.MailMessage mailMessage)
	{
		if (mailMessage == null)
		{
			return;
		}
		foreach (AlternateView alternateView in mailMessage.AlternateViews)
		{
			foreach (LinkedResource linkedResource in alternateView.LinkedResources)
			{
				linkedResource.ContentStream.Dispose();
			}
		}
	}

	private static void ResetStream(Stream stream)
	{
		if (stream != null && stream.CanSeek)
		{
			stream.Seek(0L, SeekOrigin.Begin);
		}
	}

	internal static System.Net.Mail.MailMessage GetSocialNotificationMailMessage(SPWeb web, string senderAddress, string senderName, bool useSenderAddressAsFromAddress, string recipientAddress, CultureInfo recipientCulture, string subject, string sidebarHtml, string descriptionHtml, string customMessageHtml, List<EmbeddedAttachment> embeddedAttachments, string messageCardstr = null)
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
		stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" cellpadding=\"8\" style=\"width:100%\" dir=\"{0}\"><tr>", SPResource.GetString(recipientCulture, "DirectionDirValue"));
		if (!string.IsNullOrEmpty(sidebarHtml))
		{
			stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\" width=\"0\">", SPResource.GetString(recipientCulture, "AlignLeft"));
			stringBuilder.Append(sidebarHtml);
			stringBuilder.Append("</td>");
		}
		stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\">", SPResource.GetString(recipientCulture, "AlignLeft"));
		stringBuilder.AppendFormat("<div style=\"font-family: {0}; color: " + DefaultTextColor + ";\">", SPResource.GetString(recipientCulture, "SharingEmailBodyFontFamily").Replace('"', '\''));
		if (!string.IsNullOrEmpty(customMessageHtml))
		{
			stringBuilder.AppendFormat("<div style=\"margin-bottom: 21px; font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailCustomMessageFontSize"));
			stringBuilder.Append(customMessageHtml);
			stringBuilder.Append("</div>");
		}
		if (!string.IsNullOrEmpty(descriptionHtml))
		{
			stringBuilder.AppendFormat("<div style=\"font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailDescriptionFontSize"));
			stringBuilder.Append(descriptionHtml);
			stringBuilder.Append("</div>");
		}
		stringBuilder.Append("</div>");
		stringBuilder.Append("</td></tr></table>");
		if (flag)
		{
			stringBuilder.Append("</body></html>");
		}
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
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

	internal static System.Net.Mail.MailMessage GetSocialNotificationMailMessage(int outboundMailCodePage, string senderAddress, string senderName, bool useSenderAddressAsFromAddress, string recipientAddress, CultureInfo recipientCulture, string subject, string sidebarHtml, string descriptionHtml, string customMessageHtml, List<EmbeddedAttachment> embeddedAttachments, string messageCardstr = null)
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
		stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" cellpadding=\"8\" style=\"width:100%\" dir=\"{0}\"><tr>", SPResource.GetString(recipientCulture, "DirectionDirValue"));
		if (!string.IsNullOrEmpty(sidebarHtml))
		{
			stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\" width=\"0\">", SPResource.GetString(recipientCulture, "AlignLeft"));
			stringBuilder.Append(sidebarHtml);
			stringBuilder.Append("</td>");
		}
		stringBuilder.AppendFormat("<td align=\"{0}\" valign=\"top\">", SPResource.GetString(recipientCulture, "AlignLeft"));
		stringBuilder.AppendFormat("<div style=\"font-family: {0}; color: " + DefaultTextColor + ";\">", SPResource.GetString(recipientCulture, "SharingEmailBodyFontFamily").Replace('"', '\''));
		if (!string.IsNullOrEmpty(customMessageHtml))
		{
			stringBuilder.AppendFormat("<div style=\"margin-bottom: 21px; font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailCustomMessageFontSize"));
			stringBuilder.Append(customMessageHtml);
			stringBuilder.Append("</div>");
		}
		if (!string.IsNullOrEmpty(descriptionHtml))
		{
			stringBuilder.AppendFormat("<div style=\"font-size: {0};\">", SPResource.GetString(recipientCulture, "SharingEmailDescriptionFontSize"));
			stringBuilder.Append(descriptionHtml);
			stringBuilder.Append("</div>");
		}
		stringBuilder.Append("</div>");
		stringBuilder.Append("</td></tr></table>");
		if (flag)
		{
			stringBuilder.Append("</body></html>");
		}
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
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

	internal static System.Net.Mail.MailMessage CreateMailMessage(string replyTo, string[] to, string[] cc, string[] bcc, StringDictionary headersDictionary, string subject, string htmlBody, Encoding bodyEncoding, IEnumerable<AttachedEmailResourceDefinition> attachments, IEnumerable<EmbeddedEmailResourceDefinition> embeddedResources)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		ProcessOriginators(mailMessage, null, replyTo, null);
		ProcessRecipients(mailMessage, to, cc, bcc);
		mailMessage.Subject = subject;
		ProcessHeaders(mailMessage, headersDictionary, allowFromHeaderOverride: false);
		foreach (AttachedEmailResourceDefinition attachment2 in attachments)
		{
			Attachment attachment = new Attachment(attachment2.ContentStream, attachment2.ContentType);
			if (attachment2.ContentType != null)
			{
				attachment.ContentDisposition.FileName = attachment2.ContentType.Name;
			}
			attachment.TransferEncoding = attachment2.ContentTransferEncoding;
			mailMessage.Attachments.Add(attachment);
		}
		AlternateView alternateView = AlternateView.CreateAlternateViewFromString(htmlBody, bodyEncoding, "text/html");
		foreach (EmbeddedEmailResourceDefinition embeddedResource in embeddedResources)
		{
			LinkedResource linkedResource = new LinkedResource(embeddedResource.ContentStream, embeddedResource.ContentType);
			linkedResource.ContentId = embeddedResource.ContentId;
			linkedResource.TransferEncoding = embeddedResource.ContentTransferEncoding;
			alternateView.LinkedResources.Add(linkedResource);
		}
		mailMessage.AlternateViews.Add(alternateView);
		if (mailMessage.From == null && mailMessage.Sender == null && mailMessage.ReplyToList.Count == 0)
		{
			ULS.SendTraceTag(6029952u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.CreateMailMessage: Email has no originators");
		}
		return mailMessage;
	}

	internal static System.Net.Mail.MailMessage CreateMailMessage(string from, string replyTo, string sender, string[] to, string[] cc, string[] bcc, StringDictionary headersDictionary, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, bool allowFromHeaderOverride)
	{
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage();
		ProcessOriginators(mailMessage, from, replyTo, sender);
		ProcessRecipients(mailMessage, to, cc, bcc);
		mailMessage.Subject = subject;
		mailMessage.Body = body;
		mailMessage.IsBodyHtml = isBodyHtml;
		mailMessage.BodyEncoding = Encoding.GetEncoding(bodyCodePage);
		if (SPKillSwitch.IsActivated(DontForceTransferEncodingInMailMessage, "03/06/2018", "DontForceTransferEncoding") && TryGetTransferEncoding(bodyTransferEncoding, out var result))
		{
			mailMessage.BodyTransferEncoding = result.Value;
		}
		ProcessHeaders(mailMessage, headersDictionary, allowFromHeaderOverride);
		if (mailMessage.From == null && mailMessage.Sender == null && mailMessage.ReplyToList.Count == 0)
		{
			ULS.SendTraceTag(4511949u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.CreateMailMessage: Email has no originators");
		}
		return mailMessage;
	}

	internal static void CreateHeaders(System.Net.Mail.MailMessage mailMessage)
	{
		if (mailMessage.Headers.GetValues("X-SpRequestGuid") == null)
		{
			mailMessage.Headers.Add("X-SpRequestGuid", ULS.CorrelationGetVisibleID().ToString());
		}
		if (mailMessage.Headers.GetValues("X-SpMailMessageId") == null)
		{
			string text = Guid.NewGuid().ToString();
			mailMessage.Headers.Add("X-SpMailMessageId", text);
			ULS.SendTraceTag(7439113u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.CreateHeaders: {0} = {1}", "X-SpMailMessageId", text);
		}
	}

	internal static MailAddress NewMailAddressFromAddress(MailAddress mailAddress, string newAddress)
	{
		MailAddress result = null;
		if (mailAddress != null)
		{
			TryCreateMailAddress(newAddress, mailAddress.DisplayName, "NewMailAddressFromAddress", allowNullAddress: true, out result);
		}
		if (result == null)
		{
			ULS.SendTraceTag(17314385u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.NewMailAddressFromAddress: Attempt to create a new MailAddress failed; falling back to the original one.");
			result = mailAddress;
		}
		return result;
	}

	private static string GetUserPictureUrl(SPUser user, SPSite site)
	{
		SPListItem itemById = site.RootWeb.SiteUserInfoList.GetItemById(user.ID);
		SPObjectSharingInformation.GetUserInfoDetails(user, itemById, out var _, out var pictureUrl, out var _, out var _, out var _, out var _, out var _);
		return pictureUrl;
	}

	internal static void AddLayoutsImageLinkedResourcesToHtmlView(AlternateView htmlView, string[] layoutsImages)
	{
		if (layoutsImages == null || layoutsImages.Length == 0)
		{
			return;
		}
		try
		{
			foreach (string text in layoutsImages)
			{
				if (!string.IsNullOrEmpty(text))
				{
					string imageContentType;
					Stream stream = CreateImageStreamFromLayoutsFolder(text, out imageContentType);
					if (stream != null)
					{
						LinkedResource linkedResource = new LinkedResource(stream, imageContentType);
						linkedResource.ContentId = text;
						htmlView.LinkedResources.Add(linkedResource);
						ULS.SendTraceTag(8983381u, EmailUlsCategory, ULSTraceLevel.Verbose, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView: Successful added LinkedResource for image {0}.", text);
					}
					else
					{
						ULS.SendTraceTag(8983382u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView: imageStream could not be obtained for image {0}.", text);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8983383u, EmailUlsCategory, ex, "SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView failed");
		}
	}

	internal static void AddAlternateViewForUserPictureAttachmentsToMailMessage(System.Net.Mail.MailMessage mailMessage, AlternateView htmlView, SPSite site, string[] userIds)
	{
		SPWeb sPWeb = null;
		SPSite sPSite = null;
		try
		{
			foreach (string text in userIds)
			{
				Stream stream = null;
				string imageContentType = null;
				string empty = string.Empty;
				try
				{
					if (text != "0")
					{
						SPUser byID = site.RootWeb.SiteUsers.GetByID(Convert.ToInt32(text));
						empty = GetUserPictureUrl(byID, site);
						if (!string.IsNullOrEmpty(empty))
						{
							if (sPWeb == null)
							{
								if (sPSite != null)
								{
									sPSite.Dispose();
									sPSite = null;
								}
								sPSite = new SPSite(empty);
								if (sPSite.SiteSubscription == null || sPSite.SiteSubscription.Id == site.SiteSubscription.Id)
								{
									sPWeb = sPSite.OpenWeb();
								}
							}
							if (sPWeb != null)
							{
								Uri uri = new Uri(empty);
								SPFile file = sPWeb.GetFile(uri.AbsolutePath);
								imageContentType = GetImageContentTypeFromExtension(Path.GetExtension(file.Name));
								if (!string.IsNullOrEmpty(imageContentType))
								{
									using Stream stream2 = file.OpenBinaryStream();
									stream = new MemoryStream();
									stream2.CopyTo(stream);
								}
							}
						}
					}
					if (stream == null)
					{
						stream = CreateImageStreamFromLayoutsFolder("PersonPlaceholder.96x96x32.png", out imageContentType);
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(8947619u, EmailUlsCategory, ex, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: imageStream not added for userId {0}", text);
					stream = null;
				}
				if (stream != null)
				{
					LinkedResource linkedResource = new LinkedResource(stream, imageContentType);
					linkedResource.ContentId = text;
					htmlView.LinkedResources.Add(linkedResource);
					ULS.SendTraceTag(8947648u, EmailUlsCategory, ULSTraceLevel.Verbose, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: Successful added LinkedResource for userId {0}.", text);
				}
				else
				{
					ULS.SendTraceTag(8983384u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: imageStream could not be obtained for userId {0}.", text);
				}
			}
			mailMessage.AlternateViews.Add(htmlView);
			ULS.SendTraceTag(8947649u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage: Successful added AlternateView");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(8947650u, EmailUlsCategory, ex2, "SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage failed");
		}
		finally
		{
			sPWeb?.Dispose();
			sPSite?.Dispose();
		}
	}

	private static void ProcessHeaders(System.Net.Mail.MailMessage mailMessage, StringDictionary headersDictionary, bool allowFromHeaderOverride)
	{
		foreach (DictionaryEntry item in headersDictionary)
		{
			string name = (string)item.Key;
			string value = (string)item.Value;
			ProcessHeader(mailMessage, name, value, allowFromHeaderOverride);
		}
		mailMessage.Headers.Add("X-Mailer", "Microsoft SharePoint Foundation 2010");
	}

	private static void ProcessHeader(System.Net.Mail.MailMessage mailMessage, string name, string value, bool allowFromHeaderOverride)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return;
		}
		switch (name.ToUpperInvariant())
		{
		case "FROM":
			if (allowFromHeaderOverride)
			{
				MailAddress result3 = null;
				if (TryConvertHeaderToAddress(value, out result3))
				{
					mailMessage.From = result3;
					mailMessage.Sender = result3;
				}
			}
			break;
		case "IMPORTANCE":
		{
			if (TryGetMessagePriority(value, out var result2))
			{
				mailMessage.Priority = result2.Value;
			}
			break;
		}
		case "REPLY-TO":
		{
			if (TryCreateMailAddress(value, "REPLY-TO", allowNull: true, out var result) && !mailMessage.ReplyToList.Contains(result))
			{
				mailMessage.ReplyToList.Add(result);
			}
			break;
		}
		default:
			mailMessage.Headers.Add(name, value);
			break;
		case "CONTENT-TYPE":
		case "CONTENT-TRANSFER-ENCODING":
		case "SUBJECT":
			break;
		}
	}

	private static void ProcessOriginators(System.Net.Mail.MailMessage mailMessage, string from, string replyTo, string sender)
	{
		if (TryCreateMailAddress(from, "from", allowNull: true, out var result))
		{
			mailMessage.From = result;
		}
		if (TryCreateMailAddress(replyTo, "replyTo", allowNull: true, out result))
		{
			mailMessage.ReplyToList.Add(result);
		}
		if (TryCreateMailAddress(sender, "sender", allowNull: true, out result))
		{
			mailMessage.Sender = result;
		}
	}

	private static void ProcessRecipients(System.Net.Mail.MailMessage mailMessage, string[] to, string[] cc, string[] bcc)
	{
		bool flag = false;
		MailAddress result;
		if (to != null)
		{
			foreach (string input in to)
			{
				if (TryCreateMailAddress(input, "to", allowNull: false, out result))
				{
					flag = true;
					mailMessage.To.Add(result);
				}
			}
		}
		if (cc != null)
		{
			foreach (string input2 in cc)
			{
				if (TryCreateMailAddress(input2, "cc", allowNull: false, out result))
				{
					flag = true;
					mailMessage.CC.Add(result);
				}
			}
		}
		if (bcc != null)
		{
			foreach (string input3 in bcc)
			{
				if (TryCreateMailAddress(input3, "bcc", allowNull: false, out result))
				{
					flag = true;
					mailMessage.Bcc.Add(result);
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(4511950u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.ProcessRecipients: Email has no recipients");
		}
	}

	private static bool TryConvertHeaderToAddress(string headerValue, out MailAddress result)
	{
		result = null;
		string text = null;
		string text2 = null;
		if (!string.IsNullOrWhiteSpace(headerValue))
		{
			MailAddress result2 = null;
			if (TryCreateMailAddress(headerValue, "from", allowNull: false, out result2))
			{
				text = result2.Address;
				if (!string.IsNullOrWhiteSpace(result2.DisplayName))
				{
					Match match = encodedMailAddressHeaderRegex.Match(result2.DisplayName);
					if (!match.Success && match.Groups.Count != 3)
					{
						ULS.SendTraceTag(7373771u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TryConvertHeaderToAddress: Header value '{0}' did not match the pattern.", headerValue);
						return false;
					}
					string value = match.Groups[1].Value;
					string value2 = match.Groups[2].Value;
					text2 = DecodeDisplayName(value, value2);
				}
			}
		}
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			ULS.SendTraceTag(7373772u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TryConvertHeaderToAddress: Header value '{0}' could not be decoded, so null will be returned.", headerValue);
		}
		else
		{
			TryCreateMailAddress(text, text2, "from", allowNullAddress: false, out result);
		}
		return result != null;
	}

	private static string DecodeDisplayName(string charset, string encodedValue)
	{
		string result = null;
		Encoding encoding = null;
		if (!string.IsNullOrWhiteSpace(charset))
		{
			try
			{
				encoding = Encoding.GetEncoding(charset);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(7373773u, EmailUlsCategory, ex, "SPMailMessageHelper.DecodeDisplayName: Encoding for charset '{0}' could not be found", charset);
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
				ULS.SendExceptionTag(7373774u, EmailUlsCategory, ex2, "SPMailMessageHelper.DecodeDisplayName: Encoded value '{0}' is not a base-64 string", encodedValue);
			}
			if (array != null)
			{
				try
				{
					result = encoding.GetString(array);
				}
				catch (Exception ex3)
				{
					ULS.SendExceptionTag(7373775u, EmailUlsCategory, ex3, "SPMailMessageHelper.DecodeDisplayName: Encoded value '{0}' could not be decoded to a string", encodedValue);
				}
			}
		}
		return result;
	}

	internal static bool TryCreateMailAddress(string input, out MailAddress result)
	{
		return TryCreateMailAddress(input, "input", allowNull: false, out result);
	}

	private static bool TryCreateMailAddress(string input, string argumentName, bool allowNull, out MailAddress result)
	{
		result = null;
		if (!string.IsNullOrWhiteSpace(input))
		{
			try
			{
				result = new MailAddress(input);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(4511951u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is invalid.  Exception: {2}", argumentName, input, ex);
			}
		}
		else if (input == null)
		{
			if (!allowNull)
			{
				ULS.SendTraceTag(4511952u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address is null.", argumentName);
			}
		}
		else
		{
			ULS.SendTraceTag(4511953u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is empty or whitespace.", argumentName, input);
		}
		return result != null;
	}

	private static bool TryCreateMailAddress(string address, string displayName, string argumentName, bool allowNullAddress, out MailAddress result)
	{
		result = null;
		if (!string.IsNullOrWhiteSpace(address))
		{
			try
			{
				result = new MailAddress(address, displayName);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(8732998u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is invalid.  Exception: {2}", argumentName, address, ex);
			}
		}
		else if (address == null)
		{
			if (!allowNullAddress)
			{
				ULS.SendTraceTag(8732999u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address is null.", argumentName);
			}
		}
		else
		{
			ULS.SendTraceTag(8733000u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryCreateMailAddress: Argument '{0}': Email address '{1}' is empty or whitespace.", argumentName, address);
		}
		return result != null;
	}

	private static bool TryGetMessagePriority(string input, out MailPriority? result)
	{
		result = null;
		if (!string.IsNullOrWhiteSpace(input))
		{
			switch (input.ToUpperInvariant())
			{
			case "HIGH":
				result = MailPriority.High;
				break;
			case "NORMAL":
				result = MailPriority.Normal;
				break;
			case "LOW":
				result = MailPriority.Low;
				break;
			default:
				ULS.SendTraceTag(4511954u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryGetMessagePriority: Unrecognized Importance header value '{0}'.", input);
				break;
			}
		}
		return result.HasValue;
	}

	private static bool TryGetTransferEncoding(string input, out TransferEncoding? result)
	{
		result = null;
		if (!string.IsNullOrWhiteSpace(input))
		{
			switch (input.ToUpperInvariant())
			{
			case "7BIT":
				result = TransferEncoding.SevenBit;
				break;
			case "8BIT":
				result = TransferEncoding.EightBit;
				break;
			case "BASE64":
				result = TransferEncoding.Base64;
				break;
			case "QUOTED-PRINTABLE":
				result = TransferEncoding.QuotedPrintable;
				break;
			default:
				ULS.SendTraceTag(4511955u, EmailUlsCategory, ULSTraceLevel.Unexpected, "SPMailMessageHelper.TryGetTransferEncoding: Unrecognized transfer encoding value '{0}'.", input);
				break;
			}
		}
		return result.HasValue;
	}

	private static bool TrySendMailViaDelegateControl(SPSite site, System.Net.Mail.MailMessage mailMessage, out bool fallback, SPUserToken currentUserToken = null, bool doNotSaveCopy = false)
	{
		SPSite sPSite = site;
		SPContext current = SPContext.Current;
		if (current != null && site != null && current.Site != null && current.Site.ID == site.ID && ((current.SiteSubscription == null && site.SiteSubscription == null) || (current.SiteSubscription != null && site.SiteSubscription != null && current.SiteSubscription.Id == site.SiteSubscription.Id)))
		{
			sPSite = null;
		}
		bool flag = false;
		bool flag2 = true;
		object[] array = new object[6] { sPSite, mailMessage, flag, flag2, currentUserToken, doNotSaveCopy };
		try
		{
			ULS.SendTraceTag(6137537u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailViaDelegateControl: Calling delegate control.");
			SPWeb web = sPSite?.RootWeb;
			SendMailViaDelegateControl(web, array);
			flag = (bool)array[2];
			flag2 = (bool)array[3];
			ULS.SendTraceTag(6137538u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.TrySendMailViaDelegateControl: Delegate control return values: Success: {0}; Fallback: {1}.", flag, flag2);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6137539u, EmailUlsCategory, ex, "SPMailMessageHelper.TrySendMailViaDelegateControl: Delegate control call failed.");
		}
		fallback = flag2;
		return flag;
	}

	private static void SendMailViaDelegateControl(SPWeb web, object[] mailObject)
	{
		DelegateControl delegateControl = new DelegateControl();
		delegateControl.ControlId = "SendMailExtensionControl";
		ULS.SendTraceTag(6568034u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Creating child controls.");
		if (web != null)
		{
			delegateControl.CreateChildControlsInternal(web);
		}
		else
		{
			delegateControl.CreateChildControlsInternal();
		}
		ULS.SendTraceTag(6568035u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Sending object to child controls.");
		delegateControl.CallFormSaveForChildren(mailObject);
		ULS.SendTraceTag(6568064u, EmailUlsCategory, ULSTraceLevel.Monitorable, "SPMailMessageHelper.SendMailViaDelegateControl: Done.");
	}
}
