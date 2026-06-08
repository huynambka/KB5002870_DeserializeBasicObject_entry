using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class AESEncryptionUtility : IEncryptionUtility
{
	private const int _NumberOfBitsInByte = 8;

	private byte[] _key;

	public AESEncryptionUtility(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1339915u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "AESEncryptionUtility.GetKey(): searchApp is null.");
			throw new InvalidOperationException("searchApp is null. Cannot perform the encryption without the search application.");
		}
		if (searchApp.AESEncryptionKey == null || searchApp.AESEncryptionKey.Length == 0)
		{
			ULS.SendTraceTag(1339916u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "AESEncryptionUtility.GetKey(): Key retrieved from searchApp is either null or empty.");
			throw new InvalidOperationException("searchApp supplied key should not be null or empty.");
		}
		_key = searchApp.AESEncryptionKey;
	}

	public AESEncryptionUtility(SearchServiceApplicationProxy searchAppProxy)
	{
		if ((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1339917u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "DESEncryptionUtility.GetKey(): searchAppProxy is null.");
			throw new InvalidOperationException("searchAppProxy is null. Cannot perform the encryption without the search application proxy.");
		}
		if (searchAppProxy.AESEncryptionKey == null || searchAppProxy.AESEncryptionKey.Length == 0)
		{
			ULS.SendTraceTag(1339918u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "DESEncryptionUtility.GetKey(): Key retrieved from searchAppProxy is either null or empty.");
			throw new InvalidOperationException("searchAppProxy supplied key should not be null or empty.");
		}
		_key = searchAppProxy.AESEncryptionKey;
	}

	public byte[] Encrypt(byte[] buffer)
	{
		return Transform(buffer, encrypt: true);
	}

	public byte[] Decrypt(byte[] buffer)
	{
		return Transform(buffer, encrypt: false);
	}

	public string Encrypt(string clearText)
	{
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] bytes = unicodeEncoding.GetBytes(clearText);
		byte[] inArray = Encrypt(bytes);
		return Convert.ToBase64String(inArray);
	}

	public string Decrypt(string blurryText)
	{
		UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
		byte[] buffer = Convert.FromBase64String(blurryText);
		byte[] bytes = Decrypt(buffer);
		return unicodeEncoding.GetString(bytes);
	}

	private static byte[] Transform(byte[] buffer, ICryptoTransform transformer)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, transformer, CryptoStreamMode.Write);
		cryptoStream.Write(buffer, 0, buffer.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	private byte[] Transform(byte[] buffer, bool encrypt)
	{
		if (buffer == null || (buffer.Length == 0 && !encrypt))
		{
			return buffer;
		}
		using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
		byte[] array = buffer;
		aesCryptoServiceProvider.Key = _key;
		aesCryptoServiceProvider.Mode = CipherMode.CBC;
		ICryptoTransform cryptoTransform = null;
		try
		{
			int num = aesCryptoServiceProvider.BlockSize / 8;
			byte[] array2 = new byte[num];
			if (encrypt)
			{
				using RandomNumberGenerator randomNumberGenerator = new RNGCryptoServiceProvider();
				randomNumberGenerator.GetBytes(array2);
				aesCryptoServiceProvider.IV = array2;
				cryptoTransform = aesCryptoServiceProvider.CreateEncryptor();
			}
			else
			{
				Buffer.BlockCopy(buffer, 0, array2, 0, num);
				aesCryptoServiceProvider.IV = array2;
				array = new byte[buffer.Length - num];
				Buffer.BlockCopy(buffer, num, array, 0, array.Length);
				cryptoTransform = aesCryptoServiceProvider.CreateDecryptor();
			}
			byte[] array3 = Transform(array, cryptoTransform);
			if (encrypt)
			{
				byte[] array4 = new byte[num + array3.Length];
				Buffer.BlockCopy(array2, 0, array4, 0, num);
				Buffer.BlockCopy(array3, 0, array4, num, array3.Length);
				return array4;
			}
			return array3;
		}
		finally
		{
			cryptoTransform.Dispose();
		}
	}
}
