using System;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPBECWebServiceClientCertificate : SPAutoSerializingObject
{
	[Persisted]
	private SPEncryptedString m_EncryptedCertificateBlob;

	[Persisted]
	private string m_CertificateStoreName;

	[Persisted]
	private string m_CertificateThumbprint;

	private X509Certificate2 m_CachedCertificate;

	private SPBECWebServiceApplicationProxy m_CachedServiceApplicationProxy;

	private object m_CachedCertificateLock = new object();

	public X509Certificate2 Certificate
	{
		get
		{
			if (m_CachedCertificate == null)
			{
				lock (m_CachedCertificateLock)
				{
					if (m_CachedCertificate == null)
					{
						m_CachedCertificate = GetCertificate();
					}
				}
			}
			return m_CachedCertificate;
		}
	}

	public SPBECWebServiceClientCertificate()
	{
	}

	internal SPBECWebServiceClientCertificate(SPBECWebServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		m_CachedServiceApplicationProxy = serviceApplicationProxy;
	}

	public void SetCertificate(X509Certificate2 clientCertificate)
	{
		if (clientCertificate == null)
		{
			throw new ArgumentNullException("clientCertificate");
		}
		SecureString value = SPCertificateAuthority.ExportCertificateToSecureString(clientCertificate);
		m_EncryptedCertificateBlob = new SPEncryptedString(null, m_CachedServiceApplicationProxy);
		m_EncryptedCertificateBlob.UpdateSecureStringValue(value);
		m_CachedServiceApplicationProxy.Update();
	}

	public void SetCertificateReference(string certificateStoreName, string certificateThumbprint)
	{
		if (string.IsNullOrEmpty(certificateStoreName))
		{
			throw new ArgumentNullException("certificateStoreName");
		}
		if (string.IsNullOrEmpty(certificateThumbprint))
		{
			throw new ArgumentNullException("certificateThumbprint");
		}
		string certificateThumbprint2 = HexStringConverter.FromByteArray(HexStringConverter.ToByteArray(certificateThumbprint));
		m_CertificateStoreName = certificateStoreName;
		m_CertificateThumbprint = certificateThumbprint2;
		m_CachedServiceApplicationProxy.Update();
	}

	internal void SetServiceApplicationProxy(SPBECWebServiceApplicationProxy serviceApplicationProxy)
	{
		if (null == serviceApplicationProxy)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		m_CachedServiceApplicationProxy = serviceApplicationProxy;
	}

	private X509Certificate2 GetCertificate()
	{
		X509Certificate2 result = null;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				if (null == m_EncryptedCertificateBlob)
				{
					result = CertificateManager.GetCertificate(m_CertificateStoreName, StoreLocation.LocalMachine, X509FindType.FindByThumbprint, m_CertificateThumbprint);
				}
				else
				{
					SecureString secureStringValue = m_EncryptedCertificateBlob.GetSecureStringValue();
					string s = SPSecureString.ToString(secureStringValue);
					byte[] rawData = Convert.FromBase64String(s);
					result = new X509Certificate2(rawData, (SecureString)null);
				}
			}
		}
		catch
		{
			throw;
		}
		return result;
	}
}
