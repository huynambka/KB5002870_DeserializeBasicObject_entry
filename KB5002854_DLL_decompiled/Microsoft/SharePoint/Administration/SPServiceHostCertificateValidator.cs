using System;
using System.Collections.Concurrent;
using System.IdentityModel.Selectors;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPServiceHostCertificateValidator : X509CertificateValidator
{
	private static readonly SPServiceHostCertificateValidator s_DefaultCertificateValidator = new SPServiceHostCertificateValidator();

	private SPCertificateValidator m_CertificateValidator;

	private ConcurrentDictionary<string, long> m_ValidThumbprints;

	public static SPServiceHostCertificateValidator Default => s_DefaultCertificateValidator;

	private SPServiceHostCertificateValidator()
	{
		m_CertificateValidator = SPCertificateValidator.Default;
		m_ValidThumbprints = new ConcurrentDictionary<string, long>();
	}

	public override void Validate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		long value = 0L;
		if (!m_ValidThumbprints.TryGetValue(certificate.Thumbprint, out value) || value <= DateTime.UtcNow.Ticks)
		{
			m_CertificateValidator.Validate(certificate);
			SPIisWebServiceSettings sPIisWebServiceSettings = SPIisWebServiceSettings.Default;
			DateTime dateTime = DateTime.UtcNow.Add(sPIisWebServiceSettings.CertificateValidatorCacheEntryLifetime);
			m_ValidThumbprints[certificate.Thumbprint] = dateTime.Ticks;
		}
	}
}
