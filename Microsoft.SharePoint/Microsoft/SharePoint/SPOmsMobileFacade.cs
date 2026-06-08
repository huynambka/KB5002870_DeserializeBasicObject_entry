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

namespace Microsoft.SharePoint
{
	// Token: 0x02001542 RID: 5442
	internal class SPOmsMobileFacade
	{
		// Token: 0x1700445F RID: 17503
		// (get) Token: 0x0600DED6 RID: 57046 RVA: 0x0057E2E8 File Offset: 0x0057C4E8
		// (set) Token: 0x0600DED7 RID: 57047 RVA: 0x0057E2F0 File Offset: 0x0057C4F0
		internal int QueueSize
		{
			get
			{
				return this.m_QueueSize;
			}
			set
			{
				if (value > 0)
				{
					this.m_QueueSize = value;
					return;
				}
				string text = "[QueueSize - must be greater than 0.]";
				ULS.SendTraceTag(1651257652U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] {0}", new object[] { text });
				throw new SPException(text);
			}
		}

		// Token: 0x0600DED8 RID: 57048 RVA: 0x0057E338 File Offset: 0x0057C538
		internal void AddToQueue(Guid alertId, Guid siteId, Guid webId, int userId, int alertType, string recipient, string messageText, string entityUrl, string propertiesText)
		{
			try
			{
				SPOmsMobileFacade.AlertInfo alertInfo = new SPOmsMobileFacade.AlertInfo
				{
					AlertId = alertId,
					SiteId = siteId,
					WebId = webId,
					UserId = userId,
					AlertType = alertType,
					Recipient = recipient,
					MessageText = string.Format(CultureInfo.InvariantCulture, "{0} ", new object[] { messageText }),
					EntityUrl = (string.IsNullOrEmpty(entityUrl) ? null : new Uri(entityUrl)),
					Properties = propertiesText
				};
				SPMobileMessagingAccount cachedSmsAccount = this.GetCachedSmsAccount(alertInfo.SiteId);
				if (cachedSmsAccount == null || !cachedSmsAccount.IsValidAccount())
				{
					throw new SPException("Outbounding Sms account is not available or invalid.");
				}
				this.AddToQueue(cachedSmsAccount, alertInfo);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651257653U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [AddToQueue - {0}]", new object[] { ex.Message });
				throw;
			}
		}

		// Token: 0x0600DED9 RID: 57049 RVA: 0x0057E42C File Offset: 0x0057C62C
		internal void FlushQueue()
		{
			try
			{
				this.FlushQueue(true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651257654U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [FlushQueue - {0}]", new object[] { ex.Message });
				throw;
			}
		}

		// Token: 0x0600DEDA RID: 57050 RVA: 0x0057E47C File Offset: 0x0057C67C
		internal SPMobileMessagingAccount GetOutboundSmsAccount(SPWebApplication webApp)
		{
			SPMobileMessagingAccount spmobileMessagingAccount = webApp.OutboundSmsServiceAccount;
			if (spmobileMessagingAccount == null)
			{
				spmobileMessagingAccount = SPAdministrationWebApplication.Local.OutboundSmsServiceAccount;
			}
			return spmobileMessagingAccount;
		}

		// Token: 0x0600DEDB RID: 57051 RVA: 0x0057E4A0 File Offset: 0x0057C6A0
		private void AddToQueue(SPMobileMessagingAccount account, SPOmsMobileFacade.AlertInfo alertInfo)
		{
			if (account == null)
			{
				throw new ArgumentNullException("account");
			}
			SPMobileMessage spmobileMessage = SPOmsMobileFacade.BuildSmsMessage(account, alertInfo);
			spmobileMessage.AttachedData = alertInfo;
			this.AddToQueue(account, spmobileMessage);
		}

		// Token: 0x0600DEDC RID: 57052 RVA: 0x0057E4D4 File Offset: 0x0057C6D4
		private void FlushQueue(bool isForcibly)
		{
			if (this.m_MessagesInCache == 0)
			{
				return;
			}
			if (this.m_MessagesInCache >= this.QueueSize)
			{
				isForcibly = true;
			}
			foreach (SPMobileMessagingAccount spmobileMessagingAccount in this.m_MessageCache.Keys)
			{
				this.FlushQueue(spmobileMessagingAccount, isForcibly);
			}
			if (this.m_MessagesInCache != 0)
			{
				throw new SPException("Mis-matched message in cache after flush.");
			}
		}

		// Token: 0x0600DEDD RID: 57053 RVA: 0x0057E55C File Offset: 0x0057C75C
		private void FlushQueue(SPMobileMessagingAccount account, bool isForcibly)
		{
			List<SPMobileMessage> list = null;
			if (!this.m_MessageCache.TryGetValue(account, out list))
			{
				return;
			}
			if (list == null || list.Count == 0)
			{
				return;
			}
			int batchSize = account.ServiceProvider.BatchSize;
			if (!isForcibly && list.Count < batchSize)
			{
				return;
			}
			SPMobileMessageBatchPackage spmobileMessageBatchPackage = new SPMobileMessageBatchPackage();
			foreach (SPMobileMessage spmobileMessage in list)
			{
				spmobileMessageBatchPackage.AddMessage(spmobileMessage);
			}
			SPMobileMessageWebService spmobileMessageWebService = new SPMobileMessageWebService(account);
			List<SPMobileMessageDeliveryReport> list2 = spmobileMessageWebService.BatchSendMessages(spmobileMessageBatchPackage);
			SPOmsMobileFacade.WriteLogsForBatchSend(spmobileMessageBatchPackage, list2);
			this.CleanUp(list);
			if (SPOmsMobileFacade.IsServiceAvailable(list2) && SPOmsMobileFacade.TryUpdateAccount(list2, account))
			{
				this.SaveAccount(ref account, true);
			}
		}

		// Token: 0x0600DEDE RID: 57054 RVA: 0x0057E62C File Offset: 0x0057C82C
		private void SendOneMessage(ref SPMobileMessagingAccount account, SPMobileMessage message)
		{
			string text = SPOmsMobileFacade.MessageToXml(message);
			SPMobileMessageWebService spmobileMessageWebService = new SPMobileMessageWebService(account);
			SPMobileMessageDeliveryReport spmobileMessageDeliveryReport = spmobileMessageWebService.SendMessage(text);
			SPOmsMobileFacade.WriteLogsForSingleSend(spmobileMessageDeliveryReport, message);
			if (SPOmsMobileFacade.IsServiceAvailable(spmobileMessageDeliveryReport) && SPOmsMobileFacade.TryUpdateSP(spmobileMessageDeliveryReport, account))
			{
				this.SaveAccount(ref account, true);
			}
		}

		// Token: 0x0600DEDF RID: 57055 RVA: 0x0057E674 File Offset: 0x0057C874
		private void AddToQueue(SPMobileMessagingAccount account, SPMobileMessage mobileMessage)
		{
			if (account.ServiceProvider.BatchSize <= 0)
			{
				this.SendOneMessage(ref account, mobileMessage);
				return;
			}
			if (!this.m_MessageCache.ContainsKey(account))
			{
				this.m_MessageCache[account] = new List<SPMobileMessage>();
			}
			this.m_MessageCache[account].Add(mobileMessage);
			this.m_MessagesInCache++;
			if (this.m_MessagesInCache < this.QueueSize)
			{
				this.FlushQueue(account, false);
				return;
			}
			this.FlushQueue(true);
		}

		// Token: 0x0600DEE0 RID: 57056 RVA: 0x0057E6F6 File Offset: 0x0057C8F6
		private void CleanUp(List<SPMobileMessage> messageCollection)
		{
			this.m_MessagesInCache -= messageCollection.Count;
			if (this.m_MessagesInCache < 0)
			{
				throw new SPException("Mis-calculated message in cache!");
			}
			messageCollection.Clear();
		}

		// Token: 0x0600DEE1 RID: 57057 RVA: 0x0057E728 File Offset: 0x0057C928
		private static NameValueCollection ParseProperties(string propertiesText)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (string.IsNullOrEmpty(propertiesText))
			{
				return nameValueCollection;
			}
			using (StringReader stringReader = new StringReader(propertiesText))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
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
				}
			}
			return nameValueCollection;
		}

		// Token: 0x0600DEE2 RID: 57058 RVA: 0x0057E7CC File Offset: 0x0057C9CC
		private static bool IsUserCredentialAvailable(SPMobileMessagingAccount account)
		{
			return !string.IsNullOrEmpty(account.UserId) && account.Password != null;
		}

		// Token: 0x0600DEE3 RID: 57059 RVA: 0x0057E7EC File Offset: 0x0057C9EC
		private static SPMobileMessage BuildSmsMessage(SPMobileMessagingAccount account, SPOmsMobileFacade.AlertInfo info)
		{
			SPMobileMessagingAccount spmobileMessagingAccount = new SPMobileMessagingAccount(account);
			if (SPOmsMobileFacade.IsFullTrustMode(account) && !SPOmsMobileFacade.IsUserCredentialAvailable(account))
			{
				spmobileMessagingAccount.UserId = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { info.SiteId, info.UserId });
				spmobileMessagingAccount.Password = SPSecureString.FromString(string.Empty);
			}
			NameValueCollection nameValueCollection = SPOmsMobileFacade.ParseProperties(info.Properties);
			if (nameValueCollection.Get("webId") == null)
			{
				nameValueCollection.Add("webId", info.WebId.ToString());
			}
			SPMobileMessageSmsBuilder spmobileMessageSmsBuilder = new SPMobileMessageSmsBuilder(spmobileMessagingAccount);
			spmobileMessageSmsBuilder.AddRecipient(info.Recipient);
			spmobileMessageSmsBuilder.SourceType = "spAlert";
			spmobileMessageSmsBuilder.StartTextMessage();
			spmobileMessageSmsBuilder.AddChunk(info.MessageText);
			if (info.EntityUrl != null && SPOmsMobileFacade.SendUrl(nameValueCollection))
			{
				spmobileMessageSmsBuilder.AddChunk(info.EntityUrl.AbsoluteUri);
			}
			spmobileMessageSmsBuilder.EndTextMessage(5, true, int.MaxValue);
			if (SPOmsMobileFacade.IsFullTrustMode(account) && nameValueCollection != null)
			{
				spmobileMessageSmsBuilder.AddCustomProperties(nameValueCollection);
			}
			return spmobileMessageSmsBuilder.Message;
		}

		// Token: 0x0600DEE4 RID: 57060 RVA: 0x0057E914 File Offset: 0x0057CB14
		private static bool SendUrl(NameValueCollection properties)
		{
			bool flag = false;
			if (properties == null)
			{
				return flag;
			}
			string text = properties["SendUrlInSms"];
			if (text == null)
			{
				return flag;
			}
			try
			{
				flag = bool.Parse(text);
			}
			catch (FormatException)
			{
			}
			return flag;
		}

		// Token: 0x0600DEE5 RID: 57061 RVA: 0x0057E958 File Offset: 0x0057CB58
		private static SPWebApplication FindApplication(Guid siteId)
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local == null)
			{
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { siteId.ToString(string.Empty, CultureInfo.InvariantCulture) }));
			}
			SPSiteLookupInfo spsiteLookupInfo = local.LookupSite(siteId);
			if (spsiteLookupInfo == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Can not find site by id[{0}]", new object[] { siteId });
				throw new SPException(text);
			}
			return SPOmsMobileFacade.GetApplication(local, spsiteLookupInfo.ApplicationId);
		}

		// Token: 0x0600DEE6 RID: 57062 RVA: 0x0057E9E4 File Offset: 0x0057CBE4
		public static SPWebApplication GetApplication(Guid webAppId)
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local == null)
			{
				string text = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[] { text }) }));
			}
			return SPOmsMobileFacade.GetApplication(local, webAppId);
		}

		// Token: 0x0600DEE7 RID: 57063 RVA: 0x0057EA50 File Offset: 0x0057CC50
		private static SPWebApplication GetApplication(SPConfigurationDatabase configDb, Guid webAppId)
		{
			if (configDb == null || webAppId == Guid.Empty)
			{
				string text = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[] { text }) }));
			}
			SPPersistedObject @object = configDb.GetObject(webAppId);
			if (@object == null)
			{
				string text2 = webAppId.ToString(string.Empty, CultureInfo.InvariantCulture);
				throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", new object[] { string.Format(CultureInfo.InvariantCulture, "{0}(Application Id)", new object[] { text2 }) }));
			}
			return (SPWebApplication)@object;
		}

		// Token: 0x0600DEE8 RID: 57064 RVA: 0x0057EB24 File Offset: 0x0057CD24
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
				string text = string.Format(CultureInfo.InvariantCulture, "Can't get service info from {0}.", new object[] { account.ServiceUrl });
				throw new SPException(text);
			}
			return true;
		}

		// Token: 0x0600DEE9 RID: 57065 RVA: 0x0057EB99 File Offset: 0x0057CD99
		private static bool SPUpdated(SPMobileMessageDeliveryReport report)
		{
			return report.ServiceUpdateTime != OmsWebServiceSpec.InitialServiceUpdateTime;
		}

		// Token: 0x0600DEEA RID: 57066 RVA: 0x0057EBAB File Offset: 0x0057CDAB
		private static bool IsFullTrustMode(SPMobileMessagingAccount account)
		{
			return account.ServiceProvider.AuthenticationType == SPMobileMessageServiceProvider.AuthenticationTypes.FullTrust;
		}

		// Token: 0x0600DEEB RID: 57067 RVA: 0x0057EBBB File Offset: 0x0057CDBB
		private static bool IsServiceAvailable(SPMobileMessageDeliveryReport report)
		{
			return report.ErrorCode == SPMobileMessageServiceErrorCode.Success;
		}

		// Token: 0x0600DEEC RID: 57068 RVA: 0x0057EBC6 File Offset: 0x0057CDC6
		private static bool IsServiceAvailable(List<SPMobileMessageDeliveryReport> reports)
		{
			return reports != null && reports.Count != 0 && (reports.Count != 1 || SPOmsMobileFacade.IsServiceAvailable(reports[0]));
		}

		// Token: 0x0600DEED RID: 57069 RVA: 0x0057EBEC File Offset: 0x0057CDEC
		private static bool IsXmsDelivered(SPMobileMessageDeliveryReport report)
		{
			if (SPOmsMobileFacade.IsServiceAvailable(report))
			{
				SPMobileMessageDeliveryCode deliveryCode = report.GetDeliveryCode();
				if (deliveryCode == SPMobileMessageDeliveryCode.Succeeded || deliveryCode == SPMobileMessageDeliveryCode.ServiceUpdated)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600DEEE RID: 57070 RVA: 0x0057EC12 File Offset: 0x0057CE12
		private static bool TryUpdateSP(SPMobileMessageDeliveryReport report, SPMobileMessagingAccount account)
		{
			return SPOmsMobileFacade.SPUpdated(report) && account.CheckServiceUpdate(report.ServiceUpdateTime);
		}

		// Token: 0x0600DEEF RID: 57071 RVA: 0x0057EC30 File Offset: 0x0057CE30
		private static bool TryUpdateAccount(List<SPMobileMessageDeliveryReport> reports, SPMobileMessagingAccount account)
		{
			if (reports == null || reports.Count == 0)
			{
				return false;
			}
			foreach (SPMobileMessageDeliveryReport spmobileMessageDeliveryReport in reports)
			{
				if (SPOmsMobileFacade.TryUpdateSP(spmobileMessageDeliveryReport, account))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600DEF0 RID: 57072 RVA: 0x0057EC94 File Offset: 0x0057CE94
		private static void WriteLogsForBatchSend(SPMobileMessageBatchPackage package, List<SPMobileMessageDeliveryReport> reports)
		{
			if (!SPOmsMobileFacade.IsServiceAvailable(reports))
			{
				string text = string.Empty;
				string text2 = string.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPMobileMessage spmobileMessage in package.Messages)
				{
					SPOmsMobileFacade.AlertInfo alertInfo = (SPOmsMobileFacade.AlertInfo)spmobileMessage.AttachedData;
					text2 = ((text2.Length == 0) ? "{0}/{1}/{2}" : "|{0}/{1}/{2}");
					text = string.Format(CultureInfo.InvariantCulture, text2, new object[] { alertInfo.AlertId, alertInfo.UserId, alertInfo.AlertType });
				}
				string text3 = ((reports != null && reports.Count > 0) ? SPErrorCodeHelper.ToDescription(reports[0].ErrorCode) : "The response xml returned is null or empty.");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[] { text, text3 });
				ULS.SendTraceTag(1651257655U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[SPOmsMobileFacade] [Unable to connect to SP while batch-sending alerts] {0}", new object[] { stringBuilder.ToString() });
				return;
			}
			foreach (SPMobileMessageDeliveryReport spmobileMessageDeliveryReport in reports)
			{
				SPOmsMobileFacade.WriteLogsForSingleSend(spmobileMessageDeliveryReport, package.GetMessage(spmobileMessageDeliveryReport.MessageId));
			}
		}

		// Token: 0x0600DEF1 RID: 57073 RVA: 0x0057EE2C File Offset: 0x0057D02C
		private static void WriteLogsForSingleSend(SPMobileMessageDeliveryReport report, SPMobileMessage message)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			if (message != null)
			{
				SPOmsMobileFacade.AlertInfo alertInfo = (SPOmsMobileFacade.AlertInfo)message.AttachedData;
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", new object[] { alertInfo.AlertId, alertInfo.UserId, alertInfo.AlertType });
			}
			if (SPOmsMobileFacade.IsXmsDelivered(report))
			{
				text3 = text2;
				ULS.SendTraceTag(1651257656U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "[SPOmsMobileFacade] [Message of the following alert is delivered successfully] [{0}].", new object[] { text3 });
				return;
			}
			if (!SPOmsMobileFacade.IsServiceAvailable(report))
			{
				text3 = string.Format(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[]
				{
					text2,
					SPOmsMobileFacade.BuildFailureReport(report)
				});
				text = "[SPOmsMobileFacade] [Unable to connect to SP while sending alert] {0}";
				ULS.SendTraceTag(1651257657U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, text, new object[] { text3 });
				return;
			}
			text3 = string.Format(CultureInfo.InvariantCulture, "[{0}] [{1}]", new object[]
			{
				text2,
				SPOmsMobileFacade.BuildDeliveryReport(report)
			});
			text = "[SPOmsMobileFacade] [Unable to delivery the message for alert] {0}";
			ULS.SendTraceTag(1651257697U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, text, new object[] { text3 });
		}

		// Token: 0x0600DEF2 RID: 57074 RVA: 0x0057EF7C File Offset: 0x0057D17C
		private static string BuildFailureReport(SPMobileMessageDeliveryReport report)
		{
			string text = SPErrorCodeHelper.ToDescription(report.ErrorCode);
			return string.Format(CultureInfo.InvariantCulture, " {0} - {1}", new object[] { text, report.ErrorText });
		}

		// Token: 0x0600DEF3 RID: 57075 RVA: 0x0057EFBC File Offset: 0x0057D1BC
		private static string BuildDeliveryReport(SPMobileMessageDeliveryReport report)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < report.Items.Count; i++)
			{
				SPMobileMessageDeliveryReportItem spmobileMessageDeliveryReportItem = report.Items[i];
				string text = (string.IsNullOrEmpty(spmobileMessageDeliveryReportItem.Content) ? SPDeliveryCodeHelper.ToDescription(spmobileMessageDeliveryReportItem.DeliveryCode) : spmobileMessageDeliveryReportItem.Content);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} - {1}", new object[] { spmobileMessageDeliveryReportItem.DeliveryCode, text });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600DEF4 RID: 57076 RVA: 0x0057F048 File Offset: 0x0057D248
		private static string MessageToXml(SPMobileMessage mobileMessage)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				mobileMessage.BuildXml(XmlWriter.Create(stringWriter));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600DEF5 RID: 57077 RVA: 0x0057F098 File Offset: 0x0057D298
		private void SaveAccount(ref SPMobileMessagingAccount account, bool isForcibly)
		{
			bool flag = SPOmsMobileFacade.EnsureSP(ref account);
			if (isForcibly || flag)
			{
				account.TryUpdate();
			}
		}

		// Token: 0x0600DEF6 RID: 57078 RVA: 0x0057F0BA File Offset: 0x0057D2BA
		private void UpdateCachedSmsAccount(SPWebApplication webApp, SPMobileMessagingAccount account)
		{
			if (this.m_AccountPool.ContainsKey(webApp.Id))
			{
				this.m_AccountPool.Remove(webApp.Id);
			}
			this.m_AccountPool[webApp.Id] = account;
		}

		// Token: 0x0600DEF7 RID: 57079 RVA: 0x0057F0F4 File Offset: 0x0057D2F4
		private SPMobileMessagingAccount GetCachedSmsAccount(SPWebApplication webApp)
		{
			if (this.m_AccountPool.ContainsKey(webApp.Id))
			{
				return this.m_AccountPool[webApp.Id];
			}
			SPMobileMessagingAccount outboundSmsAccount = this.GetOutboundSmsAccount(webApp);
			if (outboundSmsAccount != null && outboundSmsAccount.IsValidAccount())
			{
				this.SaveAccount(ref outboundSmsAccount, false);
				this.UpdateCachedSmsAccount(webApp, outboundSmsAccount);
			}
			return outboundSmsAccount;
		}

		// Token: 0x0600DEF8 RID: 57080 RVA: 0x0057F14C File Offset: 0x0057D34C
		private SPMobileMessagingAccount GetCachedSmsAccount(Guid siteId)
		{
			SPMobileMessagingAccount spmobileMessagingAccount = null;
			try
			{
				SPWebApplication spwebApplication = SPOmsMobileFacade.FindApplication(siteId);
				spmobileMessagingAccount = this.GetCachedSmsAccount(spwebApplication);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(895642928U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "[SPOmsMobileFacade] [GetCachedSmsAccount - An exception is thrown while retrieving outbound mobile account: {0}]", new object[] { ex.Message });
				throw;
			}
			return spmobileMessagingAccount;
		}

		// Token: 0x04008C34 RID: 35892
		private int m_MessagesInCache;

		// Token: 0x04008C35 RID: 35893
		private int m_QueueSize = 255;

		// Token: 0x04008C36 RID: 35894
		private Dictionary<SPMobileMessagingAccount, List<SPMobileMessage>> m_MessageCache = new Dictionary<SPMobileMessagingAccount, List<SPMobileMessage>>(new AccountComparer());

		// Token: 0x04008C37 RID: 35895
		private Dictionary<Guid, SPMobileMessagingAccount> m_AccountPool = new Dictionary<Guid, SPMobileMessagingAccount>();

		// Token: 0x02001543 RID: 5443
		private class AlertInfo
		{
			// Token: 0x17004460 RID: 17504
			// (get) Token: 0x0600DEFA RID: 57082 RVA: 0x0057F1D6 File Offset: 0x0057D3D6
			// (set) Token: 0x0600DEFB RID: 57083 RVA: 0x0057F1DE File Offset: 0x0057D3DE
			public Guid AlertId { get; set; }

			// Token: 0x17004461 RID: 17505
			// (get) Token: 0x0600DEFC RID: 57084 RVA: 0x0057F1E7 File Offset: 0x0057D3E7
			// (set) Token: 0x0600DEFD RID: 57085 RVA: 0x0057F1EF File Offset: 0x0057D3EF
			public Guid SiteId { get; set; }

			// Token: 0x17004462 RID: 17506
			// (get) Token: 0x0600DEFE RID: 57086 RVA: 0x0057F1F8 File Offset: 0x0057D3F8
			// (set) Token: 0x0600DEFF RID: 57087 RVA: 0x0057F200 File Offset: 0x0057D400
			public Guid WebId { get; set; }

			// Token: 0x17004463 RID: 17507
			// (get) Token: 0x0600DF00 RID: 57088 RVA: 0x0057F209 File Offset: 0x0057D409
			// (set) Token: 0x0600DF01 RID: 57089 RVA: 0x0057F211 File Offset: 0x0057D411
			public int UserId { get; set; }

			// Token: 0x17004464 RID: 17508
			// (get) Token: 0x0600DF02 RID: 57090 RVA: 0x0057F21A File Offset: 0x0057D41A
			// (set) Token: 0x0600DF03 RID: 57091 RVA: 0x0057F222 File Offset: 0x0057D422
			public int AlertType { get; set; }

			// Token: 0x17004465 RID: 17509
			// (get) Token: 0x0600DF04 RID: 57092 RVA: 0x0057F22B File Offset: 0x0057D42B
			// (set) Token: 0x0600DF05 RID: 57093 RVA: 0x0057F233 File Offset: 0x0057D433
			public string Recipient { get; set; }

			// Token: 0x17004466 RID: 17510
			// (get) Token: 0x0600DF06 RID: 57094 RVA: 0x0057F23C File Offset: 0x0057D43C
			// (set) Token: 0x0600DF07 RID: 57095 RVA: 0x0057F244 File Offset: 0x0057D444
			public string MessageText { get; set; }

			// Token: 0x17004467 RID: 17511
			// (get) Token: 0x0600DF08 RID: 57096 RVA: 0x0057F24D File Offset: 0x0057D44D
			// (set) Token: 0x0600DF09 RID: 57097 RVA: 0x0057F255 File Offset: 0x0057D455
			public Uri EntityUrl { get; set; }

			// Token: 0x17004468 RID: 17512
			// (get) Token: 0x0600DF0A RID: 57098 RVA: 0x0057F25E File Offset: 0x0057D45E
			// (set) Token: 0x0600DF0B RID: 57099 RVA: 0x0057F266 File Offset: 0x0057D466
			public string Properties { get; set; }
		}
	}
}
