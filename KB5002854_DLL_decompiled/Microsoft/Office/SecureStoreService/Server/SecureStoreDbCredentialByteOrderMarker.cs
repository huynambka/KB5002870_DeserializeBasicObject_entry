using System;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreDbCredentialByteOrderMarker
{
	private static SecureStoreDbCredentialByteOrderMarker instance = new SecureStoreDbCredentialByteOrderMarker();

	internal static SecureStoreDbCredentialByteOrderMarker Instance => instance;

	internal void DecodeData(byte[] dbCredentialData, out byte[] extractedDbCredentialData, out SecureStoreDbCredentialType credentialType)
	{
		extractedDbCredentialData = null;
		credentialType = SecureStoreDbCredentialType.SecureStoreDbCredential;
		if (Helper.EqualsByteArray(dbCredentialData, SecureStoreDbCertificateCredential.StartByteOrderMark, SecureStoreDbCertificateCredential.StartByteOrderMark.Length))
		{
			credentialType = SecureStoreDbCredentialType.SecureStoreDbCertificateCredential;
			extractedDbCredentialData = TrimStartBytes(dbCredentialData, SecureStoreDbCertificateCredential.StartByteOrderMark.Length);
		}
		else
		{
			extractedDbCredentialData = dbCredentialData;
			credentialType = SecureStoreDbCredentialType.SecureStoreDbCredential;
		}
	}

	internal byte[] EncodeData(byte[] dbCredentialData, SecureStoreDbCredentialType credentialType)
	{
		if (credentialType == SecureStoreDbCredentialType.SecureStoreDbCertificateCredential)
		{
			return PrependBytes(SecureStoreDbCertificateCredential.StartByteOrderMark, dbCredentialData);
		}
		return dbCredentialData;
	}

	private byte[] PrependBytes(byte[] prefix, byte[] data)
	{
		byte[] array = null;
		if (prefix == null || prefix.Length == 0)
		{
			return data;
		}
		array = new byte[data.Length + prefix.Length];
		Array.Copy(prefix, array, prefix.Length);
		Array.Copy(data, 0, array, prefix.Length, data.Length);
		return array;
	}

	private byte[] TrimStartBytes(byte[] sourceArray, int trimCount)
	{
		int num = sourceArray.Length - trimCount;
		byte[] array = new byte[num];
		Array.Copy(sourceArray, trimCount, array, 0, num);
		return array;
	}

	private SecureStoreDbCredentialByteOrderMarker()
	{
	}
}
