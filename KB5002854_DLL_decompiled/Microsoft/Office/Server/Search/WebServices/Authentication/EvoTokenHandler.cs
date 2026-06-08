using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.Ceres.Common.Utils;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

internal class EvoTokenHandler : JwtSecurityTokenHandler
{
	private readonly TokenValidationParameters parameters;

	private readonly IEvoValidationParametersAccessor issuer;

	public EvoTokenHandler(IEvoValidationParametersAccessor issuer)
	{
		this.issuer = issuer;
		parameters = this.issuer.GetValidationParameters();
	}

	public ClaimsPrincipal ValidateToken(string jwtEncodedString)
	{
		SecurityToken securityToken = default(SecurityToken);
		return ((JwtSecurityTokenHandler)this).ValidateToken(jwtEncodedString, parameters, ref securityToken);
	}

	protected override string ValidateIssuer(string s, SecurityToken securityToken, TokenValidationParameters validationParameters)
	{
		Verify.NotNull<SecurityToken>(securityToken, "securityToken");
		JwtSecurityToken val = (JwtSecurityToken)(object)((securityToken is JwtSecurityToken) ? securityToken : null);
		validationParameters.ValidIssuer = issuer.GetValidIssuer(GetTenantId(val));
		return ((JwtSecurityTokenHandler)this).ValidateIssuer(s, (SecurityToken)(object)val, validationParameters);
	}

	private static string GetTenantId(JwtSecurityToken jwt)
	{
		Verify.NotNull<JwtSecurityToken>(jwt, "jwt");
		Verify.NotNull<IEnumerable<Claim>>(jwt.Claims, "jwt.Claims");
		foreach (Claim claim in jwt.Claims)
		{
			if (claim.Type == "tid")
			{
				return claim.Value;
			}
		}
		return null;
	}
}
