using System;
using System.Text;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
internal class SecureStoreDbCertificateCredential
{
	private static byte[] CertificateDbCredentialStartByteOrderMark = Encoding.ASCII.GetBytes("__CERT__");

	public byte[] EncryptedCredentials { get; private set; }

	public SerializableSecureStoreCredentialCollection CertificateCredentials { get; private set; }

	internal static byte[] StartByteOrderMark => CertificateDbCredentialStartByteOrderMark;

	public SecureStoreDbCertificateCredential(byte[] encryptedData, SerializableSecureStoreCredentialCollection unencryptedCredentials)
	{
		EncryptedCredentials = encryptedData;
		CertificateCredentials = unencryptedCredentials;
	}
}
