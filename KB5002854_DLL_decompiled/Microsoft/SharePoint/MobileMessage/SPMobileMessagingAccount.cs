using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessagingAccount
{
	private string m_ServiceName;

	private Guid m_Id = Guid.Empty;

	private string m_ServiceUrl;

	private string m_RedirectedUrl;

	private string m_UserId;

	private SecureString m_Password;

	private SPMobileMessageUserInfo m_UserInfo;

	private SPMobileMessageServiceProvider m_ServiceProvider;

	private SPOutboundMobileServiceAccount m_PersistedAccount;

	private SPMobileSoapFormat m_SoapFormat = SPMobileSoapFormat.Document;

	private DateTime m_LastUpdate = OmsWebServiceSpec.InitialServiceUpdateTime;

	public Guid AccountId
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.ServiceId;
			}
			if (m_Id == Guid.Empty)
			{
				m_Id = Guid.NewGuid();
			}
			return m_Id;
		}
	}

	public string ServiceName
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.ServiceName;
			}
			return m_ServiceName;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.ServiceName = value;
			}
			else
			{
				m_ServiceName = value;
			}
		}
	}

	public string ServiceUrl
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.ServiceUrl;
			}
			return m_ServiceUrl;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.ServiceUrl = value;
				return;
			}
			string serviceUrl = string.Empty;
			if (!string.IsNullOrEmpty(value))
			{
				SPOmsUtil.ValidateServiceUrl(value);
				serviceUrl = value;
			}
			m_ServiceUrl = serviceUrl;
		}
	}

	internal string RedirectedUrl
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.RedirectedUrl;
			}
			return m_RedirectedUrl;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.RedirectedUrl = value;
				return;
			}
			string redirectedUrl = string.Empty;
			if (!string.IsNullOrEmpty(value))
			{
				SPOmsUtil.ValidateServiceUrl(value);
				redirectedUrl = value;
			}
			m_RedirectedUrl = redirectedUrl;
		}
	}

	public string UserId
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.UserId;
			}
			return m_UserId;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.UserId = value;
			}
			else
			{
				m_UserId = value;
			}
		}
	}

	public SecureString Password
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.Password;
			}
			return m_Password;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.Password = value;
			}
			else
			{
				m_Password = value;
			}
		}
	}

	public SPMobileMessageUserInfo UserInfo
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				if (!string.IsNullOrEmpty(m_PersistedAccount.ServiceInfoXml))
				{
					return new SPMobileMessageUserInfo(m_PersistedAccount.ServiceInfoXml);
				}
				return null;
			}
			return m_UserInfo;
		}
	}

	public SPMobileMessageServiceProvider ServiceProvider
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				if (!string.IsNullOrEmpty(m_PersistedAccount.ServiceInfoXml))
				{
					return new SPMobileMessageServiceProvider(m_PersistedAccount.ServiceInfoXml);
				}
				return null;
			}
			return m_ServiceProvider;
		}
	}

	public SPMobileSoapFormat SoapFormat
	{
		get
		{
			return m_SoapFormat;
		}
		set
		{
			m_SoapFormat = value;
		}
	}

	public DateTime LastUpdate
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.LastUpdate;
			}
			return m_LastUpdate;
		}
		set
		{
			if (m_PersistedAccount != null)
			{
				m_PersistedAccount.LastUpdate = value;
			}
			else
			{
				m_LastUpdate = value;
			}
		}
	}

	public SPWebApplication Parent
	{
		get
		{
			if (m_PersistedAccount != null)
			{
				return m_PersistedAccount.Parent as SPWebApplication;
			}
			return null;
		}
	}

	public SPMobileMessagingAccount()
	{
	}

	public SPMobileMessagingAccount(string serviceName, string serviceUrl, string userId, SecureString password)
		: this()
	{
		ServiceName = serviceName;
		ServiceUrl = serviceUrl;
		UserId = userId;
		Password = password;
	}

	public SPMobileMessagingAccount(string serviceName, string serviceUrl, string userId, SecureString password, SPMobileMessageServiceProvider serviceProvider, SPMobileMessageUserInfo userInfo)
		: this(serviceName, serviceUrl, userId, password)
	{
		m_ServiceProvider = serviceProvider;
		m_UserInfo = userInfo;
	}

	internal SPMobileMessagingAccount(SPOutboundMobileServiceAccount account)
	{
		m_PersistedAccount = account;
	}

	internal SPMobileMessagingAccount(SPMobileMessagingAccount account)
		: this(account.ServiceName, account.ServiceUrl, account.UserId, account.Password, account.ServiceProvider, account.UserInfo)
	{
	}

	public bool IsValidAccount()
	{
		return !string.IsNullOrEmpty(ServiceUrl);
	}

	public bool UpdateServiceProvider()
	{
		RedirectedUrl = string.Empty;
		SPMobileMessageWebService sPMobileMessageWebService = new SPMobileMessageWebService(this);
		SPMobileMessageServiceProvider serviceInfo = sPMobileMessageWebService.GetServiceInfo();
		if (serviceInfo != null && serviceInfo.IsValid && SPOmsUtil.TryValidateServiceUrl(serviceInfo.ServiceUrl) && !ServiceUrl.Equals(serviceInfo.ServiceUrl, StringComparison.OrdinalIgnoreCase))
		{
			RedirectedUrl = serviceInfo.ServiceUrl;
			sPMobileMessageWebService = new SPMobileMessageWebService(this);
			serviceInfo = sPMobileMessageWebService.GetServiceInfo();
		}
		if (serviceInfo == null || !serviceInfo.IsValid)
		{
			return false;
		}
		if (m_PersistedAccount != null)
		{
			m_PersistedAccount.ServiceInfoXml = serviceInfo.Xml;
		}
		else
		{
			m_ServiceProvider = serviceInfo;
		}
		return true;
	}

	public bool UpdateUserInfo()
	{
		SPMobileMessageUserInfo sPMobileMessageUserInfo = null;
		SPMobileMessageWebService sPMobileMessageWebService = new SPMobileMessageWebService(this);
		sPMobileMessageUserInfo = sPMobileMessageWebService.GetUserInfo(SPMobileMessageUserInfo.BuildUserInfoRequest(UserId, Password));
		if (!sPMobileMessageUserInfo.IsValid || sPMobileMessageUserInfo.DeliveryCode != SPMobileMessageDeliveryCode.Succeeded)
		{
			return false;
		}
		if (m_PersistedAccount != null)
		{
			m_PersistedAccount.UserInfoXml = sPMobileMessageUserInfo.Xml;
		}
		else
		{
			m_UserInfo = sPMobileMessageUserInfo;
		}
		return true;
	}

	public bool CheckServiceUpdate(DateTime lastUpdate)
	{
		if (ServiceProvider == null)
		{
			return false;
		}
		if (lastUpdate > LastUpdate)
		{
			UpdateServiceProvider();
			if (ServiceProvider == null || !ServiceProvider.IsValid)
			{
				return false;
			}
			LastUpdate = lastUpdate.ToUniversalTime();
		}
		return true;
	}

	internal void Update()
	{
		if (m_PersistedAccount == null)
		{
			throw new SPException("Only account initialized by a SPOutboundMobileServiceAccount object can be persisted!");
		}
		m_PersistedAccount.Update(this);
		if (m_PersistedAccount.Parent != null)
		{
			m_PersistedAccount.Parent.Update();
		}
	}

	internal bool TryUpdate()
	{
		if (m_PersistedAccount == null)
		{
			throw new SPException("Only account initialized by a SPOutboundMobileServiceAccount object can be persisted!");
		}
		bool result = true;
		try
		{
			m_PersistedAccount.Update(this);
			if (m_PersistedAccount.Parent != null)
			{
				m_PersistedAccount.Parent.Update();
			}
		}
		catch (SPUpdatedConcurrencyException)
		{
			result = false;
		}
		return result;
	}

	internal bool IsEqual(SPOutboundMobileServiceAccount account)
	{
		if (m_PersistedAccount != null)
		{
			return m_PersistedAccount.Id == account.Id;
		}
		return false;
	}
}
