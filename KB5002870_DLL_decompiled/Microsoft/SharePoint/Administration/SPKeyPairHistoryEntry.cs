using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPKeyPairHistoryEntry : SPAutoSerializingObject
{
	[Persisted]
	private string m_publicKey;

	[Persisted]
	private string m_privateKeyObjectName;

	[Persisted]
	private DateTime m_expires;

	public string PublicKey => m_publicKey;

	public string PrivateKeyObjectName => m_privateKeyObjectName;

	public SPKeyPairHistoryEntry()
	{
	}

	public SPKeyPairHistoryEntry(string publicKey, string privateKeyObjectName, DateTime expires)
	{
		if (string.IsNullOrEmpty(publicKey))
		{
			throw new ArgumentNullException("publicKey");
		}
		if (privateKeyObjectName == null)
		{
			throw new ArgumentNullException("privateKeyObjectName");
		}
		m_publicKey = publicKey;
		m_privateKeyObjectName = privateKeyObjectName;
		m_expires = expires;
	}

	public bool Expired(DateTime currentTimeUtc)
	{
		return currentTimeUtc >= m_expires;
	}
}
