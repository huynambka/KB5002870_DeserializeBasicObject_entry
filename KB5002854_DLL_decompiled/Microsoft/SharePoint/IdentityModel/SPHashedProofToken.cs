using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.S2S.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPHashedProofToken
{
	private static readonly ISPSymmetricKeyStore s_SymmetricKeyStore = new SPSymmetricKeyStore();

	private readonly JsonWebSecurityToken m_JsonWebSecurityToken;

	public SPHashedProofToken(string audience, IEnumerable<JsonWebTokenClaim> claims, DateTime expiry, Guid siteId)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(audience))
		{
			throw new ArgumentNullException("audience");
		}
		if (claims == null)
		{
			throw new ArgumentNullException("claims");
		}
		if (Guid.Empty == siteId)
		{
			throw new ArgumentNullException("siteId");
		}
		string text = "00000003-0000-0ff1-ce00-000000000000";
		SymmetricSecurityKey signingKey = new InMemorySymmetricSecurityKey(s_SymmetricKeyStore.GetSPSiteKey(siteId));
		SigningCredentials signingCredentials = new SigningCredentials(signingKey, "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256", "http://www.w3.org/2001/04/xmlenc#sha256");
		m_JsonWebSecurityToken = new JsonWebSecurityToken(text, audience, DateTime.UtcNow, expiry, claims, signingCredentials);
	}

	public JsonWebSecurityToken GetJsonWebSecurityToken()
	{
		return m_JsonWebSecurityToken;
	}
}
