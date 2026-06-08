using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPOmsMobileFacade
{
	private class AlertInfo
	{
		public Guid AlertId { get; set; }

		public Guid SiteId { get; set; }

		public Guid WebId { get; set; }

		public int UserId { get; set; }

		public int AlertType { get; set; }

		public string Recipient { get; set; }

		public string MessageText { get; set; }

		public Uri EntityUrl { get; set; }

		public string Properties { get; set; }
	}

	private int m_MessagesInCache;

	private int m_QueueSize = 255;

	private Dictionary<SPMobileMessagingAccount, List<SPMobileMessage>> m_MessageCache = new Dictionary<SPMobileMessagingAccount, List<SPMobileMessage>>(new AccountComparer());

	private Dictionary<Guid, SPMobileMessagingAccount> m_AccountPool = new Dictionary<Guid, SPMobileMessagingAccount>();

	internal int QueueSize
	{
		get
		{
			return m_QueueSize;
		}
		set
		{
			if (value > 0)
			{
				m_QueueSize = value;
				return;
			}
			string text = "[QueueSize - must be greater than 0.]";
			ULS.SendTraceTag(1651257652u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] {0}", text);
			throw new SPException(text);
		}
	}

	internal void AddToQueue(Guid alertId, Guid siteId, Guid webId, int userId, int alertType, string recipient, string messageText, string entityUrl, string propertiesText)
	{
		SPMobileMessagingAccount sPMobileMessagingAccount = null;
		try
		{
			AlertInfo alertInfo = new AlertInfo();
			alertInfo.AlertId = alertId;
			alertInfo.SiteId = siteId;
			alertInfo.WebId = webId;
			alertInfo.UserId = userId;
			alertInfo.AlertType = alertType;
			alertInfo.Recipient = recipient;
			alertInfo.MessageText = string.Format(CultureInfo.InvariantCulture, "{0} ", new object[1] { messageText });
			alertInfo.EntityUrl = (string.IsNullOrEmpty(entityUrl) ? null : new Uri(entityUrl));
			alertInfo.Properties = propertiesText;
			AlertInfo alertInfo2 = alertInfo;
			sPMobileMessagingAccount = GetCachedSmsAccount(alertInfo2.SiteId);
			if (sPMobileMessagingAccount == null || !sPMobileMessagingAccount.IsValidAccount())
			{
				throw new SPException("Outbounding Sms account is not available or invalid.");
			}
			AddToQueue(sPMobileMessagingAccount, alertInfo2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1651257653u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [AddToQueue - {0}]", ex.Message);
			throw;
		}
	}

	internal void FlushQueue()
	{
		try
		{
			FlushQueue(isForcibly: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1651257654u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [FlushQueue - {0}]", ex.Message);
			throw;
		}
	}

	internal SPMobileMessagingAccount GetOutboundSmsAccount(SPWebApplication webApp)
	{
		SPMobileMessagingAccount outboundSmsServiceAccount = webApp.OutboundSmsServiceAccount;
		if (outboundSmsServiceAccount == null)
		{
			outboundSmsServiceAccount = SPAdministrationWebApplication.Local.OutboundSmsServiceAccount;
		}
		return outboundSmsServiceAccount;
	}

	private void AddToQueue(SPMobileMessagingAccount account, AlertInfo alertInfo)
	{
		if (account == null)
		{
			throw new ArgumentNullException("account");
		}
		SPMobileMessage sPMobileMessage = BuildSmsMessage(account, alertInfo);
		sPMobileMessage.AttachedData = alertInfo;
		AddToQueue(account, sPMobileMessage);
	}

	private void FlushQueue(bool isForcibly)
	{
		if (m_MessagesInCache == 0)
		{
			return;
		}
		if (m_MessagesInCache >= QueueSize)
		{
			isForcibly = true;
		}
		foreach (SPMobileMessagingAccount key in m_MessageCache.Keys)
		{
			FlushQueue(key, isForcibly);
		}
		if (m_MessagesInCache == 0)
		{
			return;
		}
		throw new SPException("Mis-matched message in cache after flush.");
	}

	private void FlushQueue(SPMobileMessagingAccount account, bool isForcibly)
	{
		List<SPMobileMessage> value = null;
		if (!m_MessageCache.TryGetValue(account, out value) || value == null || value.Count == 0)
		{
			return;
		}
		int batchSize = account.ServiceProvider.BatchSize;
		if (!isForcibly && value.Count < batchSize)
		{
			return;
		}
		SPMobileMessageBatchPackage sPMobileMessageBatchPackage = new SPMobileMessageBatchPackage();
		foreach (SPMobileMessage item in value)
		{
			sPMobileMessageBatchPackage.AddMessage(item);
		}
		List<SPMobileMessageDeliveryReport> list = null;
		SPMobileMessageWebService sPMobileMessageWebService = new SPMobileMessageWebService(account);
		list = sPMobileMessageWebService.BatchSendMessages(sPMobileMessageBatchPackage);
		WriteLogsForBatchSend(sPMobileMessageBatchPackage, list);
		CleanUp(value);
		if (IsServiceAvailable(list) && TryUpdateAccount(list, account))
		{
			SaveAccount(ref account, isForcibly: true);
		}
	}

	private void SendOneMessage(ref SPMobileMessagingAccount account, SPMobileMessage message)
	{
		string messageXml = MessageToXml(message);
		SPMobileMessageWebService sPMobileMessageWebService = new SPMobileMessageWebService(account);
		SPMobileMessageDeliveryReport report = sPMobileMessageWebService.SendMessage(messageXml);
		WriteLogsForSingleSend(report, message);
		if (IsServiceAvailable(report) && TryUpdateSP(report, account))
		{
			SaveAccount(ref account, isForcibly: true);
		}
	}

	private void AddToQueue(SPMobileMessagingAccount account, SPMobileMessage mobileMessage)
	{
		if (account.ServiceProvider.BatchSize > 0)
		{
			if (!m_MessageCache.ContainsKey(account))
			{
				m_MessageCache[account] = new List<SPMobileMessage>();
			}
			m_MessageCache[account].Add(mobileMessage);
			m_MessagesInCache++;
			if (m_MessagesInCache < QueueSize)
			{
				FlushQueue(account, isForcibly: false);
			}
			else
			{
				FlushQueue(isForcibly: true);
			}
		}
		else
		{
			SendOneMessage(ref account, mobileMessage);
		}
	}

	private void CleanUp(List<SPMobileMessage> messageCollection)
	{
		m_MessagesInCache -= messageCollection.Count;
		if (m_MessagesInCache < 0)
		{
			throw new SPException("Mis-calculated message in cache!");
		}
		messageCollection.Clear();
	}

	private static NameValueCollection ParseProperties(string propertiesText)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (string.IsNullOrEmpty(propertiesText))
		{
			return nameValueCollection;
		}
		using StringReader input = new StringReader(propertiesText);
		using XmlReader xmlReader = XmlReader.Create(input);
		xmlReader.MoveToContent();
		xmlReader.ReadToDescendant("property");
		do
		{
			string attribute = xmlReader.GetAttribute("name");
			string attribute2 = xmlReader.GetAttribute("value");
			if (attribute != null && attribute2 != null)
			{
				nameValueCollection.Add(attribute, attribute2);
			}
		}
		while (xmlReader.Read());
		return nameValueCollection;
	}

	private static bool IsUserCredentialAvailable(SPMobileMessagingAccount account)
	{
		if (string.IsNullOrEmpty(account.UserId))
		{
			return false;
		}
		return account.Password != null;
	}

	private static SPMobileMessage BuildSmsMessage(SPMobileMessagingAccount account, AlertInfo info)
	{
		SPMobileMessagingAccount sPMobileMessagingAccount = new SPMobileMessagingAccount(account);
		NameValueCollection nameValueCollection = null;
		if (IsFullTrustMode(account) && !IsUserCredentialAvailable(account))
		{
			sPMobileMessagingAccount.UserId = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { info.SiteId, info.UserId });
			sPMobileMessagingAccount.Password = SPSecureString.FromString(string.Empty);
		}
		nameValueCollection = ParseProperties(info.Properties);
		if (nameValueCollection.Get("webId") == null)
		{
			nameValueCollection.Add("webId", info.WebId.ToString());
		}
		SPMobileMessageSmsBuilder sPMobileMessageSmsBuilder = new SPMobileMessageSmsBuilder(sPMobileMessagingAccount);
		sPMobileMessageSmsBuilder.AddRecipient(info.Recipient);
		sPMobileMessageSmsBuilder.SourceType = "spAlert";
		sPMobileMessageSmsBuilder.StartTextMessage();
		sPMobileMessageSmsBuilder.AddChunk(info.MessageText);
		if (info.EntityUrl != null && SendUrl(nameValueCollection))
		{
			sPMobileMessageSmsBuilder.AddChunk(info.EntityUrl.AbsoluteUri);
		}
		sPMobileMessageSmsBuilder.EndTextMessage(5, hasPageNo: true, int.MaxValue);
		if (IsFullTrustMode(account) && nameValueCollection != null)
		{
			sPMobileMessageSmsBuilder.AddCustomProperties(nameValueCollection);
		}
		return sPMobileMessageSmsBuilder.Message;
	}

	private static bool SendUrl(NameValueCollection properties)
	{
		bool result = false;
		if (properties == null)
		{
			return result;
		}
		string text = properties["SendUrlInSms"];
		if (text == null)
		{
			return result;
		}
		try
		{
			result = bool.Parse(text);
		}
		catch (FormatException)
		{
		}
		return result;
	}

	private static SPWebApplication FindApplication(Guid siteId)
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		if (local == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", siteId.ToString(string.Empty, CultureInfo.InvariantCulture)));
		}
		SPSiteLookupInfo sPSiteLookupInfo = local.LookupSite(siteId);
		if (sPSiteLookupInfo == null)
		{
			string strMessage = string.Format(CultureInfo.InvariantCulture, "Can not find site by id[{0}]", new object[1] { siteId });
			throw new SPException(strMessage);
		}
		return GetApplication(local, sPSiteLookupInfo.ApplicationId);
	}

	public static SPWebApplication GetApplication(Guid webAppId)
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		if (local == null)
		{
			string text = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[1] { text })));
		}
		return GetApplication(local, webAppId);
	}

	private static SPWebApplication GetApplication(SPConfigurationDatabase configDb, Guid webAppId)
	{
		if (configDb == null || webAppId == Guid.Empty)
		{
			string text = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[1] { text })));
		}
		SPPersistedObject sPPersistedObject = configDb.GetObject(webAppId);
		if (sPPersistedObject == null)
		{
			string text2 = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[1] { text2 })));
		}
		return (SPWebApplication)sPPersistedObject;
	}

	private static bool EnsureSP(ref SPMobileMessagingAccount account)
	{
		if (!account.IsValidAccount())
		{
			throw new SPException("The account passed in is invalid.");
		}
		if (account.ServiceProvider != null)
		{
			return false;
		}
		account.UpdateServiceProvider();
		if (account.ServiceProvider == null || !account.ServiceProvider.IsValid)
		{
			string strMessage = string.Format(CultureInfo.InvariantCulture, "Can't get service info from {0}.", new object[1] { account.ServiceUrl });
			throw new SPException(strMessage);
		}
		return true;
	}

	private static bool SPUpdated(SPMobileMessageDeliveryReport report)
	{
		return report.ServiceUpdateTime != OmsWebServiceSpec.InitialServiceUpdateTime;
	}

	private static bool IsFullTrustMode(SPMobileMessagingAccount account)
	{
		return account.ServiceProvider.AuthenticationType == SPMobileMessageServiceProvider.AuthenticationTypes.FullTrust;
	}

	private static bool IsServiceAvailable(SPMobileMessageDeliveryReport report)
	{
		return report.ErrorCode == SPMobileMessageServiceErrorCode.Success;
	}

	private static bool IsServiceAvailable(List<SPMobileMessageDeliveryReport> reports)
	{
		if (reports == null || reports.Count == 0)
		{
			return false;
		}
		if (reports.Count == 1)
		{
			return IsServiceAvailable(reports[0]);
		}
		return true;
	}

	private static bool IsXmsDelivered(SPMobileMessageDeliveryReport report)
	{
		if (IsServiceAvailable(report))
		{
			SPMobileMessageDeliveryCode deliveryCode = report.GetDeliveryCode();
			if (deliveryCode == SPMobileMessageDeliveryCode.Succeeded || deliveryCode == SPMobileMessageDeliveryCode.ServiceUpdated)
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryUpdateSP(SPMobileMessageDeliveryReport report, SPMobileMessagingAccount account)
	{
		if (SPUpdated(report) && account.CheckServiceUpdate(report.ServiceUpdateTime))
		{
			return true;
		}
		return false;
	}

	private static bool TryUpdateAccount(List<SPMobileMessageDeliveryReport> reports, SPMobileMessagingAccount account)
	{
		if (reports == null || reports.Count == 0)
		{
			return false;
		}
		foreach (SPMobileMessageDeliveryReport report in reports)
		{
			if (TryUpdateSP(report, account))
			{
				return true;
			}
		}
		return false;
	}

	private static void WriteLogsForBatchSend(SPMobileMessageBatchPackage package, List<SPMobileMessageDeliveryReport> reports)
	{
		if (!IsServiceAvailable(reports))
		{
			string text = string.Empty;
			string text2 = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPMobileMessage message in package.Messages)
			{
				AlertInfo alertInfo = (AlertInfo)message.AttachedData;
				text2 = ((text2.Length == 0) ? "{0}/{1}/{2}" : "|{0}/{1}/{2}");
				text = string.Format(CultureInfo.InvariantCulture, text2, new object[3] { alertInfo.AlertId, alertInfo.UserId, alertInfo.AlertType });
			}
			string text3 = ((reports != null && reports.Count > 0) ? SPErrorCodeHelper.ToDescription(reports[0].ErrorCode) : "The response xml returned is null or empty.");
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[2] { text, text3 });
			ULS.SendTraceTag(1651257655u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [Unable to connect to SP while batch-sending alerts] {0}", stringBuilder.ToString());
			return;
		}
		foreach (SPMobileMessageDeliveryReport report in reports)
		{
			WriteLogsForSingleSend(report, package.GetMessage(report.MessageId));
		}
	}

	private static void WriteLogsForSingleSend(SPMobileMessageDeliveryReport report, SPMobileMessage message)
	{
		string empty = string.Empty;
		string text = string.Empty;
		string empty2 = string.Empty;
		if (message != null)
		{
			AlertInfo alertInfo = (AlertInfo)message.AttachedData;
			text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", new object[3] { alertInfo.AlertId, alertInfo.UserId, alertInfo.AlertType });
		}
		if (IsXmsDelivered(report))
		{
			empty2 = text;
			ULS.SendTraceTag(1651257656u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "[SPOmsMobileFacade] [Message of the following alert is delivered successfully] [{0}].", empty2);
		}
		else if (!IsServiceAvailable(report))
		{
			empty2 = string.Format(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[2]
			{
				text,
				BuildFailureReport(report)
			});
			empty = "[SPOmsMobileFacade] [Unable to connect to SP while sending alert] {0}";
			ULS.SendTraceTag(1651257657u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, empty, empty2);
		}
		else
		{
			empty2 = string.Format(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[2]
			{
				text,
				BuildDeliveryReport(report)
			});
			empty = "[SPOmsMobileFacade] [Unable to delivery the message for alert] {0}";
			ULS.SendTraceTag(1651257697u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, empty, empty2);
		}
	}

	private static string BuildFailureReport(SPMobileMessageDeliveryReport report)
	{
		string text = SPErrorCodeHelper.ToDescription(report.ErrorCode);
		return string.Format(CultureInfo.InvariantCulture, " {0} - {1}", new object[2] { text, report.ErrorText });
	}

	private static string BuildDeliveryReport(SPMobileMessageDeliveryReport report)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < report.Items.Count; i++)
		{
			SPMobileMessageDeliveryReportItem sPMobileMessageDeliveryReportItem = report.Items[i];
			string text = (string.IsNullOrEmpty(sPMobileMessageDeliveryReportItem.Content) ? SPDeliveryCodeHelper.ToDescription(sPMobileMessageDeliveryReportItem.DeliveryCode) : sPMobileMessageDeliveryReportItem.Content);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { sPMobileMessageDeliveryReportItem.DeliveryCode, text });
		}
		return stringBuilder.ToString();
	}

	private static string MessageToXml(SPMobileMessage mobileMessage)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter output = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			mobileMessage.BuildXml(XmlWriter.Create(output));
		}
		return stringBuilder.ToString();
	}

	private void SaveAccount(ref SPMobileMessagingAccount account, bool isForcibly)
	{
		bool flag = EnsureSP(ref account);
		if (isForcibly || flag)
		{
			account.TryUpdate();
		}
	}

	private void UpdateCachedSmsAccount(SPWebApplication webApp, SPMobileMessagingAccount account)
	{
		if (m_AccountPool.ContainsKey(webApp.Id))
		{
			m_AccountPool.Remove(webApp.Id);
		}
		m_AccountPool[webApp.Id] = account;
	}

	private SPMobileMessagingAccount GetCachedSmsAccount(SPWebApplication webApp)
	{
		if (m_AccountPool.ContainsKey(webApp.Id))
		{
			return m_AccountPool[webApp.Id];
		}
		SPMobileMessagingAccount account = GetOutboundSmsAccount(webApp);
		if (account != null && account.IsValidAccount())
		{
			SaveAccount(ref account, isForcibly: false);
			UpdateCachedSmsAccount(webApp, account);
		}
		return account;
	}

	private SPMobileMessagingAccount GetCachedSmsAccount(Guid siteId)
	{
		SPMobileMessagingAccount sPMobileMessagingAccount = null;
		try
		{
			SPWebApplication webApp = FindApplication(siteId);
			return GetCachedSmsAccount(webApp);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(895642928u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPOmsMobileFacade] [GetCachedSmsAccount - An exception is thrown while retrieving outbound mobile account: {0}]", ex.Message);
			throw;
		}
	}
}
