using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AnalysisServices.Streaming;
using Microsoft.Excel.Streaming.OAuth2;

namespace Microsoft.Excel.Streaming.UsageReporting;

public class UsageClientProperties : S2SClientProperties
{
	private const string WacAppId = "67e3df25-268a-4324-a550-0de1c7f97287";

	private const string OnPremRealmId = "ffab2d74-c6ae-4375-819a-8555d49b699a";

	private X509Certificate2 _clientCertificate;

	public override string OnPremRealm => "ffab2d74-c6ae-4375-819a-8555d49b699a";

	public override string ClientId => "67e3df25-268a-4324-a550-0de1c7f97287";

	public override string AcsTokenUrl => string.Empty;

	public override string AcsClientId => string.Empty;

	public override X509Certificate2 ClientCertificate => _clientCertificate;

	internal UsageClientProperties(string certFriendlyName)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::UsageClientProperties Ctor");
		SetAndVerifyCertificate(certFriendlyName);
	}

	private void SetAndVerifyCertificate(string certFriendlyName)
	{
		if (string.IsNullOrWhiteSpace(certFriendlyName))
		{
			throw new InvalidOperationException("S2S Certificate Friendly Name is not set");
		}
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		x509Store.Open(OpenFlags.OpenExistingOnly);
		X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByTimeValid, DateTime.UtcNow, validOnly: true);
		List<X509Certificate2> list = new List<X509Certificate2>();
		X509Certificate2Enumerator enumerator = x509Certificate2Collection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			X509Certificate2 current = enumerator.Current;
			if (current.FriendlyName.Equals(certFriendlyName, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(current);
			}
		}
		if (list.Count < 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Missing certificate {0} (certificate is not installed in Local Computer store, or is revoked)", new object[1] { certFriendlyName }));
		}
		if (list.Count > 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Found more than one valid Certificate with friendly name {0} in Local Computer store", new object[1] { certFriendlyName }));
		}
		if (!list[0].HasPrivateKey)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Certificate {0} has no private key", new object[1] { certFriendlyName }));
		}
		_clientCertificate = list[0];
	}
}
