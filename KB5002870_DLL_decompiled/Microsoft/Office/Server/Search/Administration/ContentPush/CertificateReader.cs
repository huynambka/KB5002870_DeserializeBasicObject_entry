using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;

namespace Microsoft.Office.Server.Search.Administration.ContentPush;

internal class CertificateReader
{
	private readonly IKeyStoreFactory keyStoreFactory;

	internal CertificateReader(IKeyStoreFactory keyStoreFactory)
	{
		this.keyStoreFactory = keyStoreFactory;
	}

	internal IEnumerable<byte[]> ExportCertificates(string farmLabel, Guid tenant)
	{
		List<ICertificateWrapper> source = GetCertificatesForTenant(farmLabel, tenant).ToList();
		if (!source.Any())
		{
			source = GetCertificatesForFarm(farmLabel).ToList();
		}
		return source.Select((ICertificateWrapper x) => x.Export(X509ContentType.Cert, null));
	}

	internal IList<X509Certificate2> GetRawCertificatesForFarm(string farmLabel)
	{
		return (from cert in GetCertificatesForFarm(farmLabel)
			select cert.Certificate).ToList();
	}

	private IEnumerable<ICertificateWrapper> GetCertificatesForFarm(string farmLabel)
	{
		return GetCertificatesForTenant(farmLabel, Guid.Empty);
	}

	private IEnumerable<ICertificateWrapper> GetCertificatesForTenant(string farmLabel, Guid tenant)
	{
		string wantedSubject = CertificateNaming.GenerateSubject(tenant, farmLabel);
		IKeyStoreWrapper keyStoreWrapper = keyStoreFactory.Create();
		keyStoreWrapper.Open(OpenFlags.ReadOnly);
		try
		{
			return keyStoreWrapper.Certificates.Where((ICertificateWrapper cert) => CertificateNaming.IsOurCertificate(cert) && CertificateNaming.SubjectsEquals(wantedSubject, cert.Subject));
		}
		finally
		{
			keyStoreWrapper.Close();
		}
	}
}
