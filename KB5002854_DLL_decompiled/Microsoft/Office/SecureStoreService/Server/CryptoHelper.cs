using System;
using System.Globalization;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.SecureStoreService.Server.KeyManagement;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class CryptoHelper
{
	public const int HashIteration = 100000;

	private const string ChecksumBlock = "Microsoft.Office.Server.SecureStoreService";

	private const string PassphrasePostfix = "^&*()-_+=~`[]{}|\\:;\"'<>,.?/";

	private const string PassphrasePrefix = "!@#$%^&*()-_+=";

	private const string UniqueCodeAlphabets = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";

	private const int UniqueCodeLength = 8;

	private static byte[] DpApiEntropy = new byte[5] { 9, 8, 7, 6, 5 };

	private static char[] UniqueCodeCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".ToCharArray();

	private static SHA256Managed hashProvider = new SHA256Managed();

	public static SymmetricAlgorithm Aes()
	{
		AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
		aesCryptoServiceProvider.Mode = CipherMode.CBC;
		return aesCryptoServiceProvider;
	}

	public static byte[] Decrypt(byte[] block, byte[] key, byte[] iv)
	{
		try
		{
			SymmetricAlgorithm symmetricAlgorithm = Aes();
			symmetricAlgorithm.IV = iv;
			symmetricAlgorithm.Key = key;
			ArgumentValidator.Validate(block, "block");
			ArgumentValidator.Validate(key, "key");
			ArgumentValidator.Validate(iv, "iv");
			ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateDecryptor();
			return cryptoTransform.TransformFinalBlock(block, 0, block.Length);
		}
		catch (CryptographicException ex)
		{
			ULS.SendTraceTag(1701604657u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unable to decrypt block : {0}.", ex.ToString());
			throw new InvalidMasterKeyException();
		}
	}

	[DataProtectionPermission(SecurityAction.Demand, Flags = DataProtectionPermissionFlags.UnprotectData)]
	public static byte[] DecryptUsingDpApi(byte[] block)
	{
		if (block == null)
		{
			return null;
		}
		return ProtectedData.Unprotect(block, DpApiEntropy, DataProtectionScope.LocalMachine);
	}

	public static byte[] Encrypt(byte[] block, byte[] key, byte[] iv)
	{
		SymmetricAlgorithm symmetricAlgorithm = Aes();
		symmetricAlgorithm.IV = iv;
		symmetricAlgorithm.Key = key;
		ArgumentValidator.Validate(block, "block");
		ArgumentValidator.Validate(key, "key");
		ArgumentValidator.Validate(iv, "iv");
		ICryptoTransform cryptoTransform = symmetricAlgorithm.CreateEncryptor();
		return cryptoTransform.TransformFinalBlock(block, 0, block.Length);
	}

	[DataProtectionPermission(SecurityAction.Demand, Flags = DataProtectionPermissionFlags.ProtectData)]
	public static byte[] EncryptUsingDpApi(byte[] block)
	{
		if (block == null)
		{
			return null;
		}
		return ProtectedData.Protect(block, DpApiEntropy, DataProtectionScope.LocalMachine);
	}

	public static byte[] GenerateEncryptedMasterKey(byte[] passPhraseHash, out byte[] iv, out byte[] checksum)
	{
		byte[] array = GenerateMasterKey(out iv);
		checksum = GetChecksum(array, iv);
		return EncryptMasterKey(array, passPhraseHash, iv);
	}

	public static byte[] GenerateMasterKey(out byte[] iv)
	{
		byte[] array = new byte[32];
		iv = new byte[16];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetNonZeroBytes(array);
		rNGCryptoServiceProvider.GetNonZeroBytes(iv);
		return array;
	}

	public static byte[] GetChecksum(byte[] key, byte[] iv)
	{
		return Encrypt(Encoding.UTF8.GetBytes("Microsoft.Office.Server.SecureStoreService"), key, iv);
	}

	public static byte[] GetPassPhraseHash(string passPhrase)
	{
		if (string.IsNullOrEmpty(passPhrase))
		{
			throw new ArgumentException("passPhrase");
		}
		string s = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { "!@#$%^&*()-_+=", passPhrase, "^&*()-_+=~`[]{}|\\:;\"'<>,.?/" });
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		return HashByteArray(bytes);
	}

	internal static byte[] EncryptMasterKey(byte[] block, byte[] key, byte[] iv)
	{
		byte[] array = Encrypt(block, key, iv);
		if (array.Length > 48)
		{
			ULS.SendTraceTag(1078668u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Length of encryptedKey is more than expected. Actual Length = {0}, Expected = {1}", new object[2] { array.Length, 48 }));
			ULS.SendTraceTag(1078669u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "block = {0}, iv = {1}, encryptedKey={2}", new object[3]
			{
				GetHexString(block),
				GetHexString(iv),
				GetHexString(array)
			}));
			throw new InvalidMasterKeyException();
		}
		return array;
	}

	internal static byte[] GetPassPhraseHash(SecureString secureString)
	{
		if (secureString == null)
		{
			return null;
		}
		string passPhrase = SecureStringHelper.MakeStringFromSecureString(secureString);
		return GetPassPhraseHash(passPhrase);
	}

	internal static string GetUniqueEnoughCode()
	{
		byte[] array = new byte[8];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		rNGCryptoServiceProvider.GetNonZeroBytes(array);
		StringBuilder stringBuilder = new StringBuilder(8);
		byte[] array2 = array;
		foreach (byte value in array2)
		{
			int startIndex = Convert.ToInt32(value) % "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890".Length;
			stringBuilder.Append(UniqueCodeCharacters, startIndex, 1);
		}
		return stringBuilder.ToString();
	}

	internal static byte[] HashByteArray(byte[] pp)
	{
		byte[] array = hashProvider.ComputeHash(pp);
		for (int i = 0; i < 100000; i++)
		{
			array = hashProvider.ComputeHash(array);
		}
		return array;
	}

	private static string GetHexString(byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b in bytes)
		{
			stringBuilder.AppendFormat("{0:X2} ", b);
		}
		return stringBuilder.ToString();
	}
}
