using System;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public interface IClientConfigurationService
{
	X509Certificate2 ClientCertificate { get; }

	bool UseClientCertificateForAuthentication { get; }

	int WebRequestTimeout { get; }

	int FrontEndUriCacheTimeout { get; }

	int DocRecordsCacheTimeout { get; }

	int DocRecordsCacheLimitInBufferSize { get; }

	Uri GetDiscoveryServiceEndpoint(object clientContext);

	Guid GetTenantId(object clientContext);

	string GetApplicationId();
}
