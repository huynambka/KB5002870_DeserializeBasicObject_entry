using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001584 RID: 5508
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessageWebService
	{
		// Token: 0x170044CC RID: 17612
		// (get) Token: 0x0600E163 RID: 57699 RVA: 0x0058D6C3 File Offset: 0x0058B8C3
		// (set) Token: 0x0600E164 RID: 57700 RVA: 0x0058D6CB File Offset: 0x0058B8CB
		public SPMobileMessagingAccount Account
		{
			get
			{
				return this.m_Account;
			}
			set
			{
				this.m_Account = value;
			}
		}

		// Token: 0x170044CD RID: 17613
		// (get) Token: 0x0600E165 RID: 57701 RVA: 0x0058D6D4 File Offset: 0x0058B8D4
		public SPMobileSoapFormat SoapFormat
		{
			get
			{
				if (this.m_IsFixed)
				{
					if (this.m_Proxy is DocService)
					{
						return SPMobileSoapFormat.Document;
					}
					if (this.m_Proxy is RpcService)
					{
						return SPMobileSoapFormat.Rpc;
					}
				}
				return SPMobileSoapFormat.None;
			}
		}

		// Token: 0x0600E166 RID: 57702 RVA: 0x0058D6FD File Offset: 0x0058B8FD
		public SPMobileMessageWebService(SPMobileMessagingAccount account)
		{
			if (account == null || !account.IsValidAccount())
			{
				throw new ArgumentNullException("account");
			}
			this.m_Account = account;
			this.SetServiceProxy(account);
		}

		// Token: 0x0600E167 RID: 57703 RVA: 0x0058D738 File Offset: 0x0058B938
		public SPMobileMessageServiceProvider GetServiceInfo()
		{
			string text = null;
			SPMobileMessageServiceProvider spmobileMessageServiceProvider = this.GetServiceInfo(ref text);
			if (this.m_IsFixed)
			{
				return spmobileMessageServiceProvider;
			}
			if (text != null)
			{
				this.m_IsFixed = true;
				return spmobileMessageServiceProvider;
			}
			this.SetServiceProxy(this.m_Proxy is RpcService, this.m_Proxy.ServiceUrl);
			spmobileMessageServiceProvider = this.GetServiceInfo(ref text);
			if (!this.m_IsFixed)
			{
				this.m_IsFixed = text != null;
			}
			return spmobileMessageServiceProvider;
		}

		// Token: 0x0600E168 RID: 57704 RVA: 0x0058D7A8 File Offset: 0x0058B9A8
		public SPMobileMessageUserInfo GetUserInfo(string requestXml)
		{
			string text = null;
			SPMobileMessageUserInfo spmobileMessageUserInfo = this.GetUserInfo(requestXml, ref text);
			if (this.m_IsFixed)
			{
				return spmobileMessageUserInfo;
			}
			if (text != null)
			{
				this.m_IsFixed = true;
				return spmobileMessageUserInfo;
			}
			this.SetServiceProxy(this.m_Proxy is RpcService, this.m_Proxy.ServiceUrl);
			spmobileMessageUserInfo = this.GetUserInfo(requestXml, ref text);
			if (!this.m_IsFixed)
			{
				this.m_IsFixed = text != null;
			}
			return spmobileMessageUserInfo;
		}

		// Token: 0x0600E169 RID: 57705 RVA: 0x0058D818 File Offset: 0x0058BA18
		public SPMobileMessageDeliveryReport SendMessage(string messageXml)
		{
			string text = null;
			SPMobileMessageDeliveryReport spmobileMessageDeliveryReport = this.SendMessage(messageXml, ref text);
			if (this.m_IsFixed)
			{
				return spmobileMessageDeliveryReport;
			}
			if (text != null)
			{
				this.m_IsFixed = true;
				return spmobileMessageDeliveryReport;
			}
			this.SetServiceProxy(this.m_Proxy is RpcService, this.m_Proxy.ServiceUrl);
			spmobileMessageDeliveryReport = this.SendMessage(messageXml, ref text);
			if (!this.m_IsFixed)
			{
				this.m_IsFixed = text != null;
			}
			return spmobileMessageDeliveryReport;
		}

		// Token: 0x0600E16A RID: 57706 RVA: 0x0058D888 File Offset: 0x0058BA88
		public List<SPMobileMessageDeliveryReport> BatchSendMessages(SPMobileMessageBatchPackage package)
		{
			if (package.Messages.Count > this.Account.ServiceProvider.BatchSize)
			{
				throw new ArgumentOutOfRangeException("package", "package.Message.Count must not be greater than Account.ServiceProvider.BatchSize");
			}
			if (package.Messages.Count == 0)
			{
				throw new ArgumentOutOfRangeException("package", "package.Message.Count must be greater than 0");
			}
			string text = null;
			List<SPMobileMessageDeliveryReport> list = this.BatchSendMessages(package.Xml, ref text);
			if (this.m_IsFixed)
			{
				return list;
			}
			if (text != null)
			{
				this.m_IsFixed = true;
				return list;
			}
			this.SetServiceProxy(this.m_Proxy is RpcService, this.m_Proxy.ServiceUrl);
			list = this.BatchSendMessages(package.Xml, ref text);
			if (!this.m_IsFixed)
			{
				this.m_IsFixed = text != null;
			}
			return list;
		}

		// Token: 0x0600E16B RID: 57707 RVA: 0x0058D94C File Offset: 0x0058BB4C
		private IXmsService CreateXmsService(string serviceUrl)
		{
			if (this.Account.SoapFormat != SPMobileSoapFormat.Rpc)
			{
				return new DocService(serviceUrl);
			}
			return new RpcService(serviceUrl);
		}

		// Token: 0x0600E16C RID: 57708 RVA: 0x0058D976 File Offset: 0x0058BB76
		private void SetServiceProxy(bool document, string serviceUrl)
		{
			this.Account.SoapFormat = (document ? SPMobileSoapFormat.Document : SPMobileSoapFormat.Rpc);
			this.SetServiceProxy(this.Account);
		}

		// Token: 0x0600E16D RID: 57709 RVA: 0x0058D998 File Offset: 0x0058BB98
		private void SetServiceProxy(SPMobileMessagingAccount account)
		{
			string text = account.ServiceUrl;
			if (!string.IsNullOrEmpty(account.RedirectedUrl))
			{
				text = account.RedirectedUrl;
			}
			this.m_Proxy = this.CreateXmsService(text);
			if (this.m_Proxy == null)
			{
				throw new SPException("Can not create proxy for web service.");
			}
		}

		// Token: 0x0600E16E RID: 57710 RVA: 0x0058D9E0 File Offset: 0x0058BBE0
		private bool IsPassportAuth(SPMobileMessagingAccount account)
		{
			return account != null && account.ServiceProvider != null && account.ServiceProvider.AuthenticationType == SPMobileMessageServiceProvider.AuthenticationTypes.Passport;
		}

		// Token: 0x0600E16F RID: 57711 RVA: 0x0058DA00 File Offset: 0x0058BC00
		private void AttachPassportInfo(IXmsService xmsService, SPMobileMessagingAccount account)
		{
			if (this.IsPassportAuth(account))
			{
				string text;
				string text2;
				this.m_Passport.GetServiceToken(true, account.UserId, account.Password, account.ServiceUrl, out text, out text2);
				if (!string.IsNullOrEmpty(text))
				{
					xmsService.RawCookies = text;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					xmsService.ServiceUrl = text2;
				}
			}
		}

		// Token: 0x0600E170 RID: 57712 RVA: 0x0058DA58 File Offset: 0x0058BC58
		private SPMobileMessageServiceProvider GetServiceInfo(ref string response)
		{
			try
			{
				response = this.m_Proxy.GetServiceInfo();
			}
			catch (SoapException ex)
			{
				return new SPMobileMessageServiceProvider(ex);
			}
			catch (WebException ex2)
			{
				return new SPMobileMessageServiceProvider(ex2);
			}
			catch (InvalidOperationException ex3)
			{
				return new SPMobileMessageServiceProvider(ex3);
			}
			return new SPMobileMessageServiceProvider(response);
		}

		// Token: 0x0600E171 RID: 57713 RVA: 0x0058DAC4 File Offset: 0x0058BCC4
		private SPMobileMessageUserInfo GetUserInfo(string requestXml, ref string response)
		{
			try
			{
				this.AttachPassportInfo(this.m_Proxy, this.Account);
				response = this.m_Proxy.GetUserInfo(requestXml);
			}
			catch (SoapException ex)
			{
				return new SPMobileMessageUserInfo(ex);
			}
			catch (WebException ex2)
			{
				return new SPMobileMessageUserInfo(ex2);
			}
			catch (InvalidOperationException ex3)
			{
				return new SPMobileMessageUserInfo(ex3);
			}
			return new SPMobileMessageUserInfo(response);
		}

		// Token: 0x0600E172 RID: 57714 RVA: 0x0058DB44 File Offset: 0x0058BD44
		private SPMobileMessageDeliveryReport SendMessage(string messageXml, ref string response)
		{
			try
			{
				this.AttachPassportInfo(this.m_Proxy, this.Account);
				response = this.m_Proxy.DeliverXms(messageXml);
			}
			catch (SoapException ex)
			{
				return new SPMobileMessageDeliveryReport(ex);
			}
			catch (WebException ex2)
			{
				return new SPMobileMessageDeliveryReport(ex2);
			}
			catch (InvalidOperationException ex3)
			{
				return new SPMobileMessageDeliveryReport(ex3);
			}
			return new SPMobileMessageDeliveryReport(response);
		}

		// Token: 0x0600E173 RID: 57715 RVA: 0x0058DBC4 File Offset: 0x0058BDC4
		private List<SPMobileMessageDeliveryReport> BatchSendMessages(string packageXml, ref string response)
		{
			List<SPMobileMessageDeliveryReport> list = new List<SPMobileMessageDeliveryReport>();
			try
			{
				this.AttachPassportInfo(this.m_Proxy, this.Account);
				response = this.m_Proxy.DeliverXmsBatch(packageXml);
			}
			catch (SoapException ex)
			{
				list.Add(new SPMobileMessageDeliveryReport(ex));
			}
			catch (WebException ex2)
			{
				list.Add(new SPMobileMessageDeliveryReport(ex2));
			}
			catch (InvalidOperationException ex3)
			{
				list.Add(new SPMobileMessageDeliveryReport(ex3));
			}
			if (list.Count == 0)
			{
				list = SPMobileMessageWebService.ParseReports(response);
			}
			return list;
		}

		// Token: 0x0600E174 RID: 57716 RVA: 0x0058DC60 File Offset: 0x0058BE60
		private static List<SPMobileMessageDeliveryReport> ParseReports(string responsesXml)
		{
			if (string.IsNullOrEmpty(responsesXml))
			{
				return null;
			}
			List<SPMobileMessageDeliveryReport> list = new List<SPMobileMessageDeliveryReport>();
			XmlReader xmlReader = XmlReader.Create(new StringReader(responsesXml));
			Stack<string> stack = new Stack<string>();
			while (!xmlReader.EOF)
			{
				if (stack.Count == 0)
				{
					if (xmlReader.IsStartElement("xmsResponses", "http://schemas.microsoft.com/office/Outlook/2006/OMS"))
					{
						stack.Push(xmlReader.LocalName);
					}
				}
				else if (xmlReader.IsStartElement("xmsResponse", "http://schemas.microsoft.com/office/Outlook/2006/OMS") && stack.Peek() == "xmsResponses")
				{
					string text = xmlReader.ReadOuterXml();
					list.Add(new SPMobileMessageDeliveryReport(text));
					continue;
				}
				xmlReader.Read();
			}
			return list;
		}

		// Token: 0x04008D8E RID: 36238
		private bool m_IsFixed;

		// Token: 0x04008D8F RID: 36239
		private IXmsService m_Proxy;

		// Token: 0x04008D90 RID: 36240
		private SPMobileMessagingAccount m_Account;

		// Token: 0x04008D91 RID: 36241
		private TweenerAuth m_Passport = new TweenerAuth(true);
	}
}
