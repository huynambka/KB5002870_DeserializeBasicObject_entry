using System;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

internal class X509CertificateFactory : ICertificateFactory
{
	private readonly int maxAge;

	private readonly StoreLocation storeLocation;

	public X509CertificateFactory(int maxAge, StoreLocation storeLocation)
	{
		this.maxAge = maxAge;
		this.storeLocation = storeLocation;
	}

	public ICertificateWrapper Import(byte[] certificate, SecureString certificatePassword)
	{
		X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet;
		x509KeyStorageFlags = ((storeLocation != StoreLocation.LocalMachine) ? (x509KeyStorageFlags | X509KeyStorageFlags.UserKeySet) : (x509KeyStorageFlags | X509KeyStorageFlags.MachineKeySet));
		X509Certificate2 certificate2 = new X509Certificate2(certificate, certificatePassword, x509KeyStorageFlags);
		return new X509Certificate2Wrapper(certificate2);
	}

	public ICertificateWrapper IssueSelfSigned(Guid tenant, string farmLabel)
	{
		CspParameters cspParameters = new CspParameters();
		cspParameters.KeyNumber = 1;
		cspParameters.KeyContainerName = "Content Push Encryption";
		cspParameters.ProviderType = 1;
		CspParameters cspParameters2 = cspParameters;
		if (storeLocation == StoreLocation.LocalMachine)
		{
			cspParameters2.Flags |= CspProviderFlags.UseMachineKeyStore;
		}
		RSACryptoServiceProvider csp = new RSACryptoServiceProvider(2048, cspParameters2);
		DateTime notBefore = DateTime.UtcNow - TimeSpan.FromDays(1.0);
		DateTime notAfter = DateTime.UtcNow + TimeSpan.FromDays(maxAge);
		X500DistinguishedName name = new X500DistinguishedName(CertificateNaming.GenerateSubject(tenant, farmLabel));
		X509Certificate2 certificate = CertificateManager.IssueSelfSignedCertificate(csp, name, notBefore, notAfter, null);
		return new X509Certificate2Wrapper(certificate);
	}
}
