using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessageWebService
{
	private bool m_IsFixed;

	private IXmsService m_Proxy;

	private SPMobileMessagingAccount m_Account;

	private TweenerAuth m_Passport = new TweenerAuth(cacheToken: true);

	public SPMobileMessagingAccount Account
	{
		get
		{
			return m_Account;
		}
		set
		{
			m_Account = value;
		}
	}

	public SPMobileSoapFormat SoapFormat
	{
		get
		{
			if (m_IsFixed)
			{
				if (m_Proxy is DocService)
				{
					return SPMobileSoapFormat.Document;
				}
				if (m_Proxy is RpcService)
				{
					return SPMobileSoapFormat.Rpc;
				}
			}
			return SPMobileSoapFormat.None;
		}
	}

	public SPMobileMessageWebService(SPMobileMessagingAccount account)
	{
		if (account == null || !account.IsValidAccount())
		{
			throw new ArgumentNullException("account");
		}
		m_Account = account;
		SetServiceProxy(account);
	}

	public SPMobileMessageServiceProvider GetServiceInfo()
	{
		string response = null;
		SPMobileMessageServiceProvider sPMobileMessageServiceProvider = null;
		sPMobileMessageServiceProvider = GetServiceInfo(ref response);
		if (m_IsFixed)
		{
			return sPMobileMessageServiceProvider;
		}
		if (response != null)
		{
			m_IsFixed = true;
			return sPMobileMessageServiceProvider;
		}
		SetServiceProxy(m_Proxy is RpcService, m_Proxy.ServiceUrl);
		sPMobileMessageServiceProvider = GetServiceInfo(ref response);
		if (!m_IsFixed)
		{
			m_IsFixed = response != null;
		}
		return sPMobileMessageServiceProvider;
	}

	public SPMobileMessageUserInfo GetUserInfo(string requestXml)
	{
		string response = null;
		SPMobileMessageUserInfo sPMobileMessageUserInfo = null;
		sPMobileMessageUserInfo = GetUserInfo(requestXml, ref response);
		if (m_IsFixed)
		{
			return sPMobileMessageUserInfo;
		}
		if (response != null)
		{
			m_IsFixed = true;
			return sPMobileMessageUserInfo;
		}
		SetServiceProxy(m_Proxy is RpcService, m_Proxy.ServiceUrl);
		sPMobileMessageUserInfo = GetUserInfo(requestXml, ref response);
		if (!m_IsFixed)
		{
			m_IsFixed = response != null;
		}
		return sPMobileMessageUserInfo;
	}

	public SPMobileMessageDeliveryReport SendMessage(string messageXml)
	{
		string response = null;
		SPMobileMessageDeliveryReport sPMobileMessageDeliveryReport = null;
		sPMobileMessageDeliveryReport = SendMessage(messageXml, ref response);
		if (m_IsFixed)
		{
			return sPMobileMessageDeliveryReport;
		}
		if (response != null)
		{
			m_IsFixed = true;
			return sPMobileMessageDeliveryReport;
		}
		SetServiceProxy(m_Proxy is RpcService, m_Proxy.ServiceUrl);
		sPMobileMessageDeliveryReport = SendMessage(messageXml, ref response);
		if (!m_IsFixed)
		{
			m_IsFixed = response != null;
		}
		return sPMobileMessageDeliveryReport;
	}

	public List<SPMobileMessageDeliveryReport> BatchSendMessages(SPMobileMessageBatchPackage package)
	{
		if (package.Messages.Count > Account.ServiceProvider.BatchSize)
		{
			throw new ArgumentOutOfRangeException("package", "package.Message.Count must not be greater than Account.ServiceProvider.BatchSize");
		}
		if (package.Messages.Count == 0)
		{
			throw new ArgumentOutOfRangeException("package", "package.Message.Count must be greater than 0");
		}
		string response = null;
		List<SPMobileMessageDeliveryReport> list = null;
		list = BatchSendMessages(package.Xml, ref response);
		if (m_IsFixed)
		{
			return list;
		}
		if (response != null)
		{
			m_IsFixed = true;
			return list;
		}
		SetServiceProxy(m_Proxy is RpcService, m_Proxy.ServiceUrl);
		list = BatchSendMessages(package.Xml, ref response);
		if (!m_IsFixed)
		{
			m_IsFixed = response != null;
		}
		return list;
	}

	private IXmsService CreateXmsService(string serviceUrl)
	{
		if (Account.SoapFormat != SPMobileSoapFormat.Rpc)
		{
			return new DocService(serviceUrl);
		}
		return new RpcService(serviceUrl);
	}

	private void SetServiceProxy(bool document, string serviceUrl)
	{
		Account.SoapFormat = (document ? SPMobileSoapFormat.Document : SPMobileSoapFormat.Rpc);
		SetServiceProxy(Account);
	}

	private void SetServiceProxy(SPMobileMessagingAccount account)
	{
		string serviceUrl = account.ServiceUrl;
		if (!string.IsNullOrEmpty(account.RedirectedUrl))
		{
			serviceUrl = account.RedirectedUrl;
		}
		m_Proxy = CreateXmsService(serviceUrl);
		if (m_Proxy == null)
		{
			throw new SPException("Can not create proxy for web service.");
		}
	}

	private bool IsPassportAuth(SPMobileMessagingAccount account)
	{
		if (account != null && account.ServiceProvider != null)
		{
			return account.ServiceProvider.AuthenticationType == SPMobileMessageServiceProvider.AuthenticationTypes.Passport;
		}
		return false;
	}

	private void AttachPassportInfo(IXmsService xmsService, SPMobileMessagingAccount account)
	{
		if (IsPassportAuth(account))
		{
			m_Passport.GetServiceToken(fromCache: true, account.UserId, account.Password, account.ServiceUrl, out var rawCookies, out var redirectedUrl);
			if (!string.IsNullOrEmpty(rawCookies))
			{
				xmsService.RawCookies = rawCookies;
			}
			if (!string.IsNullOrEmpty(redirectedUrl))
			{
				xmsService.ServiceUrl = redirectedUrl;
			}
		}
	}

	private SPMobileMessageServiceProvider GetServiceInfo(ref string response)
	{
		try
		{
			response = m_Proxy.GetServiceInfo();
		}
		catch (SoapException e)
		{
			return new SPMobileMessageServiceProvider(e);
		}
		catch (WebException e2)
		{
			return new SPMobileMessageServiceProvider(e2);
		}
		catch (InvalidOperationException e3)
		{
			return new SPMobileMessageServiceProvider(e3);
		}
		return new SPMobileMessageServiceProvider(response);
	}

	private SPMobileMessageUserInfo GetUserInfo(string requestXml, ref string response)
	{
		try
		{
			AttachPassportInfo(m_Proxy, Account);
			response = m_Proxy.GetUserInfo(requestXml);
		}
		catch (SoapException e)
		{
			return new SPMobileMessageUserInfo(e);
		}
		catch (WebException e2)
		{
			return new SPMobileMessageUserInfo(e2);
		}
		catch (InvalidOperationException e3)
		{
			return new SPMobileMessageUserInfo(e3);
		}
		return new SPMobileMessageUserInfo(response);
	}

	private SPMobileMessageDeliveryReport SendMessage(string messageXml, ref string response)
	{
		try
		{
			AttachPassportInfo(m_Proxy, Account);
			response = m_Proxy.DeliverXms(messageXml);
		}
		catch (SoapException e)
		{
			return new SPMobileMessageDeliveryReport(e);
		}
		catch (WebException e2)
		{
			return new SPMobileMessageDeliveryReport(e2);
		}
		catch (InvalidOperationException e3)
		{
			return new SPMobileMessageDeliveryReport(e3);
		}
		return new SPMobileMessageDeliveryReport(response);
	}

	private List<SPMobileMessageDeliveryReport> BatchSendMessages(string packageXml, ref string response)
	{
		List<SPMobileMessageDeliveryReport> list = new List<SPMobileMessageDeliveryReport>();
		try
		{
			AttachPassportInfo(m_Proxy, Account);
			response = m_Proxy.DeliverXmsBatch(packageXml);
		}
		catch (SoapException e)
		{
			list.Add(new SPMobileMessageDeliveryReport(e));
		}
		catch (WebException e2)
		{
			list.Add(new SPMobileMessageDeliveryReport(e2));
		}
		catch (InvalidOperationException e3)
		{
			list.Add(new SPMobileMessageDeliveryReport(e3));
		}
		if (list.Count == 0)
		{
			list = ParseReports(response);
		}
		return list;
	}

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
				string responseXml = xmlReader.ReadOuterXml();
				list.Add(new SPMobileMessageDeliveryReport(responseXml));
				continue;
			}
			xmlReader.Read();
		}
		return list;
	}
}
