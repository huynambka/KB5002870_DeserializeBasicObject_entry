using System;
using System.Linq;
using System.Security.Cryptography;

namespace AbsBlobStore.Migration;

public class SPOContainerEncryptionInfo
{
	private byte[] _key;

	public string Hash { get; set; }

	public string Salt { get; set; }

	public SPOContainerEncryptionInfo()
	{
		using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
		using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();
		using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		sHA256CryptoServiceProvider.Initialize();
		byte[] array = new byte[64];
		rNGCryptoServiceProvider.GetBytes(array);
		byte[] inArray = sHA256CryptoServiceProvider.ComputeHash(array.Concat(aesCryptoServiceProvider.Key).ToArray());
		Hash = Convert.ToBase64String(inArray);
		Salt = Convert.ToBase64String(array);
		_key = aesCryptoServiceProvider.Key;
	}

	public byte[] GetKey()
	{
		return _key;
	}
}
