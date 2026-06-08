using System;
using Microsoft.IdentityModel.Claims;

namespace Microsoft.SharePoint.IdentityModel;

public interface ISPSessionSecurityTokenCookieValue
{
	string UserKey { get; }

	string UserName { get; }

	DateTime Expires { get; }

	long ExpireDateUtcFileTime { get; }

	DateTime? AuthenticationValidFromUtc { get; }

	bool IsPersistent { get; }

	bool IsValid { get; }

	bool IsExpired { get; }

	void Initialize(IClaimsIdentity identity, SPSecurityTokenRequestContext context, DateTime expirationTime);

	bool Initialize(string cookieValue);
}
