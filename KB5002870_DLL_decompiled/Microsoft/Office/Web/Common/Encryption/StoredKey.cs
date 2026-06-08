using System;
using System.Security.Cryptography;

namespace Microsoft.Office.Web.Common.Encryption;

[Serializable]
public class StoredKey
{
	private readonly byte[] _key;

	private long _timeStampTick;

	private long _keyVersion;

	public StoredKey(EncryptionKey key)
	{
		_key = Protect(key.GetKey());
		_timeStampTick = key.TimeStampTick;
		_keyVersion = key.KeyVersion;
	}

	public EncryptionKey GetKey()
	{
		byte[] array = Unprotect(_key);
		if (array != null)
		{
			return new EncryptionKey(array, _timeStampTick, _keyVersion);
		}
		return null;
	}

	private byte[] Protect(byte[] data)
	{
		try
		{
			return ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
		}
		catch (CryptographicException ex)
		{
			Log.TraceTag(19511297u, (LogCategory)671, Log.Level.Error, "Encryption Key was not encrypted. An error occurred. Exception: {0}", ex);
			return null;
		}
	}

	private byte[] Unprotect(byte[] data)
	{
		try
		{
			return ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
		}
		catch (CryptographicException ex)
		{
			Log.TraceTag(19511298u, (LogCategory)671, Log.Level.Error, "Encryption Key was not decrypted. An error occurred. Exception: {0}", ex);
			return null;
		}
	}
}
