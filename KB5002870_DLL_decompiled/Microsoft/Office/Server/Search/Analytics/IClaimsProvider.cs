using System.Collections.Generic;
using System.Security.Claims;

namespace Microsoft.Office.Server.Search.Analytics;

internal interface IClaimsProvider
{
	void Initialize(string appId, string tenantId, string actorToken, string scopes, string smtpAddress = null);

	IEnumerable<Claim> GetClaims();
}
