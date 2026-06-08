using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPCertificateCache
{
	private static Dictionary<string, KeyValuePair<string, X509Certificate2>> certificates = new Dictionary<string, KeyValuePair<string, X509Certificate2>>();

	public static X509Certificate2 ResourceProviderCertificate => GetCertificate("{6897539B-76F4-4CA8-B1C2-86FC8D36EE37}", SPCertificateThumbprints.Local.ResourceProviderThumbprint);

	private static X509Certificate2 GetCertificate(string certificateCacheKey, string certificateThumbprint)
	{
		X509Certificate2 x509Certificate = null;
		ULS.SendTraceTag(18748698u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Current ResourceProvider certificate thumbprint is " + certificateThumbprint);
		string text = null;
		X509Certificate2 x509Certificate2 = null;
		if (certificates.TryGetValue(certificateCacheKey, out var value) && !string.IsNullOrEmpty(value.Key))
		{
			text = value.Key;
			x509Certificate2 = value.Value;
		}
		ULS.SendTraceTag(18748699u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cached ResourceProvider thumbprint is " + text);
		if (string.Equals(text, certificateThumbprint, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18748700u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate thumbprint is the same, retrieving the already-cached certificate");
			x509Certificate = x509Certificate2;
		}
		else
		{
			ULS.SendTraceTag(18748701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate thumbprint changed, retrieving the new certificate");
			using (SecurityContext.RevertToSelf())
			{
				x509Certificate = CertificateManager.GetCertificate(StoreName.My.ToString(), StoreLocation.LocalMachine, X509FindType.FindByThumbprint, certificateThumbprint);
			}
			ULS.SendTraceTag(18748702u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate " + ((x509Certificate != null) ? "retrieved successfully." : "could not be retrieved."));
			certificates[certificateCacheKey] = new KeyValuePair<string, X509Certificate2>(certificateThumbprint, x509Certificate);
		}
		ULS.SendTraceTag(18748703u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ResourceProvider certificate: " + ((x509Certificate != null) ? "returning valid certificate." : "returning null certificate."));
		return x509Certificate;
	}
}
