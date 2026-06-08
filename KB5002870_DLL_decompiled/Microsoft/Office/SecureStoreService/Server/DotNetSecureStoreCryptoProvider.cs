using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal class DotNetSecureStoreCryptoProvider : ISecureStoreCryptoProvider
{
	private const int DeriveKeyIterations = 1;

	private const int AesBlockSize = 128;

	private const CipherMode AesCipherModeCbc = CipherMode.CBC;

	private const string HashAlgorithmName = "SHA256";

	private const int SaltLength = 32;

	private const int AesKeyLength = 32;

	private const int AesIvLength = 16;

	private RNGCryptoServiceProvider rngCryptoServiceProvider;

	public DotNetSecureStoreCryptoProvider()
	{
		rngCryptoServiceProvider = new RNGCryptoServiceProvider();
	}

	public byte[] Encrypt(IList<SecureStoreServiceClaim> claims, SerializableSecureStoreCredentialCollection credentials, byte[] secureKey)
	{
		byte[] array = null;
		SerializableSecureStoreCredential serializableSecureStoreCredential = credentials.FirstOrDefault((SerializableSecureStoreCredential credential) => (int)credential.CredentialType == 7);
		if (serializableSecureStoreCredential != null)
		{
			return EncryptDbCertificateCredentials(claims, credentials, secureKey);
		}
		return EncryptDbCredentials(claims, credentials, secureKey);
	}

	public bool Decrypt(byte[] crypt, out IList<SecureStoreServiceClaim> claims, out SerializableSecureStoreCredentialCollection credentials, byte[] secureKey)
	{
		claims = null;
		credentials = null;
		byte[] extractedDbCredentialData = null;
		SecureStoreDbCredentialByteOrderMarker.Instance.DecodeData(crypt, out extractedDbCredentialData, out var credentialType);
		bool flag = false;
		try
		{
			if (credentialType == SecureStoreDbCredentialType.SecureStoreDbCertificateCredential)
			{
				flag = DecryptDbCertificateCredentials(extractedDbCredentialData, secureKey, out claims, out credentials);
			}
		}
		catch (SerializationException)
		{
		}
		if (!flag || credentials == null || credentials.Count == 0)
		{
			flag = DecryptDbCredentials(crypt, out claims, out credentials, secureKey);
		}
		return flag;
	}

	public byte[] Encrypt(byte[] secureKey, byte[] plainText)
	{
		return EncryptInternal(plainText, secureKey);
	}

	public bool Decrypt(byte[] secureKey, byte[] crypt, out byte[] plainText)
	{
		return DecryptInternal(crypt, secureKey, out plainText);
	}

	public void IssueTicket(SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> claims, Guid partitionId, out string base64Encodedticket, out byte[] plainTicket, byte[] secureKey)
	{
		base64Encodedticket = null;
		plainTicket = new byte[32];
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = null;
		byte[] array4 = null;
		byte[] array5 = null;
		byte[] array6 = null;
		byte[] array7 = null;
		byte[] array8 = null;
		try
		{
			array3 = Helper.GetBinarySerializedValue(claims);
			rngCryptoServiceProvider.GetBytes(plainTicket);
			SecureStoreTicket value = new SecureStoreTicket(identityClaim, claims, plainTicket, partitionId);
			array8 = Helper.GetBinarySerializedValue(value);
			array = new byte[32];
			array2 = new byte[32];
			rngCryptoServiceProvider.GetBytes(array);
			rngCryptoServiceProvider.GetBytes(array2);
			array5 = GetMasterKeyHash(secureKey, array);
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(array5, array, 1);
			array6 = rfc2898DeriveBytes.GetBytes(32);
			Rfc2898DeriveBytes rfc2898DeriveBytes2 = new Rfc2898DeriveBytes(array, array, 1);
			array7 = rfc2898DeriveBytes2.GetBytes(16);
			rfc2898DeriveBytes2.Reset();
			rfc2898DeriveBytes.Reset();
			SecureStringHelper.ClearBytes(array5);
			array5 = null;
			using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream();
			aesCryptoServiceProvider.Key = array6;
			aesCryptoServiceProvider.BlockSize = 128;
			aesCryptoServiceProvider.IV = array7;
			aesCryptoServiceProvider.Mode = CipherMode.CBC;
			using ICryptoTransform transform = aesCryptoServiceProvider.CreateEncryptor();
			using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(array2, 0, array2.Length);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.Write(array8, 0, array8.Length);
			cryptoStream.FlushFinalBlock();
			array4 = new byte[memoryStream.Length + array.Length];
			Array.Copy(array, array4, array.Length);
			Array.Copy(memoryStream.ToArray(), 0L, array4, array.Length, memoryStream.Length);
			base64Encodedticket = Convert.ToBase64String(array4);
		}
		catch (CryptographicException ex)
		{
			ULS.SendTraceTag(1681155944u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Issue Ticket Failed:" + ex.ToString());
			throw;
		}
		finally
		{
			if (array8 != null)
			{
				SecureStringHelper.ClearBytes(array8);
			}
			if (array3 != null)
			{
				SecureStringHelper.ClearBytes(array3);
			}
			if (array != null)
			{
				SecureStringHelper.ClearBytes(array);
			}
			if (array2 != null)
			{
				SecureStringHelper.ClearBytes(array2);
			}
			if (array5 != null)
			{
				SecureStringHelper.ClearBytes(array5);
			}
			if (array6 != null)
			{
				SecureStringHelper.ClearBytes(array6);
			}
			if (array7 != null)
			{
				SecureStringHelper.ClearBytes(array7);
			}
			if (array4 != null)
			{
				SecureStringHelper.ClearBytes(array4);
			}
		}
	}

	public bool DecryptTicket(string base64Encodedticket, out Guid? ticketParitionId, out byte[] plainTicket, out SecureStoreServiceClaim identityClaim, out IList<SecureStoreServiceClaim> claims, byte[] secureKey)
	{
		ticketParitionId = null;
		plainTicket = null;
		if (string.IsNullOrEmpty(base64Encodedticket))
		{
			throw new ArgumentException();
		}
		byte[] array;
		try
		{
			array = Convert.FromBase64String(base64Encodedticket);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1681155945u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "DecryptTicket - FromBase64String failed. " + ex.ToString());
			string message = Resources.ResourceManager.GetString("Sss_InvalidTicket");
			throw new SecureStoreServiceException(message).GetFaultException();
		}
		if (array == null || array.Length < 32)
		{
			throw new ArgumentException();
		}
		byte[] array2 = null;
		byte[] array3 = null;
		byte[] array4 = null;
		byte[] array5 = null;
		claims = null;
		identityClaim = null;
		try
		{
			array2 = new byte[32];
			Array.Copy(array, array2, 32);
			array3 = GetMasterKeyHash(secureKey, array2);
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(array3, array2, 1);
			array4 = rfc2898DeriveBytes.GetBytes(32);
			Rfc2898DeriveBytes rfc2898DeriveBytes2 = new Rfc2898DeriveBytes(array2, array2, 1);
			array5 = rfc2898DeriveBytes2.GetBytes(16);
			rfc2898DeriveBytes2.Reset();
			rfc2898DeriveBytes.Reset();
			SecureStringHelper.ClearBytes(array3);
			array3 = null;
			byte[] array6 = new byte[32];
			byte[] array7 = new byte[array.Length - 32];
			using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			MemoryStream stream = new MemoryStream(array, 32, array.Length - 32);
			aesCryptoServiceProvider.Key = array4;
			aesCryptoServiceProvider.BlockSize = 128;
			aesCryptoServiceProvider.IV = array5;
			aesCryptoServiceProvider.Mode = CipherMode.CBC;
			using ICryptoTransform transform = aesCryptoServiceProvider.CreateDecryptor();
			using CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
			int num = cryptoStream.Read(array7, 0, array7.Length);
			if (num < 64)
			{
				ULS.SendTraceTag(1681155946u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Ticket decryption Failed: decrypted ticket length is less than the 2 * salt length. len =" + num);
				string message2 = Resources.ResourceManager.GetString("Sss_InvalidTicket");
				throw new SecureStoreServiceException(message2).GetFaultException();
			}
			Array.Copy(array7, 32, array6, 0, 32);
			if (!ValidateSalt(array2, array6))
			{
				return false;
			}
			byte[] array8 = new byte[num - 64];
			Array.Copy(array7, 64, array8, 0, array8.Length);
			SecureStoreTicket secureStoreTicket = Helper.DeserializeBinaryIntoObject<SecureStoreTicket>(array8, useDefaultIfNull: false);
			plainTicket = secureStoreTicket.Ticket;
			ticketParitionId = secureStoreTicket.PartitionId;
			claims = secureStoreTicket.Claims;
			identityClaim = secureStoreTicket.IdentityClaim;
		}
		catch (CryptographicException ex2)
		{
			ULS.SendTraceTag(1681155947u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Decrypt Ticket Failed:" + ex2.ToString());
			string message3 = Resources.ResourceManager.GetString("Sss_InvalidTicket");
			throw new SecureStoreServiceException(message3).GetFaultException();
		}
		catch (SerializationException ex3)
		{
			ULS.SendTraceTag(1681155948u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unable to deserialize the ticket :" + ex3.ToString());
			string message4 = Resources.ResourceManager.GetString("Sss_InvalidTicket");
			throw new SecureStoreServiceException(message4).GetFaultException();
		}
		finally
		{
			if (array2 != null)
			{
				SecureStringHelper.ClearBytes(array2);
			}
			if (array3 != null)
			{
				SecureStringHelper.ClearBytes(array3);
			}
			if (array4 != null)
			{
				SecureStringHelper.ClearBytes(array4);
			}
			if (array5 != null)
			{
				SecureStringHelper.ClearBytes(array5);
			}
		}
		return true;
	}

	public byte[] Reencrypt(byte[] crypt, byte[] oldSecureKey, byte[] newSecureKey)
	{
		byte[] extractedDbCredentialData = null;
		SecureStoreDbCredentialByteOrderMarker.Instance.DecodeData(crypt, out extractedDbCredentialData, out var credentialType);
		byte[] array = null;
		try
		{
			if (credentialType == SecureStoreDbCredentialType.SecureStoreDbCertificateCredential)
			{
				array = ReencryptDbCertificateCredentials(extractedDbCredentialData, oldSecureKey, newSecureKey);
			}
		}
		catch (SerializationException)
		{
			credentialType = SecureStoreDbCredentialType.SecureStoreDbCredential;
		}
		if (array == null)
		{
			array = ReencryptDbCredentials(crypt, oldSecureKey, newSecureKey);
		}
		return SecureStoreDbCredentialByteOrderMarker.Instance.EncodeData(array, credentialType);
	}

	public byte[] GetHash256(string plainText)
	{
		using HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA256");
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(plainText);
		return hashAlgorithm.ComputeHash(bytes);
	}

	private byte[] EncryptInternal(byte[] data, byte[] secureKey)
	{
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = null;
		byte[] array4 = null;
		byte[] array5 = null;
		byte[] array6 = null;
		try
		{
			array2 = new byte[32];
			array3 = new byte[32];
			rngCryptoServiceProvider.GetBytes(array2);
			rngCryptoServiceProvider.GetBytes(array3);
			array4 = GetMasterKeyHash(secureKey, array2);
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(array4, array2, 1);
			array5 = rfc2898DeriveBytes.GetBytes(32);
			Rfc2898DeriveBytes rfc2898DeriveBytes2 = new Rfc2898DeriveBytes(array2, array2, 1);
			array6 = rfc2898DeriveBytes2.GetBytes(16);
			rfc2898DeriveBytes2.Reset();
			rfc2898DeriveBytes.Reset();
			SecureStringHelper.ClearBytes(array4);
			array4 = null;
			using AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider();
			MemoryStream memoryStream = new MemoryStream();
			aesCryptoServiceProvider.Key = array5;
			aesCryptoServiceProvider.BlockSize = 128;
			aesCryptoServiceProvider.IV = array6;
			aesCryptoServiceProvider.Mode = CipherMode.CBC;
			using ICryptoTransform transform = aesCryptoServiceProvider.CreateEncryptor();
			using CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
			cryptoStream.Write(array3, 0, array3.Length);
			cryptoStream.Write(array2, 0, array2.Length);
			cryptoStream.Write(data, 0, data.Length);
			cryptoStream.FlushFinalBlock();
			array = new byte[memoryStream.Length + array2.Length];
			Array.Copy(array2, array, array2.Length);
			Array.Copy(memoryStream.ToArray(), 0L, array, array2.Length, memoryStream.Length);
			return array;
		}
		catch (CryptographicException ex)
		{
			ULS.SendTraceTag(1681155950u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Encrypt Failed:" + ex.ToString());
			throw;
		}
		finally
		{
			if (array2 != null)
			{
				SecureStringHelper.ClearBytes(array2);
			}
			if (array3 != null)
			{
				SecureStringHelper.ClearBytes(array3);
			}
			if (array4 != null)
			{
				SecureStringHelper.ClearBytes(array4);
			}
			if (array5 != null)
			{
				SecureStringHelper.ClearBytes(array5);
			}
			if (array6 != null)
			{
				SecureStringHelper.ClearBytes(array6);
			}
		}
	}

	private bool DecryptInternal(byte[] crypt, byte[] secureKey, out byte[] decryptedData)
	{
		if (crypt.Length < 32)
		{
			ULS.SendTraceTag(1681155951u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Decryption Failed: encrypted blob length is less than the salt length. crypt.Length=" + crypt.Length);
			string message = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
			throw new SecureStoreServiceException(message).GetFaultException();
		}
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = null;
		byte[] array4 = null;
		byte[] array5 = null;
		decryptedData = null;
		bool flag = false;
		try
		{
			array2 = new byte[32];
			Array.Copy(crypt, array2, 32);
			array3 = GetMasterKeyHash(secureKey, array2);
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(array3, array2, 1);
			array4 = rfc2898DeriveBytes.GetBytes(32);
			Rfc2898DeriveBytes rfc2898DeriveBytes2 = new Rfc2898DeriveBytes(array2, array2, 1);
			array5 = rfc2898DeriveBytes2.GetBytes(16);
			rfc2898DeriveBytes2.Reset();
			rfc2898DeriveBytes.Reset();
			SecureStringHelper.ClearBytes(array3);
			array3 = null;
			byte[] array6 = new byte[32];
			byte[] array7 = new byte[crypt.Length - 32];
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				MemoryStream stream = new MemoryStream(crypt, 32, crypt.Length - 32);
				aesCryptoServiceProvider.Key = array4;
				aesCryptoServiceProvider.BlockSize = 128;
				aesCryptoServiceProvider.IV = array5;
				aesCryptoServiceProvider.Mode = CipherMode.CBC;
				using ICryptoTransform transform = aesCryptoServiceProvider.CreateDecryptor();
				using CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read);
				int num = cryptoStream.Read(array7, 0, array7.Length);
				if (num < 64)
				{
					ULS.SendTraceTag(1681155952u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Decryption Failed: decrypted blob length is less than the 2 * salt length. len =" + num);
					string message2 = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
					throw new SecureStoreServiceException(message2).GetFaultException();
				}
				Array.Copy(array7, 32, array6, 0, 32);
				decryptedData = new byte[num - 64];
				Array.Copy(array7, 64, decryptedData, 0, decryptedData.Length);
			}
			if (ValidateSalt(array2, array6))
			{
				flag = true;
			}
		}
		catch (CryptographicException ex)
		{
			ULS.SendTraceTag(1681155953u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Decrypt Failed:" + ex.ToString());
			return false;
		}
		finally
		{
			if (array3 != null)
			{
				SecureStringHelper.ClearBytes(array3);
			}
			if (array != null)
			{
				SecureStringHelper.ClearBytes(array);
			}
			if (array2 != null)
			{
				SecureStringHelper.ClearBytes(array2);
			}
			if (array4 != null)
			{
				SecureStringHelper.ClearBytes(array4);
			}
			if (array5 != null)
			{
				SecureStringHelper.ClearBytes(array5);
			}
			if (!flag && decryptedData != null)
			{
				SecureStringHelper.ClearBytes(decryptedData);
				decryptedData = null;
			}
		}
		return flag;
	}

	private byte[] GetMasterKeyHash(byte[] secureKey, byte[] salt)
	{
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = new byte[32];
		try
		{
			using HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA256");
			array = CryptoHelper.DecryptUsingDpApi(secureKey);
			array2 = new byte[32 + array.Length];
			Array.Copy(array, array2, array.Length);
			Array.Copy(salt, 0, array2, array.Length, salt.Length);
			return hashAlgorithm.ComputeHash(array2);
		}
		finally
		{
			SecureStringHelper.ClearBytes(array);
			SecureStringHelper.ClearBytes(array2);
		}
	}

	private bool ValidateSalt(byte[] salt, byte[] encryptedSalt)
	{
		if (salt == null || encryptedSalt == null || salt.Length != 32 || encryptedSalt.Length != 32)
		{
			ULS.SendTraceTag(1681155954u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Decryption Failed: Salt verification failed");
			return false;
		}
		for (int i = 0; i < 32; i++)
		{
			if (salt[i] != encryptedSalt[i])
			{
				ULS.SendTraceTag(1681155955u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Decryption Failed: Salt verification failed");
				return false;
			}
		}
		return true;
	}

	private bool DecryptDbCredentials(byte[] crypt, out IList<SecureStoreServiceClaim> claims, out SerializableSecureStoreCredentialCollection credentials, byte[] secureKey)
	{
		claims = null;
		credentials = null;
		if (DecryptInternal(crypt, secureKey, out var decryptedData) && decryptedData != null)
		{
			SecureStoreDbCredentials secureStoreDbCredentials = null;
			try
			{
				secureStoreDbCredentials = Helper.DeserializeBinaryIntoObject<SecureStoreDbCredentials>(decryptedData, useDefaultIfNull: false);
			}
			finally
			{
				SecureStringHelper.ClearBytes(decryptedData);
			}
			credentials = secureStoreDbCredentials.Credentials;
			claims = secureStoreDbCredentials.Claims;
			return true;
		}
		return false;
	}

	private bool DecryptDbCertificateCredentials(byte[] crypt, byte[] secureKey, out IList<SecureStoreServiceClaim> claims, out SerializableSecureStoreCredentialCollection credentials)
	{
		claims = null;
		credentials = null;
		SecureStoreDbCertificateCredential secureStoreDbCertificateCredential = Helper.DeserializeBinaryIntoObject<SecureStoreDbCertificateCredential>(crypt, useDefaultIfNull: true);
		bool flag = DecryptDbCredentials(secureStoreDbCertificateCredential.EncryptedCredentials, out claims, out credentials, secureKey);
		if (flag && secureStoreDbCertificateCredential.CertificateCredentials != null && secureStoreDbCertificateCredential.CertificateCredentials.Count > 0)
		{
			credentials.InflateCertificateCredentials(secureStoreDbCertificateCredential.CertificateCredentials);
		}
		return flag;
	}

	private byte[] EncryptDbCredentials(IList<SecureStoreServiceClaim> claims, SerializableSecureStoreCredentialCollection credentials, byte[] secureKey)
	{
		byte[] array = null;
		byte[] array2 = null;
		SecureStoreDbCredentials value = new SecureStoreDbCredentials(claims, credentials);
		array2 = Helper.GetBinarySerializedValue(value);
		try
		{
			return EncryptInternal(array2, secureKey);
		}
		finally
		{
			if (array2 != null)
			{
				SecureStringHelper.ClearBytes(array2);
			}
		}
	}

	private byte[] EncryptDbCertificateCredentials(IList<SecureStoreServiceClaim> claims, SerializableSecureStoreCredentialCollection credentials, byte[] secureKey)
	{
		byte[] result = null;
		SerializableSecureStoreCredentialCollection serializableSecureStoreCredentialCollection = credentials.CopyDeep();
		SerializableSecureStoreCredentialCollection removedCertificateCredentials = null;
		serializableSecureStoreCredentialCollection.DeflateCertificateCredentials(out removedCertificateCredentials);
		if (removedCertificateCredentials.Count > 0)
		{
			byte[] encryptedData = EncryptDbCredentials(claims, serializableSecureStoreCredentialCollection, secureKey);
			SecureStoreDbCertificateCredential value = new SecureStoreDbCertificateCredential(encryptedData, removedCertificateCredentials);
			byte[] array = null;
			try
			{
				array = Helper.GetBinarySerializedValue(value);
				result = SecureStoreDbCredentialByteOrderMarker.Instance.EncodeData(array, SecureStoreDbCredentialType.SecureStoreDbCertificateCredential);
			}
			finally
			{
				if (array != null)
				{
					SecureStringHelper.ClearBytes(array);
					array = null;
				}
			}
		}
		return result;
	}

	private byte[] ReencryptDbCertificateCredentials(byte[] crypt, byte[] oldSecureKey, byte[] newSecureKey)
	{
		SecureStoreDbCertificateCredential secureStoreDbCertificateCredential = Helper.DeserializeBinaryIntoObject<SecureStoreDbCertificateCredential>(crypt, useDefaultIfNull: true);
		byte[] encryptedData = ReencryptDbCredentials(secureStoreDbCertificateCredential.EncryptedCredentials, oldSecureKey, newSecureKey);
		SecureStoreDbCertificateCredential value = new SecureStoreDbCertificateCredential(encryptedData, secureStoreDbCertificateCredential.CertificateCredentials);
		return Helper.GetBinarySerializedValue(value);
	}

	private byte[] ReencryptDbCredentials(byte[] crypt, byte[] oldSecureKey, byte[] newSecureKey)
	{
		byte[] array = null;
		if (!DecryptInternal(crypt, oldSecureKey, out var decryptedData) || decryptedData == null)
		{
			ULS.SendTraceTag(1681155949u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Reencrypt Failed: decrypted data is null.");
			string message = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
			throw new SecureStoreServiceException(message);
		}
		try
		{
			return EncryptInternal(decryptedData, newSecureKey);
		}
		finally
		{
			SecureStringHelper.ClearBytes(decryptedData);
		}
	}
}
