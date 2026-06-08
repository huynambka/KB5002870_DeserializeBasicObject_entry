using System;
using System.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage;

internal class AccountInfo : IEquatable<AccountInfo>
{
	private string m_ServiceUrl = string.Empty;

	private string m_UserId = string.Empty;

	private SecureString m_Password;

	public string ServiceUrl
	{
		get
		{
			return m_ServiceUrl;
		}
		set
		{
			m_ServiceUrl = value;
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
			return m_Password;
		}
		set
		{
			m_Password = value;
		}
	}

	public AccountInfo(string serviceUrl, string userId, SecureString password)
	{
		m_ServiceUrl = serviceUrl;
		m_UserId = userId;
		m_Password = password;
	}

	public override int GetHashCode()
	{
		string text = $"{m_ServiceUrl}|{m_UserId}|{SPSecureString.ToString(m_Password)}";
		return text.GetHashCode();
	}

	bool IEquatable<AccountInfo>.Equals(AccountInfo other)
	{
		if (!Equals(other))
		{
			return other.Equals(this);
		}
		return true;
	}

	private bool Equals(AccountInfo other)
	{
		if (string.Compare(UserId, other.UserId, ignoreCase: false) != 0)
		{
			return false;
		}
		if (string.Compare(ServiceUrl, other.ServiceUrl, ignoreCase: false) != 0)
		{
			return false;
		}
		if (!IsSecureStringEqual(Password, other.Password))
		{
			return false;
		}
		return true;
	}

	private bool IsSecureStringEqual(SecureString str1, SecureString str2)
	{
		return SPSecureString.ToString(str1).Equals(SPSecureString.ToString(str2), StringComparison.InvariantCulture);
	}
}
