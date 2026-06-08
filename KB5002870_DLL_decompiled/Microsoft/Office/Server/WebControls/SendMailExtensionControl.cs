using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net.Mail;
using System.Reflection;
using System.Threading;
using System.Web.UI;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

public sealed class SendMailExtensionControl : Control, IFormDelegateControlSource
{
	internal class MailContext
	{
		public SPIdentityContext IdentityContext { get; private set; }

		public SPServiceContext ServiceContext { get; private set; }

		public SPSite Site { get; private set; }

		public SPSiteSubscription SiteSubscription { get; private set; }

		public SPWeb Web { get; private set; }

		private MailContext(SPIdentityContext identityContext, SPServiceContext serviceContext, SPSite site, SPSiteSubscription siteSubscription, SPWeb web)
		{
			IdentityContext = identityContext;
			ServiceContext = serviceContext;
			Site = site;
			SiteSubscription = siteSubscription;
			Web = web;
		}

		internal static MailContext CreateMailContext(SPSite site, SPUserToken currentUserToken = null)
		{
			if (site != null)
			{
				return FromSite(site, currentUserToken);
			}
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return FromCurrent(current, currentUserToken);
			}
			string output = "SPContext.Current and site are both null.";
			ULS.SendTraceTag(6568033u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, output);
			return new MailContext(null, null, null, null, null);
		}

		private static MailContext FromCurrent(SPContext context, SPUserToken currentUserToken = null)
		{
			SPIdentityContext identityContext = GetIdentityContext(null, currentUserToken);
			SPServiceContext current = SPServiceContext.Current;
			SPSite site = context.Site;
			SPSiteSubscription siteSubscription = context.SiteSubscription;
			SPWeb web = context.Web;
			return new MailContext(identityContext, current, site, siteSubscription, web);
		}

		private static MailContext FromSite(SPSite site, SPUserToken currentUserToken = null)
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			SPSiteSubscription siteSubscription = site.SiteSubscription;
			SPWeb rootWeb = site.RootWeb;
			SPIdentityContext identityContext = GetIdentityContext(rootWeb, currentUserToken);
			return new MailContext(identityContext, context, site, siteSubscription, rootWeb);
		}

		private static SPIdentityContext GetIdentityContext(SPWeb web, SPUserToken currentUserToken)
		{
			SPIdentityContext val = null;
			if (currentUserToken != null && !currentUserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(7635405u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Creating identity context from supplied user token");
				try
				{
					val = SPIdentityContext.Create(currentUserToken);
				}
				catch
				{
				}
			}
			if (val == null && web != null)
			{
				SPUser currentUser = web.CurrentUser;
				if (currentUser != null)
				{
					SPUserToken userToken = currentUser.UserToken;
					if (userToken != null && !userToken.IsSystemAccount)
					{
						ULS.SendTraceTag(7635406u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Creating identity context from supplied web's user token");
						try
						{
							val = SPIdentityContext.Create(userToken);
						}
						catch
						{
						}
					}
				}
			}
			if (val == null && Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity is IClaimsIdentity)
			{
				ULS.SendTraceTag(7635407u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Retrieving identity context from SPIdentityContext.Current");
				val = SPIdentityContext.Current;
			}
			if (val == null)
			{
				ULS.SendTraceTag(7635408u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "No identity context found");
			}
			return val;
		}
	}

	private class EwsResponse
	{
		public readonly EwsResponseCode ResponseCode;

		public readonly string Message;

		public EwsResponse(EwsResponseCode responseCode, string message)
		{
			ResponseCode = responseCode;
			Message = message;
		}
	}

	private enum EwsResponseCode
	{
		NoError,
		ErrorInvalidEwsUrl,
		ErrorNoEwsUrl,
		ErrorNoSender,
		ErrorSendFailure
	}

	private const int DefaultEwsTimeout = 10000;

	private const int ExtendedEwsTimeout = 10000;

	private const string EDiscoveryMailboxPrefix = "SystemMailbox{e0dc1c29-89c3-4034-b678-e6c29d823ed9}@";

	private const string EwsUrlFormat = "https://{0}/EWS/Exchange.asmx";

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		SendMail(objOfInterest);
	}

	internal static void SendMail(object objOfInterest)
	{
		ULS.SendTraceTag(6137490u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Entering SendMailExtensionControl.SendMail");
		object[] array = objOfInterest as object[];
		SPSite site = null;
		MailMessage mailMessage = null;
		SPUserToken currentUserToken = null;
		bool doNotSaveCopy = false;
		if (array != null && array.Length > 5)
		{
			object obj = array[0];
			site = (SPSite)((obj is SPSite) ? obj : null);
			mailMessage = array[1] as MailMessage;
			array[2] = false;
			array[3] = true;
			object obj2 = array[4];
			currentUserToken = (SPUserToken)((obj2 is SPUserToken) ? obj2 : null);
			if (array[5] is bool)
			{
				doNotSaveCopy = (bool)array[5];
			}
		}
		if (mailMessage == null)
		{
			string output = "Message object is null, so unable to send.";
			ULS.SendTraceTag(6137491u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, output);
			return;
		}
		MailContext mailContext = MailContext.CreateMailContext(site, currentUserToken);
		if (mailContext.Site == null)
		{
			string output2 = "Site is null, so unable to get the current user or web application mail settings.  Won't send an email.";
			ULS.SendTraceTag(6137493u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output2);
		}
		else
		{
			Guid partitionId = GetPartitionId(mailContext.SiteSubscription);
			string userLogin = null;
			Guid siteSubscriptionID = Guid.Empty;
			if (mailContext.Web != null)
			{
				SPUser currentUser = mailContext.Web.CurrentUser;
				if (currentUser != null)
				{
					userLogin = ((SPPrincipal)currentUser).LoginName;
					siteSubscriptionID = partitionId;
				}
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendMailExtensionControl.SendMail", TaggingUtilities.ReserveTag(6137487u), TaggingUtilities.ReserveTag(6137488u), TaggingUtilities.ReserveTag(6137489u), userLogin, siteSubscriptionID, null, null, (SPLogType)1);
			Tuple<bool, string> senderEmailInfo = GetSenderEmailInfo(mailContext, mailMessage);
			if (senderEmailInfo == null)
			{
				string text = "Sender's email information is null, so unable to send mail.";
				ULS.SendTraceTag(6137497u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137498u), text);
			}
			else
			{
				bool item = senderEmailInfo.Item1;
				string item2 = senderEmailInfo.Item2;
				EwsResponse response = ((!item) ? PrepareSystemMailboxAndSendMailMessage(mailContext, partitionId, item2, mailMessage, doNotSaveCopy) : GetExchangeSettingsAndSendMailMessage(mailContext, partitionId, item2, mailMessage, mailContext.IdentityContext, useMailboxAsFrom: false, doNotSaveCopy));
				HandleEwsResponse(response, array, sPReliabilityMonitor);
			}
		}
		if (array != null && array.Length > 5)
		{
			ULS.SendTraceTag(6137503u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Results to be passed back to caller of delegate control: Success/failure boolean: {0}; Fallback boolean: {1}", array[2], array[3]);
		}
	}

	private static string GetEwsUrl(ExchangeSettings exchangeSettings)
	{
		ULS.SendTraceTag(6355136u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Retrieving EWS URL for mailbox with email address {0}", exchangeSettings.UserEmail);
		string result = null;
		Uri ewsUrl = ExchangeUtility.GetEwsUrl(exchangeSettings);
		if (ewsUrl != null)
		{
			if (ewsUrl.IsAbsoluteUri && string.Equals(ewsUrl.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
			{
				result = ewsUrl.AbsoluteUri;
			}
			else
			{
				ULS.SendTraceTag(6416009u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Uri returned by Exchange [{0}] is either relative or is not an HTTPS Uri; ignoring the value.", ewsUrl.ToString());
			}
		}
		return result;
	}

	private static EwsResponse PrepareSystemMailboxAndSendMailMessage(MailContext mailContext, Guid partitionId, string senderEmail, MailMessage mailMessage, bool doNotSaveCopy)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		SPServiceContextScope val = null;
		if (mailContext.ServiceContext != (SPServiceContext)null && mailContext.ServiceContext != SPServiceContext.Current)
		{
			ULS.SendTraceTag(7635409u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Creating alternate service context scope");
			val = new SPServiceContextScope(mailContext.ServiceContext);
		}
		SPServiceContextScope val2 = val;
		try
		{
			bool flag = IsEwsMailUseSystemMailboxClaimEnabled(mailContext) || IsForceSystemMailboxEnabled(mailContext);
			SPIdentityContext identityContext = mailContext.IdentityContext;
			if (flag)
			{
				identityContext = CreateSystemMailboxIdentityContext(senderEmail);
			}
			return GetExchangeSettingsAndSendMailMessage(mailContext, partitionId, senderEmail, mailMessage, identityContext, flag, doNotSaveCopy);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static EwsResponse GetExchangeSettingsAndSendMailMessage(MailContext mailContext, Guid partitionId, string senderEmail, MailMessage mailMessage, SPIdentityContext identityContext, bool useMailboxAsFrom, bool doNotSaveCopy)
	{
		ULS.SendTraceTag(6137499u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Retrieving Exchange settings for mailbox with email address {0}", senderEmail);
		SPWebApplication webApplication = mailContext.Site.WebApplication;
		ExchangeSettings exchangeSettings = ExchangeUtility.GetExchangeSettings(mailContext.ServiceContext, webApplication, "SendMailExtensionControl", senderEmail);
		return GetEwsUrlAndSendMailMessage(partitionId, exchangeSettings, mailMessage, identityContext, useMailboxAsFrom, mailContext, doNotSaveCopy);
	}

	private static EwsResponse GetEwsUrlAndSendMailMessage(Guid partitionId, ExchangeSettings exchangeSettings, MailMessage mailMessage, SPIdentityContext identityContext, bool useMailboxAsFrom, MailContext mailContext, bool doNotSaveCopy)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		EwsResponse ewsResponse = new EwsResponse(EwsResponseCode.ErrorInvalidEwsUrl, "The EWS URL is invalid.");
		using (ExchangeUrlCacheManager exchangeUrlCacheManager = ExchangeUrlCacheManager.GetExchangeUrlCacheManager(partitionId))
		{
			ExchangeWrapper val = new ExchangeWrapper();
			val.Timeout = 10000;
			bool isCacheEnabled = exchangeUrlCacheManager.IsCacheEnabled;
			bool flag = false;
			if (isCacheEnabled)
			{
				string ewsUrl = exchangeUrlCacheManager.GetEwsUrl(exchangeSettings.UserEmail);
				if (!string.IsNullOrEmpty(ewsUrl))
				{
					ewsResponse = SetEwsUrlAndSendMailMessage(val, partitionId, exchangeSettings, mailMessage, identityContext, useMailboxAsFrom, ewsUrl, doNotSaveCopy);
					if (ewsResponse.ResponseCode == EwsResponseCode.ErrorInvalidEwsUrl)
					{
						exchangeUrlCacheManager.CacheEwsUrl(exchangeSettings.UserEmail, null);
						flag = true;
					}
				}
			}
			if (!flag && ewsResponse.ResponseCode != EwsResponseCode.NoError && IsEwsMailTryAutodiscoverDomainEnabled(mailContext))
			{
				string ewsUrlUsingAutodiscoverDomain = GetEwsUrlUsingAutodiscoverDomain(exchangeSettings);
				if (!string.IsNullOrEmpty(ewsUrlUsingAutodiscoverDomain))
				{
					ewsResponse = SetEwsUrlAndSendMailMessage(val, partitionId, exchangeSettings, mailMessage, identityContext, useMailboxAsFrom, ewsUrlUsingAutodiscoverDomain, doNotSaveCopy);
				}
			}
			if (ewsResponse.ResponseCode != EwsResponseCode.NoError)
			{
				string ewsUrl2 = GetEwsUrl(exchangeSettings);
				if (string.IsNullOrEmpty(ewsUrl2))
				{
					string text = "EWS Url is null or empty, so unable to communicate with Exchange.  Won't send a mail.";
					ULS.SendTraceTag(6137500u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, text);
					ewsResponse = new EwsResponse(EwsResponseCode.ErrorNoEwsUrl, text);
				}
				else
				{
					val.Timeout = 10000;
					ewsResponse = SetEwsUrlAndSendMailMessage(val, partitionId, exchangeSettings, mailMessage, identityContext, useMailboxAsFrom, ewsUrl2, doNotSaveCopy);
					if (ewsResponse.ResponseCode == EwsResponseCode.NoError && isCacheEnabled)
					{
						exchangeUrlCacheManager.CacheEwsUrl(exchangeSettings.UserEmail, ewsUrl2);
					}
				}
			}
		}
		return ewsResponse;
	}

	private static Guid GetPartitionId(SPSiteSubscription siteSubscription)
	{
		Guid guid;
		if (siteSubscription == null)
		{
			guid = SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default);
			string output = "siteSubscription is null, so the default partition ID will be used.";
			ULS.SendTraceTag(6355137u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, output);
		}
		else
		{
			guid = SPSiteSubscriptionIdentifier.op_Implicit(siteSubscription.Id);
			string output2 = "Returning tenant's partition ID: {0}";
			ULS.SendTraceTag(6355138u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, output2, guid);
		}
		return guid;
	}

	private static Tuple<bool, string> GetSenderEmailInfo(MailContext context, MailMessage mailMessage)
	{
		Tuple<bool, string> senderEmailInfoFromCurrentUser = GetSenderEmailInfoFromCurrentUser(context, mailMessage);
		if (senderEmailInfoFromCurrentUser != null)
		{
			return senderEmailInfoFromCurrentUser;
		}
		string text = null;
		if (mailMessage.To.Count > 0)
		{
			text = mailMessage.To[0].Host;
		}
		if (string.IsNullOrEmpty(text))
		{
			string output = "Unable to find a domain name to use with the system mailbox.  Return value will be null.";
			ULS.SendTraceTag(6355139u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, output);
			return null;
		}
		string text2 = "SystemMailbox{e0dc1c29-89c3-4034-b678-e6c29d823ed9}@" + text;
		string output2 = "Found a domain name to use with the system mailbox.  Return value will be {0}.";
		ULS.SendTraceTag(6355140u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, output2, text2);
		return new Tuple<bool, string>(item1: false, text2);
	}

	private static Tuple<bool, string> GetSenderEmailInfoFromCurrentUser(MailContext context, MailMessage mailMessage)
	{
		string text = null;
		SPUser val = ((context.Web != null) ? context.Web.CurrentUser : null);
		if (val != null)
		{
			text = val.Email;
		}
		if (string.IsNullOrEmpty(text))
		{
			string output = "Current user or email is null or empty; returning null to attempt fall back to the system mailbox.";
			ULS.SendTraceTag(6355141u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output);
			return null;
		}
		if (!SPMailMessageHelper.TryCreateMailAddress(text, out var result))
		{
			string output2 = "Current user's email [{0}] is invalid; returning null to attempt fall back to the system mailbox.";
			ULS.SendTraceTag(6355142u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output2, text);
			return null;
		}
		if (IsForceSystemMailboxEnabled(context))
		{
			string output3 = "Forcing use of the system mailbox.";
			ULS.SendTraceTag(6355143u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output3);
			return GetSystemMailboxSenderEmailInfo(result);
		}
		if (SPMailMessageHelper.IsOutgoingMailDelegateAllowOtherSenderEnabled())
		{
			if (SPMailMessageHelper.IsFromUser(mailMessage, result.Address))
			{
				string output4 = "Using the current user's email [{0}].";
				ULS.SendTraceTag(7635410u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output4, text);
				return new Tuple<bool, string>(item1: true, text);
			}
			string output5 = "The email is not from the current user, so use the system mailbox.";
			ULS.SendTraceTag(7635411u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output5);
			return GetSystemMailboxSenderEmailInfo(result);
		}
		string output6 = "Using the current user's email [{0}].";
		ULS.SendTraceTag(6355146u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output6, text);
		return new Tuple<bool, string>(item1: true, text);
	}

	private static Tuple<bool, string> GetSystemMailboxSenderEmailInfo(MailAddress currentUserEmailAddress)
	{
		string host = currentUserEmailAddress.Host;
		string output;
		if (string.IsNullOrEmpty(host))
		{
			output = "Unable to find a domain name to use with the system mailbox.  Returning null to attempt fall back to another system mailbox.";
			ULS.SendTraceTag(6355144u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, output);
			return null;
		}
		string text = "SystemMailbox{e0dc1c29-89c3-4034-b678-e6c29d823ed9}@" + host;
		output = "Found a domain name to use with the system mailbox.  Return value will be {0}.";
		ULS.SendTraceTag(6355145u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, output, text);
		return new Tuple<bool, string>(item1: false, text);
	}

	private static string GetSendMailErrorMessage(string toRecipients, string subject, SendMailMessageResponse sendResponse)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "Failed sending mail{0}. Mail Subject: {1}. Error code: {2}. Exception while sending mail: {3}", toRecipients, subject, sendResponse.ResponseCode, (sendResponse.InnerException != null) ? sendResponse.InnerException.ToString() : null);
	}

	private static void HandleEwsResponse(EwsResponse response, object[] objOfInterestArray, SPReliabilityMonitor monitor)
	{
		ULS.SendTraceTag(6625123u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "HandleEwsResponse called with response code: {0}", response.ResponseCode);
		switch (response.ResponseCode)
		{
		case EwsResponseCode.NoError:
			monitor.Success();
			objOfInterestArray[2] = true;
			break;
		case EwsResponseCode.ErrorNoEwsUrl:
		{
			string message4 = response.Message;
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(6137501u), message4);
			objOfInterestArray[3] = true;
			break;
		}
		case EwsResponseCode.ErrorInvalidEwsUrl:
		{
			string message3 = response.Message;
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6625152u), message3);
			objOfInterestArray[2] = false;
			break;
		}
		case EwsResponseCode.ErrorNoSender:
		{
			string message2 = response.Message;
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7635414u), message2);
			objOfInterestArray[2] = false;
			break;
		}
		case EwsResponseCode.ErrorSendFailure:
		{
			string message = response.Message;
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6137507u), message);
			objOfInterestArray[2] = false;
			break;
		}
		}
	}

	private static bool IsEwsMailTryAutodiscoverDomainEnabled(MailContext mailContext)
	{
		return true;
	}

	private static bool IsEwsMailUseSystemMailboxClaimEnabled(MailContext mailContext)
	{
		return false;
	}

	private static bool IsForceSystemMailboxEnabled(MailContext mailContext)
	{
		return false;
	}

	private static EwsResponse SendMailMessage(ExchangeWrapper exchangeWrapper, Guid partitionId, ExchangeSettings exchangeSettings, MailMessage mailMessage, SPIdentityContext identityContext, bool useMailboxAsFrom, bool doNotSaveCopy)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected I4, but got Unknown
		string subject = mailMessage.Subject;
		string text = string.Empty;
		string text2 = string.Empty;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose))
		{
			text = " Stack Trace: " + new StackTrace().ToString();
			text2 = " to recipients: " + mailMessage.To.ToString();
		}
		ULS.SendTraceTag(6137504u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Beginning to send mail{0}. Mail Subject: {1}.{2}", text2, subject, text);
		SPMailMessageHelper.ResetAttachmentStreams(mailMessage);
		SendMailMessageResponse val = exchangeWrapper.SendMailMessage(partitionId, exchangeSettings, mailMessage, true, identityContext, doNotSaveCopy, useMailboxAsFrom);
		SendMailMessageResponseCode responseCode = val.ResponseCode;
		EwsResponse result;
		switch ((int)responseCode)
		{
		case 0:
			result = new EwsResponse(EwsResponseCode.NoError, null);
			ULS.SendTraceTag(6137505u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Succeeded sending mail{0}. Mail Subject: {1}.{2}", text2, subject, text);
			break;
		case 2:
		case 4:
		{
			string sendMailErrorMessage3 = GetSendMailErrorMessage(text2, subject, val);
			sendMailErrorMessage3 = "The EWS URL is invalid.  The caller will decide whether to retry.  " + sendMailErrorMessage3;
			result = new EwsResponse(EwsResponseCode.ErrorInvalidEwsUrl, sendMailErrorMessage3);
			ULS.SendTraceTag(6625153u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, sendMailErrorMessage3);
			break;
		}
		case 6:
		{
			string sendMailErrorMessage2 = GetSendMailErrorMessage(text2, subject, val);
			sendMailErrorMessage2 = "Exchange was configured with no sender mailbox address.  The caller will decide whether to retry.  " + sendMailErrorMessage2;
			result = new EwsResponse(EwsResponseCode.ErrorNoSender, sendMailErrorMessage2);
			ULS.SendTraceTag(7635413u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, sendMailErrorMessage2);
			break;
		}
		default:
		{
			string sendMailErrorMessage = GetSendMailErrorMessage(text2, subject, val);
			ULS.SendTraceTag(6137506u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, sendMailErrorMessage);
			result = new EwsResponse(EwsResponseCode.ErrorSendFailure, sendMailErrorMessage);
			break;
		}
		}
		return result;
	}

	private static EwsResponse SetEwsUrlAndSendMailMessage(ExchangeWrapper exchangeWrapper, Guid partitionId, ExchangeSettings exchangeSettings, MailMessage mailMessage, SPIdentityContext identityContext, bool useMailboxAsFrom, string ewsUrl, bool doNotSaveCopy)
	{
		ULS.SendTraceTag(6137502u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "EWS URL for this request: {0}", ewsUrl);
		exchangeSettings.EwsUrl = ewsUrl;
		return SendMailMessage(exchangeWrapper, partitionId, exchangeSettings, mailMessage, identityContext, useMailboxAsFrom, doNotSaveCopy);
	}

	private static string GetEwsUrlUsingAutodiscoverDomain(ExchangeSettings exchangeSettings)
	{
		string text = null;
		string autodiscoverDomain = exchangeSettings.AutodiscoverDomain;
		if (string.IsNullOrEmpty(autodiscoverDomain))
		{
			ULS.SendTraceTag(6866339u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "ExchangeSettings.AutodiscoverDomain property is null or empty.");
		}
		else
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "https://{0}/EWS/Exchange.asmx", new object[1] { autodiscoverDomain });
			Uri result = null;
			if (!Uri.TryCreate(text2, UriKind.Absolute, out result))
			{
				ULS.SendTraceTag(6866368u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Potential EWS URL [{0}] based on the ExchangeSettings.AutodiscoverDomain property value is invalid.  Will rely on Autodiscover to get the EWS URL.", text2);
			}
			else
			{
				text = text2;
				ULS.SendTraceTag(6866369u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Will attempt EWS URL [{0}] based on the ExchangeSettings.AutodiscoverDomain property value.", text);
			}
		}
		return text;
	}

	private static SPIdentityContext CreateSystemMailboxIdentityContext(string systemMailboxEmail)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ULS.SendTraceTag(7635415u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Creating an SMTP claim for {0}", systemMailboxEmail);
		Claim item = new Claim(SPClaimTypes.SMTP, systemMailboxEmail);
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.NonPublic;
		Type typeFromHandle = typeof(SPIdentityContext);
		Binder binder = null;
		ParameterModifier[] modifiers = null;
		Type[] types = new Type[1] { typeof(IEnumerable<Claim>) };
		MethodInfo method = typeFromHandle.GetMethod("Create", bindingAttr, binder, types, modifiers);
		SPIdentityContext result = null;
		if (method != null)
		{
			List<Claim> list = new List<Claim>();
			list.Add(item);
			object[] parameters = new object[1] { list };
			try
			{
				object obj = method.Invoke(null, parameters);
				result = (SPIdentityContext)((obj is SPIdentityContext) ? obj : null);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(7635416u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, "Failed creating an identity for system mailbox {0}", systemMailboxEmail);
			}
		}
		return result;
	}
}
