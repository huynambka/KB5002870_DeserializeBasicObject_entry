using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MobileMessage;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("F6B639C5-D4B9-4552-88F0-149216BB354D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPOutboundMobileServiceAccount : SPPersistedUpgradableObject
{
	[Persisted]
	private Guid m_ServiceId;

	[Persisted]
	private string m_ServiceName = "";

	[Persisted]
	private string m_ServiceUrl = "";

	[Persisted]
	private string m_RedirectedUrl = "";

	[Persisted]
	private string m_UserId = "";

	[Persisted]
	private string m_ServiceInfoXml = "";

	[Persisted]
	private string m_UserInfoXml = "";

	[Persisted]
	private SPEncryptedString m_Password;

	private SecureString m_PasswordToUpdate;

	[Persisted]
	private DateTime m_LastUpdate = OmsWebServiceSpec.InitialServiceUpdateTime;

	private bool m_UpdatePassword;

	public Guid ServiceId
	{
		get
		{
			if (m_ServiceId == Guid.Empty)
			{
				m_ServiceId = Guid.NewGuid();
			}
			return m_ServiceId;
		}
	}

	public string ServiceName
	{
		get
		{
			return m_ServiceName;
		}
		set
		{
			m_ServiceName = value;
		}
	}

	public string ServiceUrl
	{
		get
		{
			return m_ServiceUrl;
		}
		set
		{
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
			return m_RedirectedUrl;
		}
		set
		{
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
			return m_UserId;
		}
		set
		{
			m_UserId = value;
		}
	}

	public SecureString Password
	{
		get
		{
			if (m_PasswordToUpdate != null)
			{
				return m_PasswordToUpdate;
			}
			if (!(m_Password == null))
			{
				return m_Password.SecureStringValue;
			}
			return null;
		}
		set
		{
			SetPassword(value);
		}
	}

	public string UserInfoXml
	{
		get
		{
			return m_UserInfoXml;
		}
		set
		{
			m_UserInfoXml = value;
		}
	}

	public string ServiceInfoXml
	{
		get
		{
			return m_ServiceInfoXml;
		}
		set
		{
			m_ServiceInfoXml = value;
		}
	}

	public DateTime LastUpdate
	{
		get
		{
			return m_LastUpdate;
		}
		set
		{
			m_LastUpdate = value;
		}
	}

	public string GetProperty(string propertyName)
	{
		return base.Properties[propertyName] as string;
	}

	public void SetProperty(string propertyName, string propertyValue)
	{
		base.Properties[propertyName] = propertyValue;
	}

	public SPOutboundMobileServiceAccount()
	{
		Status = SPObjectStatus.Online;
	}

	public SPOutboundMobileServiceAccount(string name, SPWebApplication parent)
		: base((name != null) ? name : Guid.NewGuid().ToString("D"), parent)
	{
		Status = SPObjectStatus.Online;
	}

	public override void Update()
	{
		ULS.SendTraceTag(846082155u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPOutboundMobileServiceAccount.Update({0})", new object[1] { Name }));
		if (m_UpdatePassword)
		{
			m_Password.UpdateSecureStringValue(m_PasswordToUpdate);
			m_UpdatePassword = false;
		}
		base.Update();
		ULS.SendTraceTag(846082156u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPOutboundMobileServiceAccount.Update");
	}

	public void Update(SPMobileMessagingAccount account)
	{
		CopyFrom(account);
		Update();
	}

	public void CopyFrom(SPMobileMessagingAccount account)
	{
		if (!account.IsEqual(this))
		{
			ServiceName = string.Empty;
			ServiceUrl = string.Empty;
			UserId = string.Empty;
			Password = SPSecureString.FromString(string.Empty);
			ServiceInfoXml = string.Empty;
			UserInfoXml = string.Empty;
			if (account.ServiceName != null)
			{
				ServiceName = account.ServiceName;
			}
			if (account.ServiceUrl != null)
			{
				ServiceUrl = account.ServiceUrl;
			}
			if (account.UserId != null)
			{
				UserId = account.UserId;
			}
			if (account.Password != null)
			{
				Password = account.Password;
			}
			if (account.ServiceProvider != null)
			{
				ServiceInfoXml = account.ServiceProvider.Xml;
			}
			if (account.UserInfo != null)
			{
				UserInfoXml = account.UserInfo.Xml;
			}
		}
	}

	private bool SetPassword(SecureString password)
	{
		SecureString password2 = Password;
		if (password2 == null || !SPSecureString.Equals(password2, password))
		{
			SetSecurePassword(password);
			return true;
		}
		return false;
	}

	private void SetSecurePassword(SecureString password)
	{
		if (m_Password == null)
		{
			m_Password = new SPEncryptedString("ESOfMobileAccount - " + ServiceId.ToString(), this);
		}
		m_PasswordToUpdate = password;
		m_UpdatePassword = true;
	}
}
