using System;
using System.Globalization;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPJsonWebSecurityTokenHandler : SPJsonWebSecurityBaseTokenHandler
{
	private static readonly Guid s_UseTokenUlsCategoryKillSwitch = new Guid("D3D45D1A-2B30-4A03-8B57-F777AD73E87F");

	private SPJsonAudienceValidator m_AudienceValidator;

	private static ULSCat Category
	{
		get
		{
			ULSCat result = ULSCat.msoulscat_WSS_ClaimsAuthentication;
			if (!SPKillSwitch.IsActivated(s_UseTokenUlsCategoryKillSwitch, "7/5/2017", "Use token uls category."))
			{
				result = ULSCat.msoulscat_WSS_SecurityTokenHandler;
			}
			return result;
		}
	}

	public SPJsonWebSecurityTokenHandler(SPJsonWebSecurityTokenHandlerMode mode)
		: base(mode)
	{
		switch (mode)
		{
		case SPJsonWebSecurityTokenHandlerMode.OAuth2Point0:
			m_AudienceValidator = new SPJsonAudienceValidator(SPAudienceValidationMode.RelativeUri | SPAudienceValidationMode.AbsoluteUriWithTenantId | SPAudienceValidationMode.GuidAppId);
			ULS.SendTraceTag(8426329u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Setup an SPJsonAudienceValidator. Mode: '{0}'.", new object[1] { mode });
			break;
		case SPJsonWebSecurityTokenHandlerMode.OpenIdConnect:
			m_AudienceValidator = new SPJsonAudienceValidator(SPAudienceValidationMode.GuidAppId);
			ULS.SendTraceTag(8426330u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Setup an SPJsonAudienceValidator. Mode: '{0}'.", new object[1] { mode });
			break;
		default:
			ULS.SendTraceTag(8426331u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The mode is unknown. Mode: '{0}'.", new object[1] { mode });
			throw new ArgumentOutOfRangeException("mode");
		}
	}

	protected override void ValidateAudience(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620171u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		((JsonWebSecurityTokenHandler)this).ValidateAudience(token);
		ValidateAudienceUsingValidator(token);
	}

	internal void ValidateAuthorizationActorToken(JsonWebSecurityToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788112u), Category, "token", token);
		ValidateTokenLifetime(token);
		ValidateTokenIssuer(token);
		((JsonWebSecurityTokenHandler)this).ValidateAudience(token);
	}

	private void ValidateAudienceAsAbsoluteUriWithTenantId(string audience, string tenantId)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Uri uri = new Uri(audience, UriKind.Absolute);
			SPAudienceValidator sPAudienceValidator = new SPAudienceValidator(SPAudienceValidationMode.AbsoluteUriWithTenantId);
			SPAudienceValidationParameters sPAudienceValidationParameters = new SPAudienceValidationParameters();
			sPAudienceValidationParameters.AudienceUri = uri;
			sPAudienceValidationParameters.TenantId = tenantId;
			SPAudienceValidationParameters validationParams = sPAudienceValidationParameters;
			if (!sPAudienceValidator.ValidateAudience(validationParams))
			{
				ULS.SendTraceTag(4478172u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token audience validation failed.");
				throw new SPInvalidAudienceUriOAuthException(uri);
			}
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(4478173u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token audience validation failed as token audience is not a valid absolute uri. Token Audience: '{0}'.", new object[1] { audience });
			throw new SPInvalidAudienceUriOAuthException(new Uri(audience, UriKind.RelativeOrAbsolute));
		}
		catch (SPAudienceValidatorInitializationException ex2)
		{
			ULS.SendTraceTag(832223u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token audience validation failed as audience validator couldn't be initialized.");
			throw new SPInvalidAudienceUriOAuthException(new Uri(audience, UriKind.RelativeOrAbsolute), new AudienceUriValidationFailedException((string)null, (Exception)ex2));
		}
	}

	private static void ValidateAudienceAsRelativeUri(string audience)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Uri uri = new Uri(audience, UriKind.Relative);
			SPAudienceValidator sPAudienceValidator = new SPAudienceValidator(SPAudienceValidationMode.RelativeUri);
			if (!sPAudienceValidator.ValidateAudience(uri))
			{
				ULS.SendTraceTag(832222u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token audience validation failed.");
				throw new SPInvalidAudienceUriOAuthException(uri);
			}
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(4478174u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token audience validation failed as token audience is not a valid absolute uri. Token Audience: '{0}'.", new object[1] { audience });
			throw new SPInvalidAudienceUriOAuthException(new Uri(audience, UriKind.RelativeOrAbsolute));
		}
		catch (SPAudienceValidatorInitializationException ex2)
		{
			ULS.SendTraceTag(4478175u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token audience validation failed as audience validator couldn't be initialized.");
			throw new SPInvalidAudienceUriOAuthException(new Uri(audience, UriKind.RelativeOrAbsolute), new AudienceUriValidationFailedException((string)null, (Exception)ex2));
		}
	}

	public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620172u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		ClaimsIdentityCollection val = base.ValidateToken(token);
		if (IsProofTokenRequired(val))
		{
			ULS.SendTraceTag(1319189u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token proof key claim exists, caller must call ValidateToken overload that accepts proof token as a parameter.");
			throw new SecurityTokenException(SPResource.GetString(CultureInfo.InvariantCulture, "ProofTokenMissing", new object[0]));
		}
		return val;
	}

	public ClaimsIdentityCollection ValidateToken(SecurityToken token, string rawProofToken)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620173u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		if (string.IsNullOrWhiteSpace(rawProofToken))
		{
			ULS.SendTraceTag(6620174u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The rawProofToken is null.");
			throw new ArgumentException(null, "rawProofToken");
		}
		ClaimsIdentityCollection val = base.ValidateToken(token);
		if (val.Count == 0)
		{
			ULS.SendTraceTag(1319190u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token has no identities, no proof token validation required.");
			return val;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val[0].Claims, SPClaimTypes.ProofKey);
		if (singleClaim == null)
		{
			ULS.SendTraceTag(1319191u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token has no proof key requirement present, returning the result.");
			return val;
		}
		if (string.IsNullOrWhiteSpace(singleClaim.Value))
		{
			ULS.SendTraceTag(1319192u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token has no proof key claim is empty.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ThumbrpintMissing", new object[0]));
		}
		if (string.CompareOrdinal("SharePoint", val[0].GetIssuerName()) != 0)
		{
			ULS.SendTraceTag(1319193u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token isn't internally minted, proof keys disallowed.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TokenNotIssuedByInternalSTS", new object[0]));
		}
		SPProofTokenContext proofToken = SPProofTokenContext.FromRawToken(rawProofToken, singleClaim.Value);
		ValidateActorMatchesProofKey(val, proofToken);
		ValidateProofToken(proofToken);
		return val;
	}

	private static void ValidateActorMatchesProofKey(ClaimsIdentityCollection identities, SPProofTokenContext proofToken)
	{
		if (identities == null)
		{
			ULS.SendTraceTag(6620175u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identities is null.");
			throw new ArgumentNullException("identities");
		}
		if (identities.Count == 0)
		{
			ULS.SendTraceTag(6620176u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identities is empty.");
			throw new ArgumentException(null, "identities");
		}
		if (proofToken == null)
		{
			ULS.SendTraceTag(6620177u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The proofToken is null.");
			throw new ArgumentNullException("proofToken");
		}
		IClaimsIdentity obj = identities[0];
		ClaimsIdentity val = (ClaimsIdentity)(object)((obj is ClaimsIdentity) ? obj : null);
		SPTrustedLoginProvider providerBySigningCertificate = ((SPTrustedProviderCollection<SPTrustedLoginProvider>)(object)SPSecurityTokenServiceManager.Local.TrustedLoginProviders).GetProviderBySigningCertificate(proofToken.SigningCertificate);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)providerBySigningCertificate)
		{
			ULS.SendTraceTag(1319195u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No trusted login provider found for the proof token.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ProviderNotFoundForThumbprint", new object[0]));
		}
		if (val.Actor == null)
		{
			ULS.SendTraceTag(1319196u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "No actor identity found on the identity to validate.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "IdentityDoesNotHaveActor", new object[0]));
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Actor.Claims, SPServerToServerProtocolConstants.InternalUserPrincipalNameClaimType);
		CompareInfo compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
		if (singleClaim == null || string.IsNullOrWhiteSpace(singleClaim.Value) || compareInfo.Compare(singleClaim.Value, ((SPPersistedObject)providerBySigningCertificate).Name) != 0)
		{
			ULS.SendTraceTag(1319197u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "The actor name identifier claim value doesn't match proof token provider name. ClaimType: '{0}', ClaimValue: '{1};, ProviderName: '{2}'.", new object[3]
			{
				SPServerToServerProtocolConstants.InternalUserPrincipalNameClaimType,
				singleClaim.Value,
				((SPPersistedObject)providerBySigningCertificate).Name
			});
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ActorDoesNotMatchThumbprint", new object[0]));
		}
	}

	private void ValidateProofToken(SPProofTokenContext proofToken)
	{
		if (proofToken == null)
		{
			ULS.SendTraceTag(6620178u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The proofToken is null.");
			throw new ArgumentNullException("proofToken");
		}
		if (proofToken.Timestamp < DateTime.UtcNow - SPLoopbackTokenConstants.TimestampMaximumSkew || proofToken.Timestamp > DateTime.UtcNow + SPLoopbackTokenConstants.TimestampMaximumSkew)
		{
			ULS.SendTraceTag(1319198u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Proof token validation failed because timestamp is invalid. TimeStamp: '{0}'.", new object[1] { proofToken.Timestamp.ToString() });
			throw new SecurityTokenException(SPResource.GetString(CultureInfo.InvariantCulture, "ProofTokenValidationFailed", new object[0]));
		}
		if (!proofToken.TryVerifySignature())
		{
			ULS.SendTraceTag(1319199u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Proof token signature validation failed.");
			throw new SecurityTokenException(SPResource.GetString(CultureInfo.InvariantCulture, "ProofTokenValidationFailed", new object[0]));
		}
	}

	private bool IsProofTokenRequired(ClaimsIdentityCollection identities)
	{
		if (identities == null)
		{
			ULS.SendTraceTag(6620179u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identities is null.");
			throw new ArgumentNullException("identities");
		}
		if (identities.Count == 0)
		{
			ULS.SendTraceTag(1319200u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "No identities in the json token so no proof token validation required.");
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(identities[0].Claims, SPClaimTypes.ProofKey);
		if (singleClaim == null)
		{
			ULS.SendTraceTag(8176014u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "No single proof key claim so no proof token validation required.");
			return false;
		}
		ULS.SendTraceTag(8176015u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "There is a single proof key claim so proof token validation required.");
		return true;
	}

	private void ValidateAudienceUsingValidator(JsonWebSecurityToken token)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (token == null)
		{
			ULS.SendTraceTag(8426333u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		try
		{
			if (m_AudienceValidator == null)
			{
				ULS.SendTraceTag(19461337u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "m_AudienceValidator is null.");
				throw new NullReferenceException();
			}
			if (!m_AudienceValidator.ValidateAudience(token))
			{
				ULS.SendTraceTag(8426334u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Audience Validation failed.");
				throw new SPInvalidAudienceUriOAuthException(new Uri(token.Audience, UriKind.RelativeOrAbsolute), new AudienceUriValidationFailedException());
			}
			ULS.SendTraceTag(8426335u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "SPJsonWebSecurityTokenHandler: Audience Validation succeeded.");
		}
		catch (SPAudienceValidatorInitializationException)
		{
			ULS.SendTraceTag(8426336u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Got SPAudienceValidatorInitializationException tying to validate audience for json token.");
			throw;
		}
		catch (NullReferenceException)
		{
			ULS.SendTraceTag(19461338u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Got NullReferenceException tying to validate audience for json token.");
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8426337u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Exception validating audience. Exception: '{0}'.", new object[1] { ex3 });
			throw new SPInvalidAudienceUriOAuthException(new Uri(token.Audience, UriKind.RelativeOrAbsolute), new AudienceUriValidationFailedException((string)null, ex3));
		}
	}
}
