using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.PerformancePoint.Scorecards;

public class EncryptDecrypt
{
	private byte[] _key;

	private byte[] _iv;

	public static void GenerateKeyIv(out byte[] key, out byte[] iv)
	{
		AesManaged aesManaged = new AesManaged();
		aesManaged.GenerateKey();
		aesManaged.GenerateIV();
		key = aesManaged.Key;
		iv = aesManaged.IV;
		aesManaged.Clear();
	}

	public EncryptDecrypt(byte[] key, byte[] iv)
	{
		_key = key;
		_iv = iv;
	}

	public byte[] Encrypt(string data)
	{
		AesManaged aesManaged = new AesManaged();
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = null;
		StreamWriter streamWriter = null;
		try
		{
			ICryptoTransform transform = aesManaged.CreateEncryptor(_key, _iv);
			cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			streamWriter = new StreamWriter(cryptoStream);
			streamWriter.Write(data);
		}
		finally
		{
			streamWriter?.Close();
			cryptoStream?.Close();
			memoryStream.Close();
			aesManaged.Clear();
		}
		return memoryStream.ToArray();
	}

	public string EncryptString(string data)
	{
		byte[] inArray = Encrypt(data);
		return Convert.ToBase64String(inArray);
	}

	public string Decrypt(byte[] cipherText)
	{
		string empty = string.Empty;
		AesManaged aesManaged = new AesManaged();
		MemoryStream memoryStream = null;
		CryptoStream cryptoStream = null;
		StreamReader streamReader = null;
		try
		{
			ICryptoTransform transform = aesManaged.CreateDecryptor(_key, _iv);
			memoryStream = new MemoryStream(cipherText);
			cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
			streamReader = new StreamReader(cryptoStream);
			return streamReader.ReadToEnd();
		}
		finally
		{
			streamReader?.Close();
			cryptoStream?.Close();
			memoryStream?.Close();
			aesManaged.Clear();
		}
	}

	public string DecryptString(string encryptedValue)
	{
		byte[] cipherText = Convert.FromBase64String(encryptedValue);
		return Decrypt(cipherText);
	}
}
