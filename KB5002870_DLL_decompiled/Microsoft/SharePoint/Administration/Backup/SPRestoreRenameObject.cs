using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("709f1b55-ba21-42fb-be9b-a0cba1a8a6b4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPRestoreRenameObject : SPAutoSerializingObject
{
	[Persisted]
	private Dictionary<string, string> m_dictionary;

	[Persisted]
	private string m_UserName;

	[Persisted]
	private SPEncryptedString m_Password;

	private bool m_PasswordChanged;

	private SPBackupRestoreJobDefinition m_Parent;

	public string UserName
	{
		get
		{
			return m_UserName;
		}
		set
		{
			m_UserName = value;
		}
	}

	public string Password
	{
		internal get
		{
			if (!(m_Password == null))
			{
				return SPSecureString.ToString(m_Password.SecureStringValue);
			}
			return null;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (m_Password != null)
				{
					m_Password.Delete();
				}
				m_Password = null;
			}
			else
			{
				m_Password = new SPEncryptedString(null, m_Parent);
				m_Password.SetSecureStringValue(SPSecureString.FromString(value));
				m_PasswordChanged = true;
			}
		}
	}

	public Dictionary<string, string> Dictionary => m_dictionary;

	public SPRestoreRenameObject(SPBackupRestoreJobDefinition parent)
	{
		m_Parent = parent;
	}

	public SPRestoreRenameObject()
	{
	}

	internal void updatePassword()
	{
		if (m_PasswordChanged)
		{
			m_Password.UpdateSecureStringValue(m_Password.SecureStringValue);
			m_PasswordChanged = false;
		}
	}

	public void SetInputValue(string key, string inputValue)
	{
		if (m_dictionary == null)
		{
			m_dictionary = new Dictionary<string, string>();
		}
		m_dictionary.Add(key, inputValue);
	}
}
