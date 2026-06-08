using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPAuthenticationAlgorithmValidator
{
	private static readonly Lazy<SPAuthenticationAlgorithmValidator> s_Instance = new Lazy<SPAuthenticationAlgorithmValidator>();

	public static SPAuthenticationAlgorithmValidator Instance => s_Instance.Value;

	public void ValidateAlgorithm(SecurityToken incomingToken, bool isActorToken)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(539095874u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "incomingToken", incomingToken);
		if (!DoesTokenHaveValidAlgorithm(incomingToken, isActorToken))
		{
			ULS.SendTraceTag(539096605u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The incoming token does not have a valid algorithm header.");
			if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat())
			{
				throw new SPOAuthException("invalid_client", (SPOAuthErrorCode)3005004, "The token does not contain valid algorithm in header.", 401);
			}
		}
		else
		{
			ULS.SendTraceTag(539096606u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Valid algorithm found in the header.");
		}
	}

	private bool DoesTokenHaveValidAlgorithm(SecurityToken incomingToken, bool isActorToken)
	{
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((incomingToken is JsonWebSecurityToken) ? incomingToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(539100434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The token is not a JSON web security token.");
			throw new ArgumentException(null, "incomingToken");
		}
		IDictionary<string, string> dictionary = val.CreateHeaderClaims();
		if (dictionary == null)
		{
			ULS.SendTraceTag(539100435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The token is not a JSON web security token.");
			throw new ArgumentException("The token does not have valid headers.");
		}
		bool flag = false;
		if (HasValidAlgorithm(dictionary))
		{
			ULS.SendTraceTag(539100436u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The token has a valid algorithm in header.");
			return true;
		}
		if (isActorToken)
		{
			ULS.SendTraceTag(539100437u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The actor token must have a valid algorithm in header.");
			return false;
		}
		if (IsAssertedOrInternallyTransformedToken((SecurityToken)(object)val))
		{
			ULS.SendTraceTag(539100438u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The asserted or internally transformed token does not have a valid algorithm, actor token algorithm is already validated.");
			return true;
		}
		if (val.ActorToken != null && IsAcsToken(val.ActorToken))
		{
			ULS.SendTraceTag(539096723u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The ACS token has a valid algorithm in header.");
			return true;
		}
		ULS.SendTraceTag(539100439u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The token is not an asserted token and found .");
		return false;
	}

	private bool HasValidAlgorithm(IDictionary<string, string> headers)
	{
		if (headers.TryGetValue("alg", out var value) && !string.IsNullOrWhiteSpace(value))
		{
			return !string.Equals(value, "none", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsAssertedOrInternallyTransformedToken(SecurityToken securityToken)
	{
		bool flag = false;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(539096724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "The token is not a JSON web security token.");
			throw new ArgumentException(null, "securityToken");
		}
		if (val.ActorToken == null)
		{
			ULS.SendTraceTag(539096725u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The token does not have an actor token, therefore it cannot be an asserted token.");
			return false;
		}
		string a = null;
		if (val.Claims != null && val.Claims.GetSingleClaim("ver") != null)
		{
			a = val.Claims.GetSingleClaim("ver").Value;
		}
		if (string.Equals(a, "app_asserted_user_v1", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "service_asserted_app_v1", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(539095361u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The token is application asserted user or service asserted application token.");
			return true;
		}
		ULS.SendTraceTag(539095364u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "The version does not indicate the asserted token type.");
		return false;
	}

	private bool IsAcsToken(JsonWebSecurityToken jsonToken)
	{
		string a = null;
		if (jsonToken.Claims != null && jsonToken.Claims.GetSingleClaim("trustedfordelegation") != null)
		{
			a = jsonToken.Claims.GetSingleClaim("trustedfordelegation").Value;
		}
		return string.Equals(a, "true", StringComparison.OrdinalIgnoreCase);
	}
}
