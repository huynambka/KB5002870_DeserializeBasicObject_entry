using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPPeoplePickerSearchActiveDirectoryDomain : SPAutoSerializingObject
{
	[Persisted]
	private string m_DomainName;

	[Persisted]
	private string m_ShortDomainName;

	[Persisted]
	private bool m_IsForest;

	[Persisted]
	private string m_LoginName;

	[Persisted]
	private byte[] m_EncryptedPassword;

	[Persisted]
	private string m_CustomFilter;

	private SecureString m_DecryptedPassword;

	public string DomainName
	{
		get
		{
			return m_DomainName;
		}
		set
		{
			m_DomainName = value;
		}
	}

	public string ShortDomainName
	{
		get
		{
			return m_ShortDomainName;
		}
		set
		{
			m_ShortDomainName = value;
		}
	}

	public bool IsForest
	{
		get
		{
			return m_IsForest;
		}
		set
		{
			m_IsForest = value;
		}
	}

	public string LoginName
	{
		get
		{
			return m_LoginName;
		}
		set
		{
			m_LoginName = value;
		}
	}

	public string CustomFilter
	{
		get
		{
			return m_CustomFilter;
		}
		set
		{
			m_CustomFilter = value;
		}
	}

	private byte[] EncryptedPassword
	{
		get
		{
			return m_EncryptedPassword;
		}
		set
		{
			m_EncryptedPassword = value;
			m_DecryptedPassword = null;
		}
	}

	internal SecureString Password
	{
		get
		{
			byte[] encryptedPassword = EncryptedPassword;
			if (encryptedPassword == null)
			{
				return null;
			}
			SecureString secureString = m_DecryptedPassword;
			if (secureString == null)
			{
				secureString = (m_DecryptedPassword = SPCredentialManager.DecryptWithApplicationCredentialKey(encryptedPassword));
			}
			return secureString;
		}
	}

	public void SetPassword(SecureString password)
	{
		if (password == null)
		{
			EncryptedPassword = null;
		}
		else
		{
			EncryptedPassword = SPCredentialManager.EncryptWithApplicationCredentialKey(password);
		}
	}
}
