using System;
using System.Collections.Concurrent;
using System.IdentityModel.Selectors;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B79 RID: 2937
	internal sealed class SPServiceHostCertificateValidator : X509CertificateValidator
	{
		// Token: 0x17002455 RID: 9301
		// (get) Token: 0x06007CF5 RID: 31989 RVA: 0x00394287 File Offset: 0x00392487
		public static SPServiceHostCertificateValidator Default
		{
			get
			{
				return SPServiceHostCertificateValidator.s_DefaultCertificateValidator;
			}
		}

		// Token: 0x06007CF6 RID: 31990 RVA: 0x0039428E File Offset: 0x0039248E
		private SPServiceHostCertificateValidator()
		{
			this.m_CertificateValidator = SPCertificateValidator.Default;
			this.m_ValidThumbprints = new ConcurrentDictionary<string, long>();
		}

		// Token: 0x06007CF7 RID: 31991 RVA: 0x003942AC File Offset: 0x003924AC
		public override void Validate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			long num = 0L;
			if (this.m_ValidThumbprints.TryGetValue(certificate.Thumbprint, out num) && num > DateTime.UtcNow.Ticks)
			{
				return;
			}
			this.m_CertificateValidator.Validate(certificate);
			SPIisWebServiceSettings @default = SPIisWebServiceSettings.Default;
			DateTime dateTime = DateTime.UtcNow.Add(@default.CertificateValidatorCacheEntryLifetime);
			this.m_ValidThumbprints[certificate.Thumbprint] = dateTime.Ticks;
		}

		// Token: 0x04004652 RID: 18002
		private static readonly SPServiceHostCertificateValidator s_DefaultCertificateValidator = new SPServiceHostCertificateValidator();

		// Token: 0x04004653 RID: 18003
		private SPCertificateValidator m_CertificateValidator;

		// Token: 0x04004654 RID: 18004
		private ConcurrentDictionary<string, long> m_ValidThumbprints;
	}
}
