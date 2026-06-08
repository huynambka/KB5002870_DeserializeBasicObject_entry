using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AnalysisServices.Streaming;
using Microsoft.IdentityModel.SecurityTokenService;

namespace Microsoft.Excel.Streaming.OAuth2;

public abstract class S2SClientProperties
{
	public abstract string ClientId { get; }

	public virtual string ClientSecret => "";

	public virtual string OnPremRealm => "";

	public abstract string AcsTokenUrl { get; }

	public abstract string AcsClientId { get; }

	public virtual string OnPremNameIdentifier => ClientId + "@" + OnPremRealm;

	public abstract X509Certificate2 ClientCertificate { get; }

	public virtual SigningCredentials SigningCredentials
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			if (string.IsNullOrWhiteSpace(ClientSecret))
			{
				return (SigningCredentials)new X509SigningCredentials(ClientCertificate, "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256", "http://www.w3.org/2001/04/xmlenc#sha256");
			}
			return null;
		}
	}

	protected S2SClientProperties()
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::S2SClientProperties Ctor");
	}
}
