using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Client.Search.ContentPush;

namespace Microsoft.Office.Server.Search.ContentPush;

public class SearchContentServiceClientInfo
{
	private static IDictionary<string, object> DefaultServiceProperties = new Dictionary<string, object>();

	private static TimeSpan DefaultValidity = TimeSpan.FromHours(6.0);

	public string AuthenticationRealm { get; set; }

	public string TenantId { get; set; }

	public string EndpointAddress { get; set; }

	public IEnumerable<X509Certificate2> ValidContentEncryptionCertificates { get; private set; }

	public IDictionary<string, object> ServiceProperties { get; private set; }

	public DateTime ValidUntil { get; set; }

	public SearchContentServiceClientInfo()
	{
	}

	public SearchContentServiceClientInfo(PushTenantServiceInfo csomResult)
	{
		if (csomResult == null)
		{
			throw new ArgumentNullException("csomResult", "Cannot initialize SearchContentServiceClientInfo object from null object");
		}
		AuthenticationRealm = csomResult.AuthenticationRealm;
		TenantId = csomResult.TenantId;
		EndpointAddress = csomResult.EndpointAddress;
		ServiceProperties = csomResult.ServiceProperties;
		ValidUntil = csomResult.ValidUntil;
		IEnumerable<byte[]> validContentEncryptionCertificates = csomResult.ValidContentEncryptionCertificates;
		if (validContentEncryptionCertificates == null)
		{
			ValidContentEncryptionCertificates = null;
			return;
		}
		List<X509Certificate2> list = new List<X509Certificate2>();
		foreach (byte[] item in validContentEncryptionCertificates)
		{
			X509Certificate2 x509Certificate = new X509Certificate2();
			x509Certificate.Import(item);
			list.Add(x509Certificate);
		}
		ValidContentEncryptionCertificates = list;
	}
}
