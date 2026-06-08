using System;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Extensions;

namespace Microsoft.Vroom.Helpers;

internal static class CertificateHelper
{
	private const string DefaultCertThumbPrint = "B815A7D25DAB24CE03228E7CAB341913186EE7E3";

	private const StoreName CertStoreName = StoreName.My;

	private static string m_certThumbPrint;

	internal static X509Certificate2 GetCertificate(string thumbprint, ITracer tracer)
	{
		X509Certificate2 x509Certificate = null;
		x509Certificate = CertificateManager.GetCertificate(StoreName.My.ToString(), StoreLocation.LocalMachine, X509FindType.FindByThumbprint, (object)thumbprint);
		if (x509Certificate == null)
		{
			tracer.Report("Certificate is null").ID(TaggingUtilities.ReserveTag(36282383u));
		}
		else if (x509Certificate.NotAfter < DateTime.Now)
		{
			tracer.Report("Certificate is expired").ID(TaggingUtilities.ReserveTag(36282384u));
			x509Certificate = null;
		}
		else if (x509Certificate.NotBefore > DateTime.Now)
		{
			tracer.Report("Certificate cant be used just yet").ID(TaggingUtilities.ReserveTag(36282385u));
			x509Certificate = null;
		}
		return x509Certificate;
	}

	internal static string GetCertificateThumbPrint(string setting, ITracer tracer)
	{
		if (string.IsNullOrEmpty(m_certThumbPrint))
		{
			m_certThumbPrint = SPFarm.Local.InitializationSettings.GetValue<string>(setting);
			if (string.IsNullOrEmpty(m_certThumbPrint))
			{
				m_certThumbPrint = "B815A7D25DAB24CE03228E7CAB341913186EE7E3";
			}
			tracer.Report($"Find MRU cert by thumbprint {m_certThumbPrint}.").ID(TaggingUtilities.ReserveTag(36282386u));
		}
		return m_certThumbPrint;
	}
}
