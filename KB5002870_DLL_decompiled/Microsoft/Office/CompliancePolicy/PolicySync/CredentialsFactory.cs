using System;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class CredentialsFactory : ICredentialsFactory
{
	public ICredentials GetCredential(TenantContext tenantContext)
	{
		throw new InvalidOperationException("Common-code CredentialsFactory class does not support OAuth.");
	}

	public ICredentials GetCredential(Guid tenantId)
	{
		throw new InvalidOperationException("Common-code CredentialsFactory class does not support OAuth.");
	}

	public X509Certificate2 GetCredential(string certificateSubject)
	{
		ArgumentValidator.ThrowIfNullOrEmpty("certificateSubject", certificateSubject);
		X509Certificate2Collection x509Certificate2Collection = null;
		X509Store x509Store = null;
		X509Certificate2 x509Certificate = null;
		try
		{
			x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
			x509Store.Open(OpenFlags.OpenExistingOnly);
			x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName, certificateSubject, validOnly: false);
			if (x509Certificate2Collection == null || x509Certificate2Collection.Count == 0)
			{
				throw new ArgumentException("The cert " + certificateSubject + " is not found", "certificateSubject");
			}
			return x509Certificate2Collection[0];
		}
		catch (CryptographicException ex)
		{
			throw new SyncAgentTransientException(ex.Message, ex);
		}
		finally
		{
			x509Store?.Close();
		}
	}
}
