using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Web;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPOAuthAuthorizationActorUtilities
{
	internal static bool TryHandleAuthorizationActorToken(HttpRequest request, SPJsonWebSecurityTokenHandler tokenHandler, SPIncomingTokenContext tokenContext)
	{
		//IL_0156: Expected O, but got Unknown
		//IL_0188: Expected O, but got Unknown
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788113u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788114u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "tokenHandler", tokenHandler);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788115u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "tokenContext", tokenContext);
		bool result = false;
		string authActortToken = null;
		JsonWebSecurityToken val = null;
		if (TryParseAuthorizationActorToken(request, out authActortToken))
		{
			if (string.IsNullOrEmpty(authActortToken))
			{
				ULS.SendTraceTag(36788116u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: Authorization actor header is present but doesn't contain any value.");
			}
			else
			{
				try
				{
					string readableTokenString = SPOAuth2SecurityTokenManager.GetReadableTokenString(authActortToken);
					ULS.SendTraceTag(36788117u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "OAuth Token: {0}", new object[1] { readableTokenString });
					SecurityToken securityToken = ((JsonWebSecurityTokenHandler)tokenHandler).ReadToken(authActortToken);
					val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
					if (val == null)
					{
						ULS.SendTraceTag(36788118u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)20, "Could not read Json Web Security Token.");
					}
					else
					{
						ULS.SendTraceTag(36788119u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Successfully read Json Web Security Token.");
						tokenHandler.ValidateAuthorizationActorToken(val);
						ULS.SendTraceTag(36788120u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Authorization Actor Token Issuer validation succeed.");
						if (!TrySetAuthorizationActorAppIdToTokenContext(val, tokenContext))
						{
							ULS.SendTraceTag(36788122u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Failed to set authentication actor app id in token context.");
							throw new AuthorizationActorTokenContextException("Failed to set authentication actor app id in token context.");
						}
						ULS.SendTraceTag(36788121u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Successfully set authentication actor app id in token context.");
						result = true;
					}
				}
				catch (AudienceUriValidationFailedException ex)
				{
					AudienceUriValidationFailedException ex2 = ex;
					ULS.SendTraceTag(36788123u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Authorization Actor Token audience validation failed. Exception: '{0}'", new object[1] { ((object)ex2).ToString() });
				}
				catch (SecurityTokenExpiredException ex3)
				{
					SecurityTokenExpiredException ex4 = ex3;
					ULS.SendTraceTag(36788124u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Authorization Actor Token life time validation failed. Exception: '{0}'", new object[1] { ((object)ex4).ToString() });
				}
				catch (SecurityTokenException ex5)
				{
					ULS.SendTraceTag(36788125u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Authorization Actor Token issuer validation failed. Exception: '{0}'", new object[1] { ex5.ToString() });
				}
				catch (AuthorizationActorTokenContextException ex6)
				{
					ULS.SendTraceTag(36788126u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Authorization Actor Token context set failed, '{0}'.", new object[1] { ((object)ex6).ToString() });
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(36788127u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Authorization Actor Token validation failed. Exception: '{0}'", new object[1] { ex7.ToString() });
				}
			}
		}
		else
		{
			ULS.SendTraceTag(36788128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Authorization actor header is NOT present. Skipping");
			result = true;
		}
		return result;
	}

	internal static bool TrySetAuthorizationActorAppIdToTokenContext(JsonWebSecurityToken jsonWebSecurityToken, SPIncomingTokenContext tokenContext)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788129u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "jsonWebSecurityToken", jsonWebSecurityToken);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788130u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "tokenContext", tokenContext);
		string claimValue = GetClaimValue(jsonWebSecurityToken, "appid");
		return tokenContext.SetAuthenticationActorAppId(claimValue);
	}

	internal static bool TryParseAuthorizationActorToken(HttpRequest request, out string authActortToken)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788131u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
		authActortToken = null;
		string authorizationActorHeader = GetAuthorizationActorHeader(request);
		if (!string.IsNullOrEmpty(authorizationActorHeader))
		{
			if (IsActorHeader(authorizationActorHeader))
			{
				SPApplicationRequestHelper.SetIsOAuthRequest(request);
				authActortToken = ReadActorToken(authorizationActorHeader);
				if (string.IsNullOrWhiteSpace(authActortToken))
				{
					ULS.SendTraceTag(36788161u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPApplicationAuthenticationModule: No valid badger token exists in the Authorization header.");
				}
				return true;
			}
			ULS.SendTraceTag(36788160u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPOAuthAuthorizationActorUtilities: The contents of the Authorization Header are not recognized as an authorization actor request.");
			return false;
		}
		return false;
	}

	private static string GetClaimValue(JsonWebSecurityToken token, string claimType)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		foreach (JsonWebTokenClaim claim in token.Claims)
		{
			if (StringComparer.Ordinal.Equals(claim.ClaimType, claimType))
			{
				return claim.Value;
			}
		}
		return null;
	}

	private static bool IsActorHeader(string authorizationHeader)
	{
		if (string.IsNullOrWhiteSpace(authorizationHeader))
		{
			return false;
		}
		if (authorizationHeader.StartsWith(SPServerToServerProtocolConstants.AuthenticationActorType, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static string GetAuthorizationActorHeader(HttpRequest request)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788162u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
		return request.Headers[SPServerToServerProtocolConstants.AuthorizationActorHeader];
	}

	public static string ReadActorToken(string authorizationHeader)
	{
		string text = authorizationHeader.Trim();
		if (text.StartsWith(SPServerToServerProtocolConstants.AuthenticationActorType, ignoreCase: true, CultureInfo.InvariantCulture))
		{
			string[] array = authorizationHeader.Split(' ');
			if (array.Length == 2 && array[0].Equals(SPServerToServerProtocolConstants.AuthenticationActorType, StringComparison.OrdinalIgnoreCase))
			{
				return array[1];
			}
		}
		return null;
	}
}
