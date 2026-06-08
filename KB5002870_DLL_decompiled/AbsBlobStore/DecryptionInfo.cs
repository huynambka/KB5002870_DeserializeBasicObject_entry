using System;
using System.Linq;
using System.Security.Cryptography;
using AbsBlobStore.SerializationElements.AbsCrypto;

namespace AbsBlobStore;

public class DecryptionInfo : IEquatable<DecryptionInfo>
{
	public byte[] KEY { get; internal set; }

	public byte[] IV { get; private set; }

	public DecryptionInfo(byte[] key, byte[] iv)
	{
		KEY = key;
		IV = iv;
	}

	internal DecryptionInfo()
	{
		using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
		KEY = aesCryptoServiceProvider.Key;
		IV = aesCryptoServiceProvider.IV;
	}

	internal static bool IsNullOrEmpty(DecryptionInfo decryptionInfo)
	{
		if (decryptionInfo != null && decryptionInfo.KEY != null && decryptionInfo.IV != null && decryptionInfo.KEY.Length != 0)
		{
			return decryptionInfo.IV.Length == 0;
		}
		return true;
	}

	internal static DecryptionInfo Deserialize(DecryptionInfoElement element)
	{
		return new DecryptionInfo(element.KEY, element.IV);
	}

	internal DecryptionInfoElement CreateDecryptionInfoElement()
	{
		DecryptionInfoElement decryptionInfoElement = new DecryptionInfoElement();
		decryptionInfoElement.KEY = KEY;
		decryptionInfoElement.IV = IV;
		return decryptionInfoElement;
	}

	public bool Equals(DecryptionInfo other)
	{
		if (other != null && KEY.SequenceEqual(other.KEY))
		{
			return IV.SequenceEqual(other.IV);
		}
		return false;
	}
}
