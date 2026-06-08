using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPLazyRolloverKeyPair : SPAutoSerializingObject
{
	[Persisted]
	private int m_lazyExpirationHours;

	[Persisted]
	private string m_publicKey;

	[Persisted]
	private string m_privateKeyObjectName;

	[Persisted]
	private List<SPKeyPairHistoryEntry> m_history;

	private List<SPSecureDBCredential> m_secretsPendingUpdate = new List<SPSecureDBCredential>();

	internal IDateTimeProvider DateTimeProvider = SystemDateTimeProvider.Instance;

	private SPPersistedObject m_parent;

	public string PublicKey => m_publicKey;

	public SPLazyRolloverKeyPair()
	{
	}

	public SPLazyRolloverKeyPair(SPPersistedObject parent, int lazyExpirationHours)
	{
		m_parent = parent;
		m_history = new List<SPKeyPairHistoryEntry>();
		m_lazyExpirationHours = lazyExpirationHours;
	}

	public string GetPrivateKey(string publicKey)
	{
		if (string.IsNullOrEmpty(publicKey))
		{
			throw new ArgumentNullException("publicKey");
		}
		string text = null;
		if (publicKey == m_publicKey)
		{
			text = m_privateKeyObjectName;
		}
		else
		{
			DateTime utcNow = DateTimeProvider.UtcNow;
			foreach (SPKeyPairHistoryEntry item in m_history)
			{
				if (!item.Expired(utcNow) && item.PublicKey == publicKey)
				{
					text = item.PrivateKeyObjectName;
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		SPSecureDBCredential privateKey = GetPrivateKeySecureDBCredential(text);
		if (privateKey == null)
		{
			ULS.SendTraceTag(24932692u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find a SPEncryptedString for private key Name:{0}", text);
			throw new InvalidOperationException("Unable to find a SPEncryptedString for a given private key object name");
		}
		string result = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			result = privateKey.Password;
		});
		return result;
	}

	public void SetKeyPair(string publicKey, string privateKey)
	{
		if (string.IsNullOrEmpty(publicKey))
		{
			throw new ArgumentNullException("publicKey");
		}
		if (privateKey == null || privateKey.Length <= 0)
		{
			throw new ArgumentNullException("privateKey");
		}
		if (m_publicKey != null)
		{
			MoveCurrentKeyPairToHistory();
		}
		m_publicKey = publicKey;
		m_privateKeyObjectName = "LRKP" + Guid.NewGuid().ToString();
		SPSecureDBCredential sPSecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings(m_privateKeyObjectName, bNeedEncrypt: true, SPUtilityInternal.VKEY_FPSECredentials, m_parent);
		sPSecureDBCredential.Username = "UserName";
		sPSecureDBCredential.Password = privateKey;
		m_secretsPendingUpdate.Add(sPSecureDBCredential);
	}

	public void Update()
	{
		CommitNewPrivateKeys();
		RemoveExpiredHistoryEntries();
	}

	public void Delete()
	{
		if (m_privateKeyObjectName != null)
		{
			DeletePrivateKeySecureDBCredential(m_privateKeyObjectName);
		}
		foreach (SPKeyPairHistoryEntry item in m_history)
		{
			DeletePrivateKeySecureDBCredential(item.PrivateKeyObjectName);
		}
		m_history.Clear();
	}

	protected override void OnDeserialization()
	{
		m_parent = m_ContainingObject;
		base.OnDeserialization();
	}

	internal void RemoveAllEncryptedStringSecrets()
	{
		if (m_privateKeyObjectName != null && DeletePrivateKeyEncryptedString(m_privateKeyObjectName))
		{
			m_publicKey = null;
			m_privateKeyObjectName = null;
		}
		for (int num = m_history.Count - 1; num >= 0; num--)
		{
			SPKeyPairHistoryEntry sPKeyPairHistoryEntry = m_history[num];
			if (DeletePrivateKeyEncryptedString(sPKeyPairHistoryEntry.PrivateKeyObjectName))
			{
				m_history.Remove(sPKeyPairHistoryEntry);
			}
		}
	}

	private void MoveCurrentKeyPairToHistory()
	{
		SPKeyPairHistoryEntry item = new SPKeyPairHistoryEntry(m_publicKey, m_privateKeyObjectName, DateTimeProvider.UtcNow.AddHours(m_lazyExpirationHours));
		m_history.Add(item);
	}

	private void CommitNewPrivateKeys()
	{
		foreach (SPSecureDBCredential item in m_secretsPendingUpdate)
		{
			item.Update();
		}
		m_secretsPendingUpdate.Clear();
	}

	private void RemoveExpiredHistoryEntries()
	{
		for (int num = m_history.Count - 1; num >= 0; num--)
		{
			SPKeyPairHistoryEntry sPKeyPairHistoryEntry = m_history[num];
			if (sPKeyPairHistoryEntry.Expired(DateTimeProvider.UtcNow))
			{
				DeletePrivateKeySecureDBCredential(sPKeyPairHistoryEntry.PrivateKeyObjectName);
				m_history.Remove(sPKeyPairHistoryEntry);
			}
		}
	}

	private SPEncryptedString GetPrivateKeyEncryptedString(string name)
	{
		return m_parent.GetChild<SPEncryptedString>(name);
	}

	private bool DeletePrivateKeyEncryptedString(string name)
	{
		SPEncryptedString privateKeyEncryptedString = GetPrivateKeyEncryptedString(name);
		if (privateKeyEncryptedString != null)
		{
			privateKeyEncryptedString.Delete();
			return true;
		}
		return false;
	}

	private SPSecureDBCredential GetPrivateKeySecureDBCredential(string name)
	{
		foreach (SPSecureDBCredential item in m_secretsPendingUpdate)
		{
			if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return item;
			}
		}
		return m_parent.GetChild<SPSecureDBCredential>(name);
	}

	private void DeletePrivateKeySecureDBCredential(string name)
	{
		SPSecureDBCredential privateKeySecureDBCredential = GetPrivateKeySecureDBCredential(name);
		if (privateKeySecureDBCredential != null)
		{
			privateKeySecureDBCredential.Delete();
		}
	}
}
