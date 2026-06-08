using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;

namespace Microsoft.SharePoint.IdentityModel;

public static class SPIdentityProofTokenUtilities
{
	internal static SPIdentityProofToken CreateFromJsonWebToken(string proofTokenString, string identityTokenString)
	{
		//IL_00b4: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(proofTokenString))
		{
			throw new ArgumentException(null, "proofTokenString");
		}
		if (string.IsNullOrWhiteSpace(identityTokenString))
		{
			throw new ArgumentException(null, "identityTokenString");
		}
		NonValidatingJsonWebSecurityTokenHandler val = new NonValidatingJsonWebSecurityTokenHandler();
		SecurityToken securityToken = ((JsonWebSecurityTokenHandler)val).ReadToken(proofTokenString);
		if (securityToken == null)
		{
			ULS.SendTraceTag(3536843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "CreateFromJsonWebToken: Proof token is not a valid JWT string.");
			throw new InvalidOperationException("Proof token is not JWT");
		}
		SecurityToken securityToken2 = ((JsonWebSecurityTokenHandler)val).ReadToken(identityTokenString);
		if (securityToken2 == null)
		{
			ULS.SendTraceTag(3536844u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "CreateFromJsonWebToken: Identity token is not a valid JWT string.");
			throw new InvalidOperationException("Identity token is not JWT");
		}
		SPIdentityProofToken val2 = null;
		JsonWebSecurityToken val3 = (JsonWebSecurityToken)(object)((securityToken2 is JsonWebSecurityToken) ? securityToken2 : null);
		if (val3 == null || !val3.IsAnonymousIdentity())
		{
			val2 = new SPIdentityProofToken(securityToken2, securityToken);
			try
			{
				new SPAudienceValidatingIdentityProofTokenHandler().ValidateAudience(val2);
			}
			catch (SPInvalidAudienceUriOAuthException ex)
			{
				SPInvalidAudienceUriOAuthException ex2 = ex;
				ULS.SendTraceTag(3536845u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "CreateFromJsonWebToken: Created identity didn't pass audience validation. Exception: {0}", new object[1] { ex2 });
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(3536846u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "CreateFromJsonWebToken: Identity token represents an anonymous request.");
		}
		return val2;
	}

	internal static void ValidateHashedProofToken(JsonWebSecurityToken token, string rawToken)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (string.IsNullOrEmpty(rawToken))
		{
			throw new ArgumentNullException("rawToken");
		}
		ULS.SendTraceTag(21559509u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Validing hashed proof token signature.");
		ValidateSignature(token, rawToken);
		ULS.SendTraceTag(21559510u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Validing token issuer is internal STS.");
		ValidateIssuer(token);
	}

	internal static void ValidateHashedProofTokenAdditionally(JsonWebSecurityToken token)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		ULS.SendTraceTag(539088130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "[SPIdentityProofTokenUtilities] Validating hashed proof token signature.");
		if (token.IssuerToken == null || !(token.IssuerToken is SPHashedProofSecretSecurityToken))
		{
			ULS.SendTraceTag(539088131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "[SPIdentityProofTokenUtilies] Token is not properly signed.");
			throw new SPInvalidTokenSignatureOAuthException();
		}
		ULS.SendTraceTag(539088132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "[SPIdentityProofTokenUtilities] Validating token issuer is internal STS.");
		ValidateIssuer(token);
	}

	private static void ValidateIssuer(JsonWebSecurityToken token)
	{
		if (string.CompareOrdinal("00000003-0000-0ff1-ce00-000000000000", token.Issuer) != 0)
		{
			ULS.SendTraceTag(21559511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Proof token isn't internally minted.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TokenNotIssuedByInternalSTS", new object[0]));
		}
	}

	private static void ValidateSignature(JsonWebSecurityToken token, string rawToken)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		string hash = rawToken.Substring(rawToken.LastIndexOf('.') + 1);
		rawToken = rawToken.Substring(0, rawToken.LastIndexOf('.') + 1);
		JsonWebTokenClaim singleClaim = token.Claims.GetSingleClaim(SPServerToServerProtocolConstants.SiteIdClaimType);
		if (singleClaim == null || string.IsNullOrEmpty(singleClaim.Value))
		{
			ULS.SendTraceTag(21559512u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Site Id claim does not exist in the token.");
			throw new SPInvalidTokenSignatureOAuthException();
		}
		if (!SPIdentityProofTokenManager.ValidateHashedProofToken(SPAlternateUrl.ContextUri.AbsoluteUri, rawToken, hash, singleClaim.Value))
		{
			ULS.SendTraceTag(21559513u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Hashed value did not match with token hash.");
			throw new SPInvalidTokenSignatureOAuthException();
		}
	}

	internal static bool IsHashedProofToken(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			return false;
		}
		if (token.Claims == null)
		{
			return false;
		}
		JsonWebTokenClaim singleClaim = token.Claims.GetSingleClaim("ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals(SPServerToServerProtocolConstants.HashedProofToken, StringComparison.InvariantCultureIgnoreCase);
	}

	public static bool IsAnonymousIdentity(this JsonWebSecurityToken self)
	{
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		JsonWebTokenClaim singleClaim = self.Claims.GetSingleClaim("nameid");
		bool result = false;
		if (singleClaim != null)
		{
			result = "@".Equals(singleClaim.Value, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}
}
