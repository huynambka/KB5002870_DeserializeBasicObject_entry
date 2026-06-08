using System;
using System.Globalization;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPSecurityTokenServiceCertificate : SPAutoSerializingObject
{
	[Persisted]
	private string m_DefaultCertificateStoreName;

	[Persisted]
	private string m_DefaultCertificateSubjectName;

	[Persisted]
	private string m_CertificateStoreName;

	[Persisted]
	private string m_CertificateThumbprint;

	[Persisted]
	private bool m_ManageCertificate;

	[Persisted]
	private bool m_IsInitialized;

	[Persisted]
	private SPEncryptedString m_ManagedCertificateBlob;

	[Persisted]
	private string m_ManagedCertificateThumbprint;

	private object m_CachedCertificateLock = new object();

	private X509Certificate2 m_CachedCertificate;

	public string DefaultCertificateStoreName => m_DefaultCertificateStoreName;

	public string DefaultCertificateSubjectName => m_DefaultCertificateSubjectName;

	public bool ManageCertificate
	{
		get
		{
			return m_ManageCertificate;
		}
		set
		{
			m_ManageCertificate = value;
		}
	}

	public string CertificateStoreName
	{
		get
		{
			string text = m_CertificateStoreName;
			if (string.IsNullOrEmpty(text))
			{
				text = DefaultCertificateStoreName;
			}
			return text;
		}
	}

	public string CertificateThumbprint => m_CertificateThumbprint;

	public X509Certificate2 Certificate
	{
		get
		{
			if (!IsInitialized)
			{
				ULS.SendTraceTag(7976199u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate.Certificate: The certificate isn't initialized. Returning null.");
				return null;
			}
			if (m_CachedCertificate == null)
			{
				lock (m_CachedCertificateLock)
				{
					if (m_CachedCertificate == null)
					{
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								string certificateThumbprint = CertificateThumbprint;
								m_CachedCertificate = CertificateManager.GetCertificate(CertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, certificateThumbprint);
							}
						}
						catch
						{
							throw;
						}
					}
				}
			}
			return m_CachedCertificate;
		}
	}

	public bool IsInitialized => m_IsInitialized;

	public SPSecurityTokenServiceCertificate()
	{
	}

	public SPSecurityTokenServiceCertificate(string defaultCertificateStoreName, string defaultCertificateSubjectName)
	{
		m_DefaultCertificateStoreName = defaultCertificateStoreName;
		m_DefaultCertificateSubjectName = defaultCertificateSubjectName;
		m_CertificateStoreName = defaultCertificateStoreName;
		m_IsInitialized = false;
	}

	internal void Provision(SPSecurityTokenServiceApplication serviceApplication)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (null == m_ManagedCertificateBlob)
		{
			SPCertificateAuthority localOrThrow = SPCertificateAuthority.LocalOrThrow;
			X509Certificate2 certificate = localOrThrow.Issue(DefaultCertificateSubjectName);
			try
			{
				ImportCertificate(serviceApplication, certificate);
			}
			finally
			{
				CertificateManager.ReleaseCertificate(certificate);
			}
		}
	}

	internal void ProvisionLocal()
	{
		using (new SPMonitoredScope("SPSecurityTokenServiceApplication.ProvisionLocal()", TraceSeverity.Medium))
		{
			if (null == m_ManagedCertificateBlob)
			{
				throw new InvalidOperationException();
			}
			if (CertificateManager.CertificateExists(DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, m_ManagedCertificateThumbprint))
			{
				return;
			}
			CryptoKeySecurity cryptoKeySecurity = new CryptoKeySecurity();
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), CryptoKeyRights.FullControl, AccessControlType.Allow));
			int num = 5;
			for (int i = 1; i <= num; i++)
			{
				try
				{
					cryptoKeySecurity.AddAccessRule(new CryptoKeyAccessRule(new NTAccount("IIS APPPOOL\\SecurityTokenServiceApplicationPool"), CryptoKeyRights.GenericRead | CryptoKeyRights.ReadData, AccessControlType.Allow));
				}
				catch (Exception ex)
				{
					if (i == num)
					{
						throw;
					}
					ULS.SendTraceTag(4289886u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Monitorable, "SPSecurityTokenServiceApplication.ProvisionLocal failed.  This is expected if the IIS admin process isn't done creating {0}.  Retrying.  {1}.", "IIS APPPOOL\\SecurityTokenServiceApplicationPool", ex.ToString());
					Thread.Sleep(1000);
					continue;
				}
				break;
			}
			SPCertificateAuthority.ProvisionCertificate(DefaultCertificateStoreName, StoreLocation.LocalMachine, m_ManagedCertificateBlob.GetSecureStringValue(), cryptoKeySecurity);
		}
	}

	private void ClearCertificateProperties()
	{
		if (!m_IsInitialized)
		{
			ULS.SendTraceTag(7976193u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized"));
		}
		ULS.SendTraceTag(7976194u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Clearing up all certificate's persisted properties. Thumbprint: '{0}'. StoreName: '{1}'.", m_CertificateThumbprint, m_CertificateStoreName);
		m_ManageCertificate = false;
		m_CertificateThumbprint = null;
		m_CertificateStoreName = m_DefaultCertificateStoreName;
		m_ManagedCertificateBlob = null;
		m_CachedCertificate = null;
		m_ManagedCertificateThumbprint = null;
		m_IsInitialized = false;
	}

	internal void UnprovisionCertificates()
	{
		if (!m_IsInitialized)
		{
			ULS.SendTraceTag(1381272u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized"));
		}
		ULS.SendTraceTag(7976195u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Revoking current managed certificate. Thumbprint: '{0}'. StoreName: '{1}'.", m_CertificateThumbprint, m_CertificateStoreName);
		if (!string.IsNullOrEmpty(m_ManagedCertificateThumbprint))
		{
			SPCertificateAuthority.UnprovisionCertificates(DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, m_ManagedCertificateThumbprint);
		}
		SPCertificateAuthority.UnprovisionCertificates(DefaultCertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindBySubjectDistinguishedName, DefaultCertificateSubjectName);
		ClearCertificateProperties();
	}

	internal void RevokeCertificate()
	{
		if (!m_IsInitialized)
		{
			ULS.SendTraceTag(7976196u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPSecurityTokenServiceCertificate: Certificate to revoke isn't initialized.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "CertificateIsNotInitialized"));
		}
		ULS.SendTraceTag(7976197u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Revoking current certificate. Thumbprint: '{0}'. StoreName: '{1}'. IsManaged: '{2}'.", m_CertificateThumbprint, m_CertificateStoreName, m_ManageCertificate);
		if (ManageCertificate)
		{
			UnprovisionCertificates();
		}
		else
		{
			ClearCertificateProperties();
		}
		ULS.SendTraceTag(7976198u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPSecurityTokenServiceCertificate: Finished revoking certificate.");
	}

	public void SetCertificateReference(string storeName, string thumbprint)
	{
		if (string.IsNullOrEmpty("storeName"))
		{
			throw new ArgumentNullException("storeName");
		}
		if (string.IsNullOrEmpty("thumbprint"))
		{
			throw new ArgumentNullException("thumbprint");
		}
		string certificateThumbprint = HexStringConverter.FromByteArray(HexStringConverter.ToByteArray(thumbprint));
		m_ManageCertificate = false;
		lock (m_CachedCertificateLock)
		{
			m_CertificateStoreName = storeName;
			m_CertificateThumbprint = certificateThumbprint;
			m_CachedCertificate = null;
		}
		m_IsInitialized = true;
	}

	public void ImportCertificate(SPPersistedObject owner, X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!certificate.HasPrivateKey)
		{
			throw new InvalidOperationException(SPResource.GetString("Cert_CertificatePrivateKeyRequired"));
		}
		SecureString value = SPCertificateAuthority.ExportCertificateToSecureString(certificate);
		m_ManagedCertificateBlob = new SPEncryptedString(null, owner);
		m_ManagedCertificateBlob.UpdateSecureStringValue(value);
		m_ManagedCertificateThumbprint = certificate.Thumbprint;
		m_ManageCertificate = true;
		lock (m_CachedCertificateLock)
		{
			m_CertificateStoreName = DefaultCertificateStoreName;
			m_CertificateThumbprint = certificate.Thumbprint;
			m_CachedCertificate = null;
		}
		m_IsInitialized = true;
	}

	internal bool Matches(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (!IsInitialized)
		{
			return false;
		}
		return string.Equals(CertificateThumbprint, certificate.Thumbprint, StringComparison.OrdinalIgnoreCase);
	}

	internal bool Matches(string storeName, string thumbprint)
	{
		if (string.IsNullOrWhiteSpace(storeName))
		{
			throw new ArgumentNullException("storeName");
		}
		if (string.IsNullOrWhiteSpace(thumbprint))
		{
			throw new ArgumentNullException("thumbprint");
		}
		if (!IsInitialized)
		{
			return false;
		}
		if (CertificateStoreName.Equals(storeName, StringComparison.OrdinalIgnoreCase))
		{
			return CertificateThumbprint.Equals(thumbprint, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
