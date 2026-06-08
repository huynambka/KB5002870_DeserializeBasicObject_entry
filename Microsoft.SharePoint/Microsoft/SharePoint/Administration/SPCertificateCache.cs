using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000793 RID: 1939
	internal static class SPCertificateCache
	{
		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x06004B7A RID: 19322 RVA: 0x0024C13E File Offset: 0x0024A33E
		public static X509Certificate2 ResourceProviderCertificate
		{
			get
			{
				return SPCertificateCache.GetCertificate("{6897539B-76F4-4CA8-B1C2-86FC8D36EE37}", SPCertificateThumbprints.Local.ResourceProviderThumbprint);
			}
		}

		// Token: 0x06004B7B RID: 19323 RVA: 0x0024C154 File Offset: 0x0024A354
		private static X509Certificate2 GetCertificate(string certificateCacheKey, string certificateThumbprint)
		{
			X509Certificate2 x509Certificate = null;
			ULS.SendTraceTag(18748698U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current ResourceProvider certificate thumbprint is " + certificateThumbprint);
			string text = null;
			X509Certificate2 x509Certificate2 = null;
			KeyValuePair<string, X509Certificate2> keyValuePair;
			if (SPCertificateCache.certificates.TryGetValue(certificateCacheKey, out keyValuePair) && !string.IsNullOrEmpty(keyValuePair.Key))
			{
				text = keyValuePair.Key;
				x509Certificate2 = keyValuePair.Value;
			}
			ULS.SendTraceTag(18748699U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cached ResourceProvider thumbprint is " + text);
			if (string.Equals(text, certificateThumbprint, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18748700U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate thumbprint is the same, retrieving the already-cached certificate");
				x509Certificate = x509Certificate2;
			}
			else
			{
				ULS.SendTraceTag(18748701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate thumbprint changed, retrieving the new certificate");
				using (SecurityContext.RevertToSelf())
				{
					x509Certificate = CertificateManager.GetCertificate(StoreName.My.ToString(), StoreLocation.LocalMachine, X509FindType.FindByThumbprint, certificateThumbprint);
				}
				ULS.SendTraceTag(18748702U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate " + ((x509Certificate != null) ? "retrieved successfully." : "could not be retrieved."));
				SPCertificateCache.certificates[certificateCacheKey] = new KeyValuePair<string, X509Certificate2>(certificateThumbprint, x509Certificate);
			}
			ULS.SendTraceTag(18748703U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate: " + ((x509Certificate != null) ? "returning valid certificate." : "returning null certificate."));
			return x509Certificate;
		}

		// Token: 0x04002EA9 RID: 11945
		private static Dictionary<string, KeyValuePair<string, X509Certificate2>> certificates = new Dictionary<string, KeyValuePair<string, X509Certificate2>>();
	}
}
