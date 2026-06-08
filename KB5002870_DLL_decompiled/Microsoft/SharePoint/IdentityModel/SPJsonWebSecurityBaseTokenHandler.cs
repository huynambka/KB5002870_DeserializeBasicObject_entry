using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Linq;
using System.ServiceModel.Security.Tokens;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPJsonWebSecurityBaseTokenHandler : JsonWebSecurityTokenHandler
{
	private static readonly Guid s_UseTokenUlsCategoryKillSwitch = new Guid("D3D45D1A-2B30-4A03-8B57-F777AD73E87F");

	private static readonly int AllowClassicWFMToken = 53601;

	private SPJsonWebSecurityTokenHandlerMode m_Mode;

	private readonly ISPSymmetricKeyStore m_SymmetricKeyStore;

	public SPJsonWebSecurityTokenHandlerMode Mode => m_Mode;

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

	internal SPJsonWebSecurityBaseTokenHandler(SPJsonWebSecurityTokenHandlerMode mode)
		: base(GetJsonWebSecurityTokenRequirement(mode))
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		((SecurityTokenHandler)this).Configuration = new SecurityTokenHandlerConfiguration();
		((SecurityTokenHandler)this).Configuration.CertificateValidator = (X509CertificateValidator)(object)SPCertificateValidator.Default;
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		((SecurityTokenHandler)this).Configuration.IssuerTokenResolver = new SPIssuerTokenResolver();
		((SecurityTokenHandler)this).Configuration.AudienceRestriction = new AudienceRestriction(AudienceUriMode.Never);
		((SecurityTokenHandler)this).Configuration.IssuerNameRegistry = SPIssuerNameRegistry.TrustedSecurityTokenServiceIssuerNameRegistry;
		m_Mode = mode;
		m_SymmetricKeyStore = new SPSymmetricKeyStore();
	}

	public override SecurityToken ReadToken(string token)
	{
		SecurityToken securityToken = ((JsonWebSecurityTokenHandler)this).ReadToken(token);
		if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat())
		{
			SPAuthenticationAlgorithmValidator.Instance.ValidateAlgorithm(securityToken, isActorToken: false);
		}
		return securityToken;
	}

	public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620124u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		ClaimsIdentityCollection result = ((JsonWebSecurityTokenHandler)this).ValidateToken(token);
		foreach (IClaimsIdentity item in result)
		{
			SetBootstrapToken(item, token);
		}
		if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat())
		{
			JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null);
			ValidateTokenIssuer(val);
			if (SPIdentityProofTokenUtilities.IsHashedProofToken(val))
			{
				SPClaimsUtility.VerifyProofTokenEndPointUrl(val);
			}
		}
		else
		{
			ValidateTokenIssuer((JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null));
		}
		if (SPJsonWebSecurityTokenHandlerMode.OAuth2Point0 == Mode)
		{
			SPIncomingServerToServerProtocolIdentityHandler.ValidateAndEnsureIdentity(ref result);
			ValidateActorIsSelfIssuer(token, result);
			ValidateActor((JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null));
		}
		else
		{
			if (SPJsonWebSecurityTokenHandlerMode.OpenIdConnect != Mode)
			{
				ULS.SendTraceTag(8426324u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Mode property is not set to a handled value. Mode: '{0}'.", new object[1] { Mode });
				throw new InvalidOperationException();
			}
			JsonWebSecurityToken token2 = (JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null);
			ValidateLackOfActorAndIdentityCount(token2, result);
		}
		return result;
	}

	private void SetBootstrapToken(IClaimsIdentity identity, SecurityToken token)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(6620125u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		if (token == null)
		{
			ULS.SendTraceTag(6620126u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		identity.BootstrapToken = token;
		if (identity.Actor != null)
		{
			SetBootstrapToken(identity.Actor, token);
		}
	}

	private void ValidateActorIsSelfIssuer(SecurityToken token, ClaimsIdentityCollection tokenIdentities)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620127u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null);
		if (val == null)
		{
			ULS.SendTraceTag(6620128u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is not a JsonWebSecurityToken.");
			throw new ArgumentException(null, "token");
		}
		if (tokenIdentities == null)
		{
			ULS.SendTraceTag(6620129u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The tokenIdentities is null.");
			throw new ArgumentNullException("tokenIdentities");
		}
		if (tokenIdentities.Count == 0)
		{
			ULS.SendTraceTag(1951687u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token has no identities to validate.");
			return;
		}
		IClaimsIdentity val2 = tokenIdentities[0];
		if (val2 == null)
		{
			ULS.SendTraceTag(1951688u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token's identity to validate is null.");
			return;
		}
		IClaimsIdentity actor = val2.Actor;
		if (actor == null)
		{
			ULS.SendTraceTag(1951689u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token's identity to validate has null actor.");
			return;
		}
		string issuerName = actor.GetIssuerName();
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPLoginProviderBase loginProviderByName = localOrThrow.GetLoginProviderByName(issuerName);
		SPTrustedSecurityTokenService val3 = (SPTrustedSecurityTokenService)(object)((loginProviderByName is SPTrustedSecurityTokenService) ? loginProviderByName : null);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val3)
		{
			ULS.SendTraceTag(1951690u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token issuer is not of type SPTrustedSecurityTokenService. IssuerName: '{0}', ActualType: '{1}'.", new object[2]
			{
				issuerName,
				((object)loginProviderByName).GetType().ToString()
			});
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "TypeNotSupported", new object[0]));
		}
		if (!val3.IsSelfIssuer)
		{
			ULS.SendTraceTag(1951691u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token issuer is not self issuer. IssuerName: '{0}'.", new object[1] { issuerName });
			return;
		}
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyProofToken);
		VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken);
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && (SPIncomingTokenContext.IsPreAuthWopiToken(val) || SPIncomingTokenContext.IsAppPlusUserWopiToken(val) || SPIncomingTokenContext.IsAppOnlyWopiToken(val)))
		{
			ULS.SendTraceTag(16783439u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "This is a preauth, an appplususerwopi or apponly wopi token. Therefore we will not try to match actorName and token issuer.");
			return;
		}
		if (flag && IsAppOnlyProofToken(val.Claims))
		{
			ULS.SendTraceTag(21377691u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "This is a AppOnly proof token. Therefore we will not try to match actorName and token issuer.");
			return;
		}
		if (IsLoopbackToken(val.Claims))
		{
			ULS.SendTraceTag(23393182u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "This is a loopback token. Therefore we will not try to match actorName and token issuer.");
			return;
		}
		SPIdentityClaimSet val4 = SPIdentityClaimSet.CreateFromClaimsIdentity(actor);
		if (val4.NameId == null)
		{
			ULS.SendTraceTag(1951692u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token's identity actor doesn't have NameId!");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ActorDoesNotHaveNameIdentifier", new object[0]));
		}
		string value = val4.NameId.Value;
		if (SPTrustedNameIdComparer.Matches(value, val.Issuer))
		{
			return;
		}
		ULS.SendTraceTag(1951693u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Json token issuer Issuer is marked as self issuer but is asserting a different NameId. IssuerName: '{0}', NameId: '{1}', TokenIssuer: '{2}'.", new object[3]
		{
			issuerName,
			val4.NameId.Value ?? string.Empty,
			val.Issuer ?? string.Empty
		});
		throw new SecurityTokenException(SPResource.GetString(CultureInfo.CurrentCulture, "IssuerIdentityDoesNotMatchActor", new object[0]));
	}

	private void ValidateLackOfActorAndIdentityCount(JsonWebSecurityToken token, ClaimsIdentityCollection tokenIdentities)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18374738u), Category, "token", token);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18374739u), Category, "tokenIdentities", tokenIdentities);
		if (1 != tokenIdentities.Count)
		{
			ULS.SendTraceTag(18374740u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token has inccorect number of identities. Count: '{0}', Mode: '{1}'.", new object[2] { tokenIdentities.Count, Mode });
			throw new InvalidOperationException();
		}
		if (tokenIdentities[0] == null)
		{
			ULS.SendTraceTag(18374741u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token's identity to validate is null. Mode: '{0}'.", new object[1] { Mode });
			throw new InvalidOperationException();
		}
		if (tokenIdentities[0].Actor != null)
		{
			ULS.SendTraceTag(18374742u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Json token's identity has an actor which is unsupported. Mode: '{0}'.", new object[1] { Mode });
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(18374743u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Json token has a single identity without actors. Mode: '{0}'.", new object[1] { Mode });
	}

	internal void ValidateTokenLifetime(JsonWebSecurityToken token)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36788111u), Category, "token", token);
		TimeSpan maxClockSkew = ((SecurityTokenHandler)this).Configuration.MaxClockSkew;
		DateTime utcNow = DateTime.UtcNow;
		if (maxClockSkew < TimeSpan.Zero)
		{
			throw new InvalidOperationException("No valid ClockSkew configured.");
		}
		if (((SecurityToken)(object)token).ValidTo < utcNow - maxClockSkew)
		{
			throw new SecurityTokenExpiredException("Invalid JWT token. The token is expired.");
		}
		if (((SecurityToken)(object)token).ValidFrom > utcNow + maxClockSkew)
		{
			throw new SecurityTokenExpiredException(string.Concat("Invalid JWT token. The token is not yet valid. Current time is ", utcNow, " and the token is Valid from ", ((SecurityToken)(object)token).ValidFrom, "."));
		}
	}

	internal void ValidateTokenIssuer(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(6620131u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		if (SPClaimsUtility.IsEnableOldHashedProofTokenFormat() && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken) && SPIdentityProofTokenUtilities.IsHashedProofToken(token))
		{
			ULS.SendTraceTag(21559514u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Found hashed proof tokem, skipping issuer validation.");
		}
		else if (token.IssuerToken == null)
		{
			if (token.ActorToken == null || token.ActorToken.IssuerToken == null)
			{
				ULS.SendTraceTag(8176009u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Neither the json token nor the json token actor has an issuer.");
				throw new SecurityTokenException("Token is not signed");
			}
			ULS.SendTraceTag(8176010u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Validating json actor token issuer.");
			ValidateTokenIssuer(token.ActorToken.IssuerToken as X509SecurityToken, token.ActorToken.Issuer);
			string b = null;
			if (!string.IsNullOrEmpty(token.ActorToken.Issuer))
			{
				string[] array = token.ActorToken.Issuer.Split('@');
				b = ((array.Length > 0) ? array[0] : null);
			}
			if (!SPFarm.Local.ServerDebugFlags.Contains(AllowClassicWFMToken) && string.Equals("00000005-0000-0000-c000-000000000000", b))
			{
				string a = null;
				string text = null;
				if (token.Claims != null)
				{
					JsonWebTokenClaim singleClaim = token.Claims.GetSingleClaim("nameid");
					a = ((singleClaim != null) ? singleClaim.Value : null);
				}
				if (token.ActorToken.Claims != null)
				{
					JsonWebTokenClaim singleClaim2 = token.ActorToken.Claims.GetSingleClaim("outernameid");
					text = ((singleClaim2 != null) ? singleClaim2.Value : null);
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new SecurityTokenException("The actor token's outernameid claim is null or whitespace.");
				}
				if (!string.Equals(a, text, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(505701463u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token's nameid doesn't match the actor's outernameid.");
					throw new SecurityTokenException("The token's nameid doesn't match the actor's outernameid.");
				}
			}
		}
		else
		{
			ULS.SendTraceTag(8176011u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Validating json token issuer.");
			ValidateTokenIssuer(token.IssuerToken, token.Issuer);
		}
	}

	private void ValidateTokenIssuer(SecurityToken issuerToken, string tokenIssuer)
	{
		if (issuerToken == null)
		{
			ULS.SendTraceTag(6620160u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The issuerToken is null.");
			throw new ArgumentNullException("issuerToken");
		}
		if (string.IsNullOrWhiteSpace(tokenIssuer))
		{
			ULS.SendTraceTag(6620161u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The tokenIssuer is null or empty.");
			throw new ArgumentNullException("tokenIssuer");
		}
		X509SecurityToken x509SecurityToken = issuerToken as X509SecurityToken;
		BinarySecretSecurityToken binarySecretSecurityToken = issuerToken as BinarySecretSecurityToken;
		if (x509SecurityToken != null)
		{
			ULS.SendTraceTag(3536847u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Validating json issuer token of type X509SecurityToken. TokenIssuerName: '{0}'.", new object[1] { tokenIssuer });
			ValidateTokenIssuer(x509SecurityToken, tokenIssuer);
			return;
		}
		if (binarySecretSecurityToken != null)
		{
			ULS.SendTraceTag(3536848u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Validating json issuer token of type BinarySecretSecurityToken. TokenIssuerName: '{0}'.", new object[1] { tokenIssuer });
			ValidateTokenIssuer(binarySecretSecurityToken, tokenIssuer);
			return;
		}
		ULS.SendTraceTag(3536849u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "Cannot validate json token issuer as it's unrecognized type. TokenIssuerName: '{0}', IssuerTokenType: '{1}'.", new object[2]
		{
			tokenIssuer,
			issuerToken.GetType()
		});
		throw new ArgumentException(null, "issuerToken");
	}

	private void ValidateTokenIssuer(BinarySecretSecurityToken symmetricSigningKey, string tokenIssuer)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (symmetricSigningKey == null)
		{
			ULS.SendTraceTag(6620162u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The symmetricSigningKey is null.");
			throw new ArgumentNullException("symmetricSigningKey");
		}
		if (string.IsNullOrWhiteSpace(tokenIssuer))
		{
			ULS.SendTraceTag(6620163u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The tokenIssuer is null or empty.");
			throw new ArgumentNullException("tokenIssuer");
		}
		string issuerName = ((SecurityTokenHandler)this).Configuration.IssuerNameRegistry.GetIssuerName((SecurityToken)symmetricSigningKey, tokenIssuer);
		if (!SPTrustedIssuerComparer.Matches(issuerName, tokenIssuer))
		{
			ULS.SendTraceTag(3536850u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Mismatch between issuer name retrieved from registry and json token issuer name. RegisteredIssuerName: '{0}', TokenIssuerName: '{1}'.", new object[2] { issuerName, tokenIssuer });
			throw new SPIssuerNameAndNameIdMismatchException();
		}
		ULS.SendTraceTag(8176012u, (ULSCatBase)(object)Category, (ULSTraceLevel)200, "Validated json token issuer. TokenIssuerName: '{0}'", new object[1] { tokenIssuer });
	}

	private void ValidateTokenIssuer(X509SecurityToken signingKey, string tokenIssuer)
	{
		if (signingKey == null)
		{
			ULS.SendTraceTag(6620164u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The signingKey is null.");
			throw new ArgumentNullException("signingKey");
		}
		if (signingKey.Certificate == null)
		{
			ULS.SendTraceTag(6620165u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The signingKey's Certificate property is null.");
			throw new ArgumentException(null, "signingKey");
		}
		if (string.IsNullOrWhiteSpace(tokenIssuer))
		{
			ULS.SendTraceTag(6620166u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The tokenIssuer is null or empty.");
			throw new ArgumentNullException("tokenIssuer");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPTrustedSecurityTokenService providerBySigningCertificate = ((SPTrustedProviderCollection<SPTrustedSecurityTokenService>)(object)localOrThrow.TrustedSecurityTokenServices).GetProviderBySigningCertificate(signingKey.Certificate, tokenIssuer);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)providerBySigningCertificate)
		{
			ULS.SendTraceTag(1848479u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "SPJsonWebSecurityBaseTokenHandler: ValidateTokenIssuer accepted Issuer '{0}' because no registered STS matches the signing certificate '{1}'", new object[2]
			{
				tokenIssuer,
				signingKey.Certificate.Subject
			});
			return;
		}
		if (SPTrustedProviderBase.IssuerNameMatches(tokenIssuer, ((SPTrustedProviderBase)providerBySigningCertificate).RegisteredIssuerName))
		{
			ULS.SendTraceTag(1951694u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "SPJsonWebSecurityBaseTokenHandler: Issuer name in token '{0}' matches the registered issuer name for trusted sts '{1}'.", new object[2]
			{
				tokenIssuer,
				((SPPersistedObject)providerBySigningCertificate).Name
			});
			return;
		}
		ULS.SendTraceTag(1848482u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "SPJsonWebSecurityBaseTokenHandler: Issuer name in token '{0}' doesn't match any of the registered issuer names for trusted sts '{1}'.", new object[2]
		{
			tokenIssuer,
			((SPPersistedObject)providerBySigningCertificate).Name
		});
		throw new SecurityTokenException("Issuer name is not registered");
	}

	protected override string GetIssuerName(JsonWebSecurityToken token)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (token == null)
		{
			ULS.SendTraceTag(6620167u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenHashedProofToken) && SPIdentityProofTokenUtilities.IsHashedProofToken(token))
		{
			ULS.SendTraceTag(21559515u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "Found hashed proof token, returning token issuer.");
			return token.Issuer;
		}
		if (token.IssuerToken == null)
		{
			if (((JsonWebSecurityTokenHandler)this).JsonWebSecurityTokenRequirement == null || !((JsonWebSecurityTokenHandler)this).JsonWebSecurityTokenRequirement.AllowActorToken)
			{
				ULS.SendTraceTag(2142686u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token hanlder configuration doesn't allow for json tokens without signatures.");
				throw new SecurityTokenException("IssuerIsNotTrusted");
			}
			if (token.ActorToken == null)
			{
				ULS.SendTraceTag(2142687u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "Actor token doesn't exist on json token.");
				throw new SecurityTokenException("IssuerIsNotTrusted");
			}
			if (token.ActorToken.IssuerToken == null)
			{
				ULS.SendTraceTag(2142688u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "The token hanlder configuration doesn't allow for json actor tokens without signatures.");
				throw new SecurityTokenException("IssuerIsNotTrusted");
			}
			if (!IsTrustedForDelegation(token.ActorToken))
			{
				ULS.SendTraceTag(2142689u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "The json actor token is not for an identity trusted for delegation.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			if (string.IsNullOrWhiteSpace(token.Issuer))
			{
				ULS.SendTraceTag(2142690u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The json token issuer name is emtpy.");
				throw new SecurityTokenException("IssuerIsNotTrusted");
			}
			return token.Issuer;
		}
		return GetIssuerNameFromIssuerToken(token);
	}

	private static void ValidateActor(JsonWebSecurityToken identity)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(51431306u), ULSCat.msoulscat_WSS_SecurityTokenHandler, "identity", identity);
		if (IsLoopbackToken(identity.Claims) && !SPIdentityProofTokenUtilities.IsHashedProofToken(identity))
		{
			JsonWebTokenClaim singleClaim = identity.Claims.GetSingleClaim(SPServerToServerProtocolConstants.ActorTokenClaimType);
			if (singleClaim != null)
			{
				ULS.SendTraceTag(51431307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Actor token should be null for loopback token.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			if (string.IsNullOrEmpty(identity.Issuer))
			{
				ULS.SendTraceTag(51431308u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Issuer token is missing.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			if (identity.Issuer.IndexOf("00000003-0000-0ff1-ce00-000000000000", StringComparison.CurrentCultureIgnoreCase) != 0)
			{
				ULS.SendTraceTag(51431309u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Issuer is NOT sharepoint.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			ULS.SendTraceTag(51476438u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)100, "ValidateActor: Issuer is SharePoint.");
		}
		else
		{
			if (identity.ActorToken == null)
			{
				return;
			}
			if (!IsActorToken(identity.ActorToken))
			{
				ULS.SendTraceTag(592998554u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Can't find actor token claim in ActorToken.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			if (IsUserToken(identity.ActorToken))
			{
				ULS.SendTraceTag(51431310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Actor token is user token.");
				throw new SPActorNotTrustedForDelegationOAuthException();
			}
			JsonWebTokenClaim singleClaim2 = identity.ActorToken.Claims.GetSingleClaim("tid");
			JsonWebTokenClaim singleClaim3 = identity.Claims.GetSingleClaim("tid");
			if (singleClaim2 != null && singleClaim3 != null)
			{
				if (!string.Equals(singleClaim2.Value, singleClaim3.Value, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(51431311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "ValidateActor: Tid claims do not match.");
					throw new SPActorNotTrustedForDelegationOAuthException();
				}
			}
			else
			{
				ULS.SendTraceTag(51431312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)100, "ValidateActor: Tid claims not found.");
			}
		}
	}

	internal static bool IsTrustedForDelegation(JsonWebSecurityToken identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(6620168u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EvoStsToken))
		{
			JsonWebTokenClaim singleClaim = identity.Claims.GetSingleClaim("appid");
			if (singleClaim != null)
			{
				if (SPServerToServerProtocolConstants.WellKnwonAppsTrustedForDelegation.Contains(singleClaim.Value))
				{
					ULS.SendTraceTag(7484316u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "IsTrustedForDelegation: Well Known app {0} trusted for delegation with Evo Token.", new object[1] { singleClaim.Value });
					return true;
				}
				ULS.SendTraceTag(7484317u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "IsTrustedForDelegation: It's not Well Known app {0} trusted for delegation with Evo Token.", new object[1] { singleClaim.Value });
			}
			else
			{
				ULS.SendTraceTag(7484318u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "IsTrustedForDelegation: AppId Claim type is null.");
			}
		}
		JsonWebTokenClaim singleClaim2 = identity.Claims.GetSingleClaim("trustedfordelegation");
		if (singleClaim2 == null)
		{
			singleClaim2 = identity.Claims.GetSingleClaim("trustedForImpersonation");
			if (singleClaim2 == null)
			{
				return false;
			}
		}
		bool result = false;
		if (!bool.TryParse(singleClaim2.Value, out result))
		{
			return false;
		}
		return result;
	}

	internal static bool IsAppAssertedUserV1(ReadOnlyCollection<JsonWebTokenClaim> claims)
	{
		if (claims == null)
		{
			return false;
		}
		JsonWebTokenClaim singleClaim = claims.GetSingleClaim("ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("app_asserted_user_v1", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsAppOnlyProofToken(ReadOnlyCollection<JsonWebTokenClaim> claims)
	{
		if (claims == null)
		{
			return false;
		}
		JsonWebTokenClaim singleClaim = claims.GetSingleClaim("ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("apponlyprooftoken", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsActorToken(JsonWebSecurityToken accessToken)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(592998553u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "accessToken", accessToken);
		foreach (JsonWebTokenClaim claim in accessToken.Claims)
		{
			if (claim.ClaimType.Equals("trustedfordelegation"))
			{
				return claim.Value.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			if (claim.ClaimType.Equals(SPServerToServerProtocolConstants.IdentityTypeClaimType))
			{
				return claim.Value.Equals(SPServerToServerProtocolConstants.IdentityTypeClaimValueApp, StringComparison.OrdinalIgnoreCase);
			}
		}
		return false;
	}

	internal static bool IsUserToken(JsonWebSecurityToken accessToken)
	{
		List<string> list = new List<string>();
		list.Add("upn");
		list.Add("smtp");
		list.Add("sip");
		list.Add("puid");
		list.Add(SPServerToServerProtocolConstants.AltsecId);
		list.Add(SPServerToServerProtocolConstants.UserGivenName);
		list.Add(SPServerToServerProtocolConstants.UniqueName);
		list.Add(SPServerToServerProtocolConstants.Email);
		list.Add(SPServerToServerProtocolConstants.UserDisplayName);
		List<string> list2 = list;
		foreach (JsonWebTokenClaim claim in accessToken.Claims)
		{
			if (list2.Contains(claim.ClaimType))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsLoopbackToken(ReadOnlyCollection<JsonWebTokenClaim> claims)
	{
		if (claims == null)
		{
			return false;
		}
		JsonWebTokenClaim singleClaim = claims.GetSingleClaim("isloopback");
		if (singleClaim == null)
		{
			return false;
		}
		if (!bool.TryParse(singleClaim.Value, out var result))
		{
			ULS.SendTraceTag(23393183u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "SPJsonWebSecurityBaseTokenHandler: Unable to parse isLoopbackToken claim value.");
			return false;
		}
		return result;
	}

	internal static bool IsServiceAssertedAppV1(ReadOnlyCollection<JsonWebTokenClaim> claims)
	{
		if (claims == null)
		{
			return false;
		}
		JsonWebTokenClaim singleClaim = claims.GetSingleClaim("ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("service_asserted_app_v1", StringComparison.OrdinalIgnoreCase);
	}

	public static string GetTokenSignature(JsonWebSecurityToken jwtToken)
	{
		if (jwtToken == null)
		{
			ULS.SendTraceTag(6620169u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The jwtToken is null.");
			throw new ArgumentNullException("jwtToken");
		}
		if (!jwtToken.CanWriteSourceData)
		{
			ULS.SendTraceTag(1857114u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "SPJsonWebSecurityBaseTokenHandler: JsonWebSecurityToken doesn't have a signature.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NullBootstrapToken", new object[0]));
		}
		string text = jwtToken.WriteSourceData();
		string text2 = text.Substring(text.LastIndexOf('.') + 1);
		if (string.IsNullOrWhiteSpace(text2))
		{
			if (jwtToken.ActorToken != null)
			{
				text2 = GetTokenSignature(jwtToken.ActorToken);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(jwtToken.Audience);
				stringBuilder.Append(',');
				stringBuilder.Append(((SecurityToken)(object)jwtToken).ValidFrom.ToFileTimeUtc());
				stringBuilder.Append(',');
				stringBuilder.Append(((SecurityToken)(object)jwtToken).ValidTo.ToFileTimeUtc());
				stringBuilder.Append(',');
				foreach (JsonWebTokenClaim claim in jwtToken.Claims)
				{
					stringBuilder.Append(claim.Value);
					stringBuilder.Append(',');
				}
				return string.Concat(stringBuilder, text2);
			}
			ULS.SendTraceTag(1857115u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "SPJsonWebSecurityBaseTokenHandler: BootstrapToken doesn't have a signature.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NullBootstrapToken", new object[0]));
		}
		return text2;
	}

	private string GetIssuerNameFromIssuerToken(JsonWebSecurityToken token)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (token == null)
		{
			ULS.SendTraceTag(6620170u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		string text = ((SecurityTokenHandler)this).Configuration.IssuerNameRegistry.GetIssuerName(token.IssuerToken, token.Issuer);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(2142691u, (ULSCatBase)(object)Category, (ULSTraceLevel)20, "Could not find a match for the json token issuer in the issuer registry. IssuerRegistryType: '{0}', TokenIssuerName: '{1}'.", new object[2]
			{
				((object)((SecurityTokenHandler)this).Configuration.IssuerNameRegistry).GetType(),
				token.Issuer
			});
			throw new SPIssuerNameAndNameIdMismatchException();
		}
		if ("SharePoint".Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(2142720u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Found a match for the json token issuer which is the local farm. IssuerRegistryType: '{0}', TokenIssuerName: '{1}'.", new object[2]
			{
				((object)((SecurityTokenHandler)this).Configuration.IssuerNameRegistry).GetType(),
				token.Issuer
			});
			text = SPApplicationPrincipalName.SharePointApplicationName;
		}
		else
		{
			ULS.SendTraceTag(8176013u, (ULSCatBase)(object)Category, (ULSTraceLevel)100, "Found a match for the json token issuer. IssuerRegistryType: '{0}', TokenIssuerName: '{1}', IssuerName: '{2}'.", new object[3]
			{
				((object)((SecurityTokenHandler)this).Configuration.IssuerNameRegistry).GetType(),
				token.Issuer,
				text
			});
		}
		return text;
	}

	private static JsonWebSecurityTokenRequirement GetJsonWebSecurityTokenRequirement(SPJsonWebSecurityTokenHandlerMode mode)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		JsonWebSecurityTokenRequirement val = null;
		switch (mode)
		{
		case SPJsonWebSecurityTokenHandlerMode.OAuth2Point0:
		{
			JsonWebSecurityTokenRequirement val3 = new JsonWebSecurityTokenRequirement();
			val3.AllowActorToken = true;
			return val3;
		}
		case SPJsonWebSecurityTokenHandlerMode.OpenIdConnect:
		{
			JsonWebSecurityTokenRequirement val2 = new JsonWebSecurityTokenRequirement();
			val2.AllowActorToken = false;
			return val2;
		}
		default:
			ULS.SendTraceTag(18358873u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The mode is unsupported. Mode: '{0}'.", new object[1] { mode });
			throw new ArgumentOutOfRangeException("mode");
		}
	}

	public static string GetTenantIdentifier(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(8426325u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token is null.");
			throw new ArgumentNullException("token");
		}
		if (token.Claims == null)
		{
			ULS.SendTraceTag(8426326u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "The token's Claims property is null.");
			throw new InvalidOperationException("token");
		}
		string text = null;
		JsonWebTokenClaim singleClaim = token.Claims.GetSingleClaim("tid");
		if (singleClaim == null)
		{
			ULS.SendTraceTag(8426327u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "No tenant id claim.");
			return null;
		}
		if (string.IsNullOrEmpty(singleClaim.Value))
		{
			ULS.SendTraceTag(8426328u, (ULSCatBase)(object)Category, (ULSTraceLevel)50, "The tenant id claim value is null or empty.");
			return null;
		}
		return singleClaim.Value;
	}

	protected override SecurityToken VerifySignature(string signingInput, string signature, string signatureAlgorithm, SecurityToken signingToken)
	{
		SecurityToken securityToken = null;
		try
		{
			securityToken = ((JsonWebSecurityTokenHandler)this).VerifySignature(signingInput, signature, signatureAlgorithm, signingToken);
			if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat() && signingToken is SPHashedProofSecretSecurityToken && securityToken is BinarySecretSecurityToken)
			{
				securityToken = signingToken as SPHashedProofSecretSecurityToken;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24143938u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Failed to validate the token signature. Exception: '{0}'.", new object[1] { ex });
			throw;
		}
		return securityToken;
	}

	protected override SecurityKeyIdentifier GetSigningKeyIdentifier(IDictionary<string, string> header, IDictionary<string, string> payload)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24143947u), Category, "header", header);
		SecurityKeyIdentifier securityKeyIdentifier = null;
		try
		{
			byte[] keyForHashedProofToken;
			if (!SPClaimsUtility.IsEnableOldHashedProofTokenFormat() && payload.TryGetValue("ver", out var value) && string.Equals(value, SPServerToServerProtocolConstants.HashedProofToken, StringComparison.OrdinalIgnoreCase) && (keyForHashedProofToken = m_SymmetricKeyStore.GetKeyForHashedProofToken(header, payload)) != null)
			{
				return new SecurityKeyIdentifier(new SPHashedProofSecretKeyIdentifierClause(keyForHashedProofToken));
			}
			return ((JsonWebSecurityTokenHandler)this).GetSigningKeyIdentifier(header, payload);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24143948u, (ULSCatBase)(object)Category, (ULSTraceLevel)10, "Failed to get signature key identifier. Exception: '{0}'.", new object[1] { ex });
			throw;
		}
	}
}
