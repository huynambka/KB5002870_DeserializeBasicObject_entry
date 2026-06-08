using System.Collections.Generic;
using System.Security.Claims;

namespace Microsoft.Office.Server.Search.Analytics;

internal abstract class ClaimsProvider : IClaimsProvider
{
	protected string AppId;

	protected string TenantId;

	protected string ActorToken;

	protected string Scopes;

	protected string SmtpAddress;

	public void Initialize(string appId, string tenantId, string actorToken, string scopes, string smtpAddress = null)
	{
		AppId = appId;
		TenantId = tenantId;
		ActorToken = actorToken;
		Scopes = scopes;
		SmtpAddress = smtpAddress;
	}

	public abstract IEnumerable<Claim> GetClaims();
}
