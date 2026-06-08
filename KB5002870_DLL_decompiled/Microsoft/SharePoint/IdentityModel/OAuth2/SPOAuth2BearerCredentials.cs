using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Claims;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPOAuth2BearerCredentials : OAuth2BearerCredentials
{
	private const string TokenTypeElementName = "typ";

	private const string IdentityKeyElementName = "idk";

	private const string IdentityProviderElementName = "idp";

	private const string ClientIdElementName = "cid";

	private const string RealmElementName = "rlm";

	private SPIdentityContext _identity;

	private string _clientId;

	private string _realm;

	private SPIssuerType _issuerType;

	private string _scopes;

	private string _roles;

	private SPIncomingOAuthIdentityType _identityType;

	private string _clientAppId;

	private bool _crossTenant;

	private bool _serviceAsserted;

	private bool _crossGeo;

	private bool _getResourceFrom401Challange;

	private string _resource;

	private static readonly Guid CrossGeoKillSwitch = new Guid("ee38097d-7357-4c38-8e6f-caa8a5ac0d22");

	private SPServiceContext _serviceContext;

	private bool _isM4ElevationBehaviorEnabled;

	private string ClientId => _clientId;

	private string Realm => _realm;

	public bool CrossTenant
	{
		get
		{
			return _crossTenant;
		}
		set
		{
			_crossTenant = value;
		}
	}

	public bool ServiceAsserted
	{
		get
		{
			return _serviceAsserted;
		}
		set
		{
			_serviceAsserted = value;
		}
	}

	public bool CrossGeo
	{
		get
		{
			return _crossGeo;
		}
		set
		{
			_crossGeo = value;
		}
	}

	private bool GetResourceFrom401Challange
	{
		get
		{
			return _getResourceFrom401Challange;
		}
		set
		{
			_getResourceFrom401Challange = value;
		}
	}

	private SPOAuth2BearerCredentials(SPServiceContext serviceContext, string clientId, string realm, SPIdentityContext identity)
		: this(serviceContext, clientId, realm, identity, SPIssuerType.ACS, null)
	{
	}

	private SPOAuth2BearerCredentials(SPServiceContext serviceContext, string clientId, string realm, SPIdentityContext identity, SPIssuerType issuerType, string scopes)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		_serviceContext = serviceContext;
		_identity = identity;
		_clientId = clientId;
		_realm = realm;
		_issuerType = issuerType;
		_scopes = scopes;
		_clientAppId = string.Empty;
		_roles = string.Empty;
		_identityType = SPIncomingOAuthIdentityType.NotSet;
		_crossTenant = false;
		_crossGeo = false;
		_getResourceFrom401Challange = false;
		_resource = null;
	}

	public static SPOAuth2BearerCredentials Create(SPIdentityContext identity)
	{
		return Create(identity, null, null);
	}

	public static SPOAuth2BearerCredentials Create(SPIdentityContext identity, string clientId, string realm)
	{
		SPOAuth2BearerCredentials sPOAuth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, clientId, realm, identity);
		sPOAuth2BearerCredentials._isM4ElevationBehaviorEnabled = true;
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2168397u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", sPOAuth2BearerCredentials.ToString());
		}
		return sPOAuth2BearerCredentials;
	}

	public static SPOAuth2BearerCredentials CreateESTSCredential(SPIdentityContext identity, string scopes)
	{
		return CreateESTSCredential(identity, scopes, null);
	}

	public static SPOAuth2BearerCredentials CreateESTSCredential(SPIdentityContext identity, string scopes, string realm)
	{
		SPOAuth2BearerCredentials sPOAuth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, null, realm, identity, SPIssuerType.ESTS, scopes);
		sPOAuth2BearerCredentials._isM4ElevationBehaviorEnabled = true;
		ULS.SendTraceTag(19224074u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Created OAuth2 bearer credentials for ESTS: realm: {0}, scopes: {1}", realm, scopes);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(19224075u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", sPOAuth2BearerCredentials.ToString());
		}
		return sPOAuth2BearerCredentials;
	}

	public static SPOAuth2BearerCredentials CreateESTSCredential()
	{
		SPOutgoingContext withoutCreating = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
		SPOAuth2BearerCredentials sPOAuth2BearerCredentials = null;
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(19224076u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Context is null.");
			sPOAuth2BearerCredentials = CreateESTSCredential(SPIdentityContext.Current, null, null);
		}
		else
		{
			sPOAuth2BearerCredentials = CreateESTSCredential(SPIdentityContext.Current, withoutCreating.ScpClaim, null);
			sPOAuth2BearerCredentials._clientAppId = withoutCreating.ClientAppId;
			sPOAuth2BearerCredentials._identityType = withoutCreating.IdentityType;
			sPOAuth2BearerCredentials._roles = withoutCreating.RoleClaim;
			ULS.SendTraceTag(19224077u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Context: ClientAppId = {0} IdentityType = {1} Scopes = {2} Roles = {3}", sPOAuth2BearerCredentials._clientAppId, sPOAuth2BearerCredentials._identityType.ToString(), sPOAuth2BearerCredentials._scopes, sPOAuth2BearerCredentials._roles);
		}
		return sPOAuth2BearerCredentials;
	}

	private string GetAcsBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
	{
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		if (!localOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(webRequest.RequestUri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			throw new SPException(SPResource.GetString("RequestRequiresSSL", webRequest.RequestUri.ToString()));
		}
		SPSecurityTokenServiceConnectionInformation stsInfo;
		HttpAuthenticationChallenge selectedChallenge;
		if (localOrThrow.HybridStsSelectionEnabled)
		{
			SelectTokenIssuer(challenges, out stsInfo, out selectedChallenge);
		}
		else
		{
			SelectTokenIssuerForBackwardCompatibility(challenges, out stsInfo, out selectedChallenge);
		}
		if (selectedChallenge == null)
		{
			return null;
		}
		OAuth2EndpointIdentity endpointIdentity = DiscoverEndpointIdentity(selectedChallenge, webRequest);
		SPOAuth2SecurityTokenType tokenType;
		IEnumerable<JsonWebTokenClaim> claims;
		if (_identity.IsElevated || (_isM4ElevationBehaviorEnabled && SPIdentityContext.IsThreadElevated) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthMakeSystemTenantAppOnly) && _identity.IsSystemTenant))
		{
			ULS.SendTraceTag(2168398u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using elevated OAuth2 bearer credentials.");
			if (CrossTenant)
			{
				ULS.SendTraceTag(20227226u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Making a Cross Tenant Call.");
				tokenType = SPOAuth2SecurityTokenType.CrossTenant;
				DiscoverClientProperties(selectedChallenge, webRequest);
			}
			else
			{
				tokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
			}
			claims = null;
		}
		else
		{
			ULS.SendTraceTag(2168399u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using delegated user OAuth2 bearer credentials.");
			tokenType = SPOAuth2SecurityTokenType.ApplicationAsUser;
			claims = _identity.GetOutboundS2SClaims();
		}
		string text = string.Empty;
		string text2 = string.Empty;
		if (CrossTenant)
		{
			text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(_serviceContext);
			ULS.SendTraceTag(20227227u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm: '{0}' Target Realm: '{1}'.", text, _realm);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20227228u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is null");
				throw new SPException("Home Realm is null.");
			}
			if (text.Equals(_realm, StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(20227229u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is equal to target realm. It's not allowed in cross tenant mode.");
				throw new SPException("Home Realm is equal to target realm. It's not allowed in cross tenant mode.");
			}
			if (null != webRequest.RequestUri)
			{
				text2 = webRequest.RequestUri.GetLeftPart(UriPartial.Authority);
			}
			ULS.SendTraceTag(20227230u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Audaince URL: '{0}'.", text2);
		}
		string text3 = SPOAuth2SecurityTokenManager.IssueBearerTokenString(_serviceContext, stsInfo, endpointIdentity, tokenType, claims, text, _realm, text2);
		try
		{
			string readableTokenString = SPOAuth2SecurityTokenManager.GetReadableTokenString(text3);
			ULS.SendTraceTag(19224078u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "OAuth Outgoing Token: {0}", readableTokenString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19224079u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Exception while decoding token: {0}", ex.ToString());
		}
		webRequest?.Headers.Remove(HttpRequestHeader.Authorization);
		return text3;
	}

	internal override string GetBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
	{
		if (_issuerType == SPIssuerType.ACS)
		{
			ULS.SendTraceTag(19224080u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Get ACS bearer token.");
			return GetAcsBearerToken(challenges, webRequest);
		}
		if (webRequest == null)
		{
			throw new ArgumentNullException("webRequest");
		}
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		if (!localOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(webRequest.RequestUri.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(19224081u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "OAuth request transport requirement failure.");
			throw new SPException(SPResource.GetString("RequestRequiresSSL", webRequest.RequestUri.ToString()));
		}
		SPTrustedSecurityTokenService providerByName = localOrThrow.TrustedSecurityTokenServices.GetProviderByName("EvoSTS-Trust");
		if (null == providerByName)
		{
			ULS.SendTraceTag(19224082u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "ESTS trusted issuer does not exist.");
			throw new InvalidOperationException("ESTS SPTrustedSecurityTokenService does not exist.");
		}
		Select401Challenge(challenges, providerByName, out var selectedChallenge);
		if (selectedChallenge == null)
		{
			ULS.SendTraceTag(19224083u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Fail to authenticate, 401 challenge is not selected.");
			return null;
		}
		DiscoverClientProperties(selectedChallenge, webRequest);
		ULS.SendTraceTag(19224084u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Realm being used is: {0}.", _realm);
		if (!VerifyHomeRealm(_serviceContext, _identity, _realm))
		{
			ULS.SendTraceTag(19224085u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Home realm and specified realm is not same.");
			throw new SPException("Home realm and specified realm is not same.");
		}
		string text = null;
		if (string.IsNullOrEmpty(_resource))
		{
			text = webRequest.RequestUri.GetLeftPart(UriPartial.Authority);
			ULS.SendTraceTag(19224086u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Resource found from httpWebRequest {0}.", text);
		}
		else
		{
			text = _resource;
			ULS.SendTraceTag(21501956u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Resource found from 401 challange {0}.", text);
		}
		IEnumerable<Claim> claims;
		if (_identity.IsElevated || (_isM4ElevationBehaviorEnabled && SPIdentityContext.IsThreadElevated) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthMakeSystemTenantAppOnly) && _identity.IsSystemTenant))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenServiceAssertedAppV1ForOutgoing))
			{
				ULS.SendTraceTag(36533661u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IsAppOnly: '{0}', ScopesIsEmpty: '{1}', ClientAppIdIsEmpty: '{2}'.", _identityType == SPIncomingOAuthIdentityType.ApplicationOnly, string.IsNullOrEmpty(_scopes), string.IsNullOrEmpty(_clientAppId));
				if (ServiceAsserted)
				{
					ULS.SendTraceTag(36533662u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct Service Asserted App V1 for SP outgoing.");
					claims = GetServiceAssertedAppV1Claims();
				}
				else
				{
					ULS.SendTraceTag(36533663u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using elevated OAuth2 bearer credentials for ESTS.");
					claims = null;
				}
			}
			else
			{
				ULS.SendTraceTag(19224087u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using elevated OAuth2 bearer credentials for ESTS.");
				claims = null;
			}
		}
		else
		{
			ULS.SendTraceTag(19224088u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using delegated user OAuth2 bearer credentials for ESTS.");
			if (_identityType == SPIncomingOAuthIdentityType.ApplicationOnly)
			{
				if (!string.IsNullOrEmpty(_clientAppId))
				{
					ULS.SendTraceTag(19224089u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct Service Asserted App V1.");
					claims = GetServiceAssertedAppV1Claims();
				}
				else
				{
					ULS.SendTraceTag(19224090u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Client AppId is not set on outgoing token context, so use ESTS AppOnly.");
					claims = null;
				}
			}
			else
			{
				ULS.SendTraceTag(19224091u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct App Asserted User V1.");
				claims = GetAppAssertedUserV1Claims();
			}
		}
		string text2 = SPOAuth2SecurityTokenManager.IssueESTSBearerTokenString(providerByName, text, _realm, claims, webRequest);
		try
		{
			string readableTokenString = SPOAuth2SecurityTokenManager.GetReadableTokenString(text2);
			ULS.SendTraceTag(19224092u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "OAuth Outgoing Token: {0}", readableTokenString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19224093u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Exception while decoding token: {0}", ex.ToString());
		}
		webRequest?.Headers.Remove(HttpRequestHeader.Authorization);
		return text2;
	}

	private static bool VerifyHomeRealm(SPServiceContext serviceContext, SPIdentityContext identityContext, string realm)
	{
		if (null == serviceContext)
		{
			ULS.SendTraceTag(19224094u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "ServiceContext is null.");
			throw new ArgumentNullException("serviceContext");
		}
		string text = null;
		if (identityContext != null && identityContext.IsSystemTenant)
		{
			ULS.SendTraceTag(19224095u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Current SPIdentity is SystemTenant Identity: {0}.", identityContext.IsSystemTenant);
			text = SPFarm.LocalOrThrow.SystemTenantRealm;
			ULS.SendTraceTag(19224096u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Can retrieve system tenant realm for context: '{0}'. value: '{1}'", null != text, text);
		}
		else
		{
			text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		}
		if (text == null)
		{
			ULS.SendTraceTag(19224097u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is null");
			return false;
		}
		ULS.SendTraceTag(19224098u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm: '{0}'. Specified Realm: '{1}'", text, realm);
		return text.Equals(realm, StringComparison.InvariantCultureIgnoreCase);
	}

	internal IEnumerable<Claim> GetServiceAssertedAppV1Claims()
	{
		yield return new Claim("ver", "service_asserted_app_v1");
		yield return new Claim("tid", _realm);
		string value = string.Empty;
		if (!string.IsNullOrEmpty(_roles))
		{
			value = _roles;
		}
		yield return new Claim("roles", value);
		value = "00000003-0000-0ff1-ce00-000000000000";
		if (!string.IsNullOrEmpty(_clientAppId))
		{
			value = _clientAppId;
		}
		yield return new Claim("clientappid", value);
		yield return new Claim("appid", "00000003-0000-0ff1-ce00-000000000000");
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenServiceAssertedAppV1ForOutgoing))
		{
			value = string.Empty;
			if (!string.IsNullOrEmpty(_scopes) && string.IsNullOrEmpty(_roles))
			{
				value = CovertToJsonArray(_scopes);
			}
			yield return new Claim("roles", value);
		}
	}

	private static string CovertToJsonArray(string str)
	{
		if (string.IsNullOrWhiteSpace(str))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = str.Split(',');
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append("[");
				}
				else
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(text.Trim());
				stringBuilder.Append("\"");
			}
		}
		if (stringBuilder.Length != 0)
		{
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	internal IEnumerable<Claim> GetAppAssertedUserV1Claims()
	{
		if (_identity.IsAppOnly)
		{
			ULS.SendTraceTag(19224099u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Do not create outbound claims for app only identity.");
			throw new NotSupportedException("Do not know how to create outbound claims for app only identity");
		}
		if (_identity.IsElevated)
		{
			ULS.SendTraceTag(19224128u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Return no outbound claims for the elevated identity.");
			throw new NotSupportedException("Do not know how to create outbound claims for elevated identity");
		}
		if (_identity.IsSystemTenant)
		{
			ULS.SendTraceTag(19224129u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Return no outbound claims for the system tenant identity.");
			throw new NotSupportedException("Do not know how to create outbound claims for System Tenant");
		}
		if (!string.IsNullOrEmpty(_identity.UPN))
		{
			yield return new Claim("upn", _identity.UPN);
			if (!string.IsNullOrEmpty(_identity.NameId))
			{
				yield return new Claim("puid", _identity.NameId);
			}
			yield return new Claim("ver", "app_asserted_user_v1");
			yield return new Claim("tid", _realm);
			string value = string.Empty;
			if (!string.IsNullOrEmpty(_scopes))
			{
				value = _scopes;
			}
			yield return new Claim("scp", value);
			value = "00000003-0000-0ff1-ce00-000000000000";
			if (!string.IsNullOrEmpty(_clientAppId))
			{
				value = _clientAppId;
			}
			yield return new Claim("clientappid", value);
			yield return new Claim("appid", "00000003-0000-0ff1-ce00-000000000000");
			if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.IPAddressClaimForOAuthOutgoing, "02/04/2018", "SPPOP_IPAddressClaimForOAuthOutgoingKillSwitch"))
			{
				SPOutgoingContext reqCtx = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
				if (reqCtx != null && !string.IsNullOrWhiteSpace(reqCtx.IPAddress))
				{
					ULS.SendTraceTag(35774995u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add IP Address of user.");
					yield return new Claim(SPServerToServerProtocolConstants.IPAddressClaimType, reqCtx.IPAddress);
				}
			}
			yield break;
		}
		ULS.SendTraceTag(19224130u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "UPN value is null or empty.");
		throw new NotSupportedException("UPN is Null");
	}

	private void Select401Challenge(HttpAuthenticationChallenge[] challenges, SPTrustedSecurityTokenService trustedProvider, out HttpAuthenticationChallenge selectedChallenge)
	{
		selectedChallenge = null;
		if (challenges == null)
		{
			return;
		}
		foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
		{
			if (httpAuthenticationChallenge == null)
			{
				continue;
			}
			ULS.SendTraceTag(19224131u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "401 challenge is {0}.", httpAuthenticationChallenge.ToString());
			if (selectedChallenge == null)
			{
				selectedChallenge = httpAuthenticationChallenge;
			}
			foreach (string trustedIssuer in httpAuthenticationChallenge.TrustedIssuers)
			{
				if (SPTrustedIssuerComparer.Matches(trustedIssuer, trustedProvider.RegisteredIssuerName))
				{
					selectedChallenge = httpAuthenticationChallenge;
					return;
				}
			}
		}
		if (selectedChallenge == null)
		{
			ULS.SendTraceTag(19224132u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "No 401 challenge is selected.");
			return;
		}
		ULS.SendTraceTag(19224133u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Selected 401 challenge is {0}.", selectedChallenge.ToString());
	}

	private void SelectTokenIssuer(HttpAuthenticationChallenge[] challenges, out SPSecurityTokenServiceConnectionInformation stsInfo, out HttpAuthenticationChallenge selectedChallenge)
	{
		stsInfo = null;
		selectedChallenge = null;
		if (challenges == null)
		{
			return;
		}
		string nameIdentifier = SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;
		foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
		{
			if (httpAuthenticationChallenge == null)
			{
				continue;
			}
			if (selectedChallenge == null)
			{
				selectedChallenge = httpAuthenticationChallenge;
			}
			if (!SPKillSwitch.IsActivated(CrossGeoKillSwitch, "11/28/2017", "SPPOP_CrossGeoKillSwitch") && CrossGeo)
			{
				continue;
			}
			foreach (string trustedIssuer in httpAuthenticationChallenge.TrustedIssuers)
			{
				if (SPTrustedIssuerComparer.Matches(trustedIssuer, nameIdentifier))
				{
					selectedChallenge = httpAuthenticationChallenge;
					stsInfo = null;
					return;
				}
			}
		}
		if (!CrossTenant)
		{
			SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(_serviceContext, _identity, out stsInfo);
		}
	}

	private void DiscoverClientProperties(HttpAuthenticationChallenge challenge, WebRequest webRequest)
	{
		_realm = ResolveChallengeParameter(challenge, "realm", _realm);
		if (GetResourceFrom401Challange)
		{
			_resource = ResolveChallengeParameter(challenge, "resource", _resource);
		}
	}

	private OAuth2EndpointIdentity DiscoverEndpointIdentity(HttpAuthenticationChallenge challenge, WebRequest webRequest)
	{
		string realm = ResolveChallengeParameter(challenge, "realm", _realm);
		string clientId = ResolveChallengeParameter(challenge, "client_id", _clientId);
		return OAuth2EndpointIdentity.Create(realm, clientId, webRequest.RequestUri);
	}

	private static string ResolveChallengeParameter(HttpAuthenticationChallenge challenge, string parameterName, string specifiedValue)
	{
		string text = null;
		if (challenge != null)
		{
			text = challenge.GetParameter(parameterName);
		}
		if (string.IsNullOrWhiteSpace(specifiedValue))
		{
			if (text != null)
			{
				return text;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Authentication {0} value must be specified either in the request or in the challenge.", new object[1] { parameterName }));
		}
		if (string.IsNullOrWhiteSpace(text) || string.Compare(specifiedValue, text, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return specifiedValue;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The specified authentication {0} value '{1}' does not match the server authentication {0} value '{2}'.", new object[3] { parameterName, specifiedValue, text }));
	}

	public static SPOAuth2BearerCredentials Create()
	{
		return Create(null, null);
	}

	public static SPOAuth2BearerCredentials Create(string clientId, string realm)
	{
		SPOAuth2BearerCredentials sPOAuth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, clientId, realm, SPIdentityContext.Current);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1869529u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", sPOAuth2BearerCredentials.ToString());
		}
		return sPOAuth2BearerCredentials;
	}

	private void SelectTokenIssuerForBackwardCompatibility(HttpAuthenticationChallenge[] challenges, out SPSecurityTokenServiceConnectionInformation stsInfo, out HttpAuthenticationChallenge selectedChallenge)
	{
		stsInfo = null;
		selectedChallenge = null;
		foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
		{
			if (httpAuthenticationChallenge != null)
			{
				selectedChallenge = httpAuthenticationChallenge;
				break;
			}
		}
		if (!CrossTenant)
		{
			SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(_serviceContext, out stsInfo);
		}
	}

	public void WriteTo(Stream stream, IIdentityClaimsResolver resolver)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (resolver == null)
		{
			throw new ArgumentNullException("resolver");
		}
		ULS.SendTraceTag(1591302u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Serializing OAuth2 bearer credentials.");
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Serializing OAuth2 bearer credentials");
		try
		{
			SPOAuth2SecurityTokenType sPOAuth2SecurityTokenType = ((!_identity.IsElevated) ? SPOAuth2SecurityTokenType.ApplicationAsUser : SPOAuth2SecurityTokenType.ApplicationOnly);
			using XmlWriter xmlWriter = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, ownsStream: false);
			xmlWriter.WriteStartElement("root", null);
			xmlWriter.WriteAttributeString("type", "object");
			xmlWriter.WriteStartElement("typ");
			xmlWriter.WriteAttributeString("type", "number");
			xmlWriter.WriteValue((int)sPOAuth2SecurityTokenType);
			xmlWriter.WriteEndElement();
			if (SPOAuth2SecurityTokenType.ApplicationAsUser == sPOAuth2SecurityTokenType)
			{
				IEnumerable<Claim> identityResolverClaims = _identity.GetIdentityResolverClaims();
				byte[] identityKey = resolver.GetIdentityKey(identityResolverClaims);
				if (identityKey != null)
				{
					xmlWriter.WriteStartElement("idk");
					xmlWriter.WriteBase64(identityKey, 0, identityKey.Length);
					xmlWriter.WriteEndElement();
				}
			}
			if (ClientId != null)
			{
				xmlWriter.WriteElementString("cid", ClientId);
			}
			if (Realm != null)
			{
				xmlWriter.WriteElementString("rlm", Realm);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentials, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.SerializeOAuthS2SCredentialsLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentialsErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(1639771u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	public static SPOAuth2BearerCredentials ReadFrom(Stream stream, IIdentityClaimsResolver resolver)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (resolver == null)
		{
			throw new ArgumentNullException("resolver");
		}
		ULS.SendTraceTag(1591303u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Deserializing OAuth2 bearer credentials.");
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Deserializing OAuth2 bearer credentials");
		try
		{
			SPOAuth2SecurityTokenType sPOAuth2SecurityTokenType = SPOAuth2SecurityTokenType.Invalid;
			byte[] array = null;
			string clientId = null;
			string realm = null;
			using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(stream, Encoding.UTF8, XmlDictionaryReaderQuotas.Max, null))
			{
				xmlDictionaryReader.MoveToContent();
				while (!xmlDictionaryReader.EOF)
				{
					if (xmlDictionaryReader.NodeType == XmlNodeType.Element)
					{
						if (xmlDictionaryReader.LocalName == "typ")
						{
							sPOAuth2SecurityTokenType = (SPOAuth2SecurityTokenType)xmlDictionaryReader.ReadElementContentAsInt();
							continue;
						}
						if (xmlDictionaryReader.LocalName == "idk")
						{
							array = xmlDictionaryReader.ReadElementContentAsBase64();
							continue;
						}
						if (xmlDictionaryReader.LocalName == "cid")
						{
							clientId = xmlDictionaryReader.ReadElementContentAsString();
							continue;
						}
						if (xmlDictionaryReader.LocalName == "rlm")
						{
							realm = xmlDictionaryReader.ReadElementContentAsString();
							continue;
						}
					}
					xmlDictionaryReader.Read();
				}
			}
			IEnumerable<Claim> enumerable;
			switch (sPOAuth2SecurityTokenType)
			{
			case SPOAuth2SecurityTokenType.Invalid:
				throw new InvalidOperationException("Invalid credential type while reading credentials.");
			case SPOAuth2SecurityTokenType.ApplicationOnly:
				enumerable = null;
				break;
			case SPOAuth2SecurityTokenType.ApplicationAsUser:
				if (SPSecurity.ImpersonatingSelf)
				{
					sPOAuth2SecurityTokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
					enumerable = null;
					break;
				}
				if (array == null)
				{
					throw new InvalidOperationException("Invalid user identity key while reading credentials.");
				}
				enumerable = resolver.GetIdentityClaims(array);
				if (enumerable != null)
				{
					break;
				}
				throw new InvalidOperationException("No claims resolved from user identity key while reading credentials.");
			default:
				throw new NotSupportedException("Unsupported credential type while reading credentials.");
			}
			SPIdentityContext identity = SPIdentityContext.DoNotCallThisTemporaryApi(sPOAuth2SecurityTokenType, enumerable);
			SPOAuth2BearerCredentials result = new SPOAuth2BearerCredentials(SPServiceContext.Current, clientId, realm, identity);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentials, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.DeserializeOAuthS2SCredentialsLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			return result;
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentialsErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(1639772u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	public override string ToString()
	{
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, ownsStream: false))
			{
				xmlDictionaryWriter.WriteStartElement("root", null);
				xmlDictionaryWriter.WriteAttributeString("type", "object");
				if (_clientId != null)
				{
					xmlDictionaryWriter.WriteStartElement("clientId");
					xmlDictionaryWriter.WriteValue(_clientId);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (_realm != null)
				{
					xmlDictionaryWriter.WriteStartElement("realm");
					xmlDictionaryWriter.WriteValue(_realm);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (null != _serviceContext.SiteSubscriptionId && _serviceContext.SiteSubscriptionId != SPSiteSubscriptionIdentifier.Default)
				{
					xmlDictionaryWriter.WriteStartElement("siteSubscription");
					xmlDictionaryWriter.WriteValue(_serviceContext.SiteSubscriptionId.ToString());
					xmlDictionaryWriter.WriteEndElement();
				}
				IEnumerable<JsonWebTokenClaim> enumerable = null;
				if (!_identity.IsSystemTenant && !_identity.IsElevated && (!_isM4ElevationBehaviorEnabled || !SPIdentityContext.IsThreadElevated))
				{
					enumerable = _identity.GetOutboundS2SClaims();
				}
				if (_identity != null && enumerable != null)
				{
					xmlDictionaryWriter.WriteStartElement("claims");
					xmlDictionaryWriter.WriteAttributeString("type", "object");
					foreach (JsonWebTokenClaim item in enumerable)
					{
						xmlDictionaryWriter.WriteStartElement(item.ClaimType);
						xmlDictionaryWriter.WriteValue(item.Value);
						xmlDictionaryWriter.WriteEndElement();
					}
					xmlDictionaryWriter.WriteEndElement();
				}
				if (_isM4ElevationBehaviorEnabled)
				{
					xmlDictionaryWriter.WriteStartElement("_isM4ElevationBehaviorEnabled");
					xmlDictionaryWriter.WriteValue(_isM4ElevationBehaviorEnabled);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (!string.IsNullOrEmpty(_roles))
				{
					xmlDictionaryWriter.WriteStartElement("roles");
					xmlDictionaryWriter.WriteValue(_roles);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (!string.IsNullOrEmpty(_scopes))
				{
					xmlDictionaryWriter.WriteStartElement("scopes");
					xmlDictionaryWriter.WriteValue(_scopes);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (!string.IsNullOrEmpty(_clientAppId))
				{
					xmlDictionaryWriter.WriteStartElement("clientAppId");
					xmlDictionaryWriter.WriteValue(_clientAppId);
					xmlDictionaryWriter.WriteEndElement();
				}
				if (_identityType != SPIncomingOAuthIdentityType.NotSet)
				{
					xmlDictionaryWriter.WriteStartElement("IdentityType");
					xmlDictionaryWriter.WriteValue(_identityType.ToString());
					xmlDictionaryWriter.WriteEndElement();
				}
				xmlDictionaryWriter.WriteEndElement();
			}
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		catch (Exception)
		{
			return "Unkown Exception: Hit exception in ToString function, Ignoring exception.";
		}
	}
}
