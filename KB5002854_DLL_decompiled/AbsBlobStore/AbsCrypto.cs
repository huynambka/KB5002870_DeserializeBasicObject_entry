using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public static class AbsCrypto
{
	public static async Task EncryptAsync(Stream clearStream, Stream encryptedStream, DecryptionInfo decryptionInfo)
	{
		await EncryptAsync(clearStream, encryptedStream, decryptionInfo, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task EncryptAsync(Stream clearStream, Stream encryptedStream, DecryptionInfo decryptionInfo, CancellationToken cancellationToken)
	{
		Utils.ResetStream(clearStream);
		int blockSize = 64320;
		byte[] clearBlock = new byte[blockSize];
		byte[] encryptedBlock = new byte[blockSize];
		using AesCryptoServiceProvider cryptoProvider = new AesCryptoServiceProvider();
		using ICryptoTransform encryptor = cryptoProvider.CreateEncryptor(decryptionInfo.KEY, decryptionInfo.IV);
		while (clearStream.Position < clearStream.Length)
		{
			int bytesRead = await clearStream.ReadAsync(clearBlock, 0, blockSize, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			int encryptedBlockLength;
			if (clearStream.Position == clearStream.Length)
			{
				encryptedBlock = encryptor.TransformFinalBlock(clearBlock, 0, bytesRead);
				encryptedBlockLength = encryptedBlock.Length;
			}
			else
			{
				encryptedBlockLength = encryptor.TransformBlock(clearBlock, 0, bytesRead, encryptedBlock, 0);
			}
			await encryptedStream.WriteAsync(encryptedBlock, 0, encryptedBlockLength, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		Utils.ResetStream(encryptedStream);
	}

	public static async Task DecryptAsync(Stream encryptedStream, DecryptionInfo decryptionInfo, Stream clearStream)
	{
		await DecryptAsync(encryptedStream, decryptionInfo, clearStream, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task DecryptAsync(Stream encryptedStream, DecryptionInfo decryptionInfo, Stream clearStream, CancellationToken cancellationToken)
	{
		Utils.ResetStream(encryptedStream);
		int blockSize = 64320;
		byte[] clearBlock = new byte[blockSize];
		byte[] encryptedBlock = new byte[blockSize];
		using AesCryptoServiceProvider cryptoProvider = new AesCryptoServiceProvider();
		using ICryptoTransform decryptor = cryptoProvider.CreateDecryptor(decryptionInfo.KEY, decryptionInfo.IV);
		while (encryptedStream.Position < encryptedStream.Length)
		{
			int bytesRead = await encryptedStream.ReadAsync(encryptedBlock, 0, blockSize, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			int decryptedBlockLength;
			if (encryptedStream.Position == encryptedStream.Length)
			{
				clearBlock = decryptor.TransformFinalBlock(encryptedBlock, 0, bytesRead);
				decryptedBlockLength = clearBlock.Length;
			}
			else
			{
				decryptedBlockLength = decryptor.TransformBlock(encryptedBlock, 0, bytesRead, clearBlock, 0);
			}
			await clearStream.WriteAsync(clearBlock, 0, decryptedBlockLength, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		Utils.ResetStream(clearStream);
	}

	internal static byte[] Unprotect(byte[] cipherText)
	{
		return ProtectedData.Unprotect(cipherText, null, DataProtectionScope.LocalMachine);
	}

	internal static byte[] Protect(byte[] clearText)
	{
		return ProtectedData.Protect(clearText, null, DataProtectionScope.LocalMachine);
	}

	public static string GetMD5Hash(Stream data)
	{
		Utils.ResetStream(data);
		using MD5 mD = MD5.Create();
		return Convert.ToBase64String(mD.ComputeHash(data));
	}

	private static bool IsRsaKeySizeTooSmall(int keySize)
	{
		return keySize < 2048;
	}
}
