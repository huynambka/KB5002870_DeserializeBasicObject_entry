using System;
using System.IO;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;

namespace Microsoft.Office.Web.Common.Encryption;

public class StreamEncryptionUtils : IStreamEncryptionUtils
{
	private readonly IEncryptionKeyManagementService _encryptionKeyManagementService;

	private readonly IKeyPathGenerator _keyPathGenerator;

	private readonly IOutputStreamFactory _outputStreamFactory;

	private readonly Encoding _streamEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	public readonly int Aes256BlockSizeInBits;

	public readonly int CiphertextChunkSize;

	public const int PlaintextChunkSize = 65536;

	protected StreamEncryptionUtils(IEncryptionKeyManagementService encryptionKeyManagementService, IKeyPathGenerator keyPathGenerator, IOutputStreamFactory outputStreamFactory)
	{
		Aes256BlockSizeInBits = GetAes256BlockSize();
		CiphertextChunkSize = GetDecryptionChunkSize();
		_encryptionKeyManagementService = encryptionKeyManagementService;
		_keyPathGenerator = keyPathGenerator;
		_outputStreamFactory = outputStreamFactory;
	}

	public static StreamEncryptionUtils CreateInstance(IEncryptionKeyManagementService encryptionKeyManagementService, IKeyPathGenerator keyPathGenerator, IOutputStreamFactory outputStreamFactory)
	{
		return new StreamEncryptionUtils(encryptionKeyManagementService, keyPathGenerator, outputStreamFactory);
	}

	public Stream EncryptStream(PrivateKey privateKey, Stream unencryptedStream, int unencryptedStreamLength)
	{
		byte[] buffer = new byte[65536];
		GetLastChunkInfo(unencryptedStreamLength, out var lastChunkIndex, out var lastChunkSize);
		EncryptionKey encryptionKey = _encryptionKeyManagementService.GetEncryptionKey();
		privateKey.EncryptionKeyTimeStampTick = encryptionKey.TimeStampTick;
		Stream stream = _outputStreamFactory.CreateStream(CalculateEncryptedStreamLength(unencryptedStreamLength));
		checked
		{
			try
			{
				using (Aes aes = Aes.Create())
				{
					byte[] buffer2 = new byte[65636];
					using MemoryStream memoryStream = new MemoryStream(buffer2);
					for (int i = 0; i <= lastChunkIndex; i++)
					{
						memoryStream.SetLength(0L);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						ConfigureAes256Encrpytion(aes, encryptionKey, privateKey, i);
						ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
						CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
						using (BinaryWriter binaryWriter = new BinaryWriter(cryptoStream, _streamEncoding, leaveOpen: true))
						{
							int num = 0;
							int num2 = ((i != lastChunkIndex) ? 65536 : lastChunkSize);
							while (num2 > 0)
							{
								int num3 = unencryptedStream.Read(buffer, num, num2);
								num2 -= num3;
								num += num3;
								if (num3 <= 0)
								{
									Log.TraceTag(20021922u, (LogCategory)671, Log.Level.Error, "Unexpected number of bytes ({0}) read from stream at chunk {1}, expected to read {2}", num, i, (i != lastChunkIndex) ? 65536 : lastChunkSize);
									stream.Dispose();
									return null;
								}
							}
							binaryWriter.Write(buffer, 0, num);
						}
						if (!cryptoStream.HasFlushedFinalBlock)
						{
							cryptoStream.FlushFinalBlock();
						}
						stream.Write(buffer2, 0, (int)memoryStream.Length);
					}
				}
				try
				{
					_ = (int)stream.Length;
				}
				catch (OverflowException ex)
				{
					Log.TraceTag(20021923u, (LogCategory)671, Log.Level.Error, "Overflow happened when trying to convert the encrypted stream length from long to int. {0}", ex);
					throw;
				}
				stream = _outputStreamFactory.PrepareForUse(stream);
				return stream;
			}
			catch (Exception ex2)
			{
				Log.TraceTag(20021952u, (LogCategory)671, Log.Level.Error, "Unexpected exception while encrypting. {0}", ex2);
				stream.Dispose();
				throw;
			}
		}
	}

	public StreamDecryptionMetadata GetStreamDecryptionMetadata(long offset, int length, long fileSize)
	{
		try
		{
			long num = checked(offset + length - 1);
			int val = checked((int)(fileSize - 1)) / CiphertextChunkSize;
			checked
			{
				int num2 = (int)unchecked(offset / 65536);
				int val2 = (int)unchecked(num / 65536);
				int readOffsetOfFirstChunkInPlaintext = (int)unchecked(offset % 65536);
				int num3 = Math.Min(val2, val);
				int num4 = num2 * CiphertextChunkSize;
				int num5 = num3 - num2 + 1;
				int num6 = num5 * CiphertextChunkSize;
				if (num4 + num6 > fileSize)
				{
					num6 = (int)fileSize - num4;
				}
				int estimatedMaxLengthOfPlaintextStreamResponse = Math.Min(num5 * 65536, length);
				return new StreamDecryptionMetadata(num2, readOffsetOfFirstChunkInPlaintext, num4, num6, estimatedMaxLengthOfPlaintextStreamResponse);
			}
		}
		catch (OverflowException ex)
		{
			Log.TraceTag(19931338u, (LogCategory)671, Log.Level.Error, "Overflow happened when trying to compute cache decryption metadata. {0}", ex);
			throw new FaultException();
		}
	}

	public Stream DecryptStream(PrivateKey privateKey, int encryptedStreamLength, Stream encryptedStream, EncryptionKey key, StreamDecryptionMetadata streamDecryptionMetadata)
	{
		byte[] array = new byte[CiphertextChunkSize];
		byte[] array2 = new byte[1024];
		int num = streamDecryptionMetadata.ReadOffsetOfFirstChunkInPlaintext;
		int num2 = encryptedStreamLength;
		int num3 = int.MinValue;
		int num4 = int.MinValue;
		int num5 = int.MinValue;
		int num6 = streamDecryptionMetadata.FirstChunkToRead;
		Stream stream = _outputStreamFactory.CreateStream(streamDecryptionMetadata.EstimatedMaxLengthOfPlaintextStreamResponse);
		checked
		{
			try
			{
				using (Aes aesAlg = Aes.Create())
				{
					do
					{
						num3 = encryptedStream.Read(array, 0, array.Length);
						ConfigureAes256Encrpytion(aesAlg, key, privateKey, num6);
						using (BinaryReader binaryReader = GetDecryptingBinaryReader(aesAlg, array, num3))
						{
							num5 = 0;
							do
							{
								if (num > 0)
								{
									num4 = binaryReader.Read(array2, 0, Math.Min(num, array2.Length));
									num -= num4;
									num5 += num4;
								}
								else if (num2 > 0)
								{
									num4 = binaryReader.Read(array2, 0, Math.Min(num2, array2.Length));
									stream.Write(array2, 0, num4);
									num2 -= num4;
									num5 += num4;
								}
								else
								{
									num4 = binaryReader.Read(array2, 0, array2.Length);
								}
							}
							while (num4 > 0);
						}
						num6++;
					}
					while (num2 > 0 && num5 > 0);
				}
				stream = _outputStreamFactory.PrepareForUse(stream);
				return stream;
			}
			catch (Exception ex)
			{
				stream.Dispose();
				Log.TraceTag(19801361u, (LogCategory)671, Log.Level.Error, "Unexpected exception while decrypting. {0}. Stream Lenght: {1}. Decryption metadata: {2}. Number of bytes remaining: {3}. Offset bytes remaining: {4}. Encrypted stream read in outer loop: {5}. Bytes read in inner loop: {6}. Cumulative bytes read in current chunk", ex, encryptedStreamLength, streamDecryptionMetadata, num2, num, num3, num4, num5);
				throw;
			}
		}
	}

	internal virtual void GetLastChunkInfo(int requestStreamLength, out int lastChunkIndex, out int lastChunkSize)
	{
		lastChunkIndex = requestStreamLength / 65536;
		lastChunkSize = requestStreamLength % 65536;
		checked
		{
			if (lastChunkSize == 0)
			{
				lastChunkIndex--;
				lastChunkSize = 65536;
			}
		}
	}

	internal virtual int CalculateEncryptedStreamLength(int unencryptedStreamLength)
	{
		int num = unencryptedStreamLength;
		checked
		{
			int num2 = unchecked(unencryptedStreamLength / 65536) + 1;
			int num3 = unchecked(Aes256BlockSizeInBits / 8);
			num += num2 * num3;
			if (unchecked(unencryptedStreamLength % num3) == 0)
			{
				num += num3;
			}
			return num;
		}
	}

	internal virtual void ConfigureAes256Encrpytion(Aes aesAlg, EncryptionKey key, PrivateKey privateKey, int chunkIndex)
	{
		try
		{
			aesAlg.Key = key.GetKey();
			aesAlg.IV = GetInitializationVector(_keyPathGenerator.PathFromKey(privateKey), chunkIndex);
			aesAlg.Mode = CipherMode.CBC;
			aesAlg.Padding = PaddingMode.PKCS7;
		}
		catch (CryptographicException ex)
		{
			string text = "";
			text = text + "Key: " + BitConverter.ToString(key.GetKey()).ToString() + "\n";
			KeySizes[] legalKeySizes = aesAlg.LegalKeySizes;
			foreach (KeySizes keySizes in legalKeySizes)
			{
				text = text + "Required key size in bits: min: " + keySizes.MinSize + " max: " + keySizes.MaxSize + " skip: " + keySizes.SkipSize + "\n";
			}
			text = text + "Actual key size in bytes: " + key.GetKey().Length + "\n";
			throw new InvalidOperationException(text + "CryptographicException message: " + ex.Message);
		}
	}

	internal virtual byte[] GetInitializationVector(string fileName, int chunkIndex)
	{
		using SHA256 sHA = new SHA256CryptoServiceProvider();
		byte[] sourceArray = sHA.ComputeHash(Encoding.UTF8.GetBytes(fileName + "_" + chunkIndex));
		byte[] array = new byte[16];
		Array.Copy(sourceArray, array, array.Length);
		return array;
	}

	internal virtual BinaryReader GetDecryptingBinaryReader(Aes aesAlg, byte[] buffer, int bufferLength)
	{
		ICryptoTransform cryptoTransform = null;
		Stream stream = null;
		CryptoStream cryptoStream = null;
		try
		{
			cryptoTransform = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
			stream = new MemoryStream(buffer, 0, bufferLength);
			cryptoStream = new CryptoStream(stream, cryptoTransform, CryptoStreamMode.Read);
			return new BinaryReader(cryptoStream);
		}
		catch (Exception)
		{
			cryptoStream?.Dispose();
			stream?.Dispose();
			cryptoTransform?.Dispose();
			throw;
		}
	}

	private int GetAes256BlockSize()
	{
		int blockSize;
		using (Aes aes = Aes.Create())
		{
			blockSize = aes.BlockSize;
		}
		if (blockSize != 128)
		{
			Log.TraceTag(19801362u, (LogCategory)671, Log.Level.Error, "The block size of AES 256 algorithm: {0} doesn't match the expected number 128", blockSize);
			throw new InvalidOperationException("The block size of AES 256 algorithm doesn't match the expectation.");
		}
		return blockSize;
	}

	private int GetDecryptionChunkSize()
	{
		checked
		{
			return 65536 + unchecked(Aes256BlockSizeInBits / 8);
		}
	}
}
