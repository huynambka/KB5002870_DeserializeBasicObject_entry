using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPApplicationContext
{
	private Uri _securityTokenServiceUri;

	private SPApplicationContextTokenCacheKey _cacheKey;

	private SPApplicationContextTokenCacheKey _nextCacheKey;

	private string _scope;

	private SPServiceContext _serviceContext;

	private SPIdentityContext _userIdentity;

	private OAuth2EndpointIdentity _applicationEndPoint;

	public string CacheKey => _cacheKey.ToString();

	public string NextCacheKey
	{
		get
		{
			string result = null;
			if (_nextCacheKey != null)
			{
				result = _nextCacheKey.ToString();
			}
			return result;
		}
	}

	public string SecurityTokenServiceUri
	{
		get
		{
			if (null != _securityTokenServiceUri)
			{
				return _securityTokenServiceUri.ToString();
			}
			return null;
		}
	}

	internal string DiagnosticString => string.Format(CultureInfo.InvariantCulture, "[STSUri: {0}], [CacheKey: {1}], [Scope: {2}]", new object[3]
	{
		(SecurityTokenServiceUri != null) ? SecurityTokenServiceUri : string.Empty,
		(_cacheKey != null) ? _cacheKey.DiagnosticString : string.Empty,
		(_scope != null) ? _scope : string.Empty
	});

	public SPApplicationContext(SPServiceContext serviceContext, SPIdentityContext userIdentity, OAuth2EndpointIdentity applicationEndPoint)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (userIdentity == null)
		{
			throw new ArgumentNullException("userIdentity");
		}
		if (null == applicationEndPoint)
		{
			throw new ArgumentNullException("applicationEndPoint");
		}
		_serviceContext = serviceContext;
		_userIdentity = userIdentity;
		_applicationEndPoint = applicationEndPoint;
		_securityTokenServiceUri = GetApplicationSecurityTokenServicesUri(serviceContext);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenMigrateOnPremSIDCacheKey))
		{
			ULS.SendTraceTag(6834400u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using cachekeys from AltNameId if available since AuthZenMigrateOnPremSIDCacheKey flight is ON.");
			SetCacheKeys();
		}
		else
		{
			ULS.SendTraceTag(6834401u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using cachekeys from NameId since AuthZenMigrateOnPremSIDCacheKey flight is OFF.");
			_cacheKey = new SPApplicationContextTokenCacheKey(_serviceContext, _userIdentity.GetUserDelegationCreationClaims(), _applicationEndPoint);
		}
	}

	public SPApplicationContext(string scope)
	{
		_scope = scope;
	}

	private void SetCacheKeys()
	{
		IEnumerable<Claim> alternateNameIdentifierClaims = _userIdentity.GetAlternateNameIdentifierClaims();
		if (alternateNameIdentifierClaims.FirstOrDefault() != null)
		{
			_cacheKey = new SPApplicationContextTokenCacheKey(_serviceContext, alternateNameIdentifierClaims, _applicationEndPoint);
			_nextCacheKey = new SPApplicationContextTokenCacheKey(_serviceContext, _userIdentity.GetUserDelegationCreationClaims(), _applicationEndPoint);
		}
		else
		{
			_cacheKey = new SPApplicationContextTokenCacheKey(_serviceContext, _userIdentity.GetUserDelegationCreationClaims(), _applicationEndPoint);
		}
	}

	public string Serialize()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(this);
	}

	public IEnumerable<Claim> GetClaimsForContextAccessTokenRequest()
	{
		yield return new Claim("applicationContext", Serialize());
	}

	public IEnumerable<Claim> GetClaimsForImplicitFlowRequest()
	{
		if (_scope != null)
		{
			yield return new Claim("scope", _scope);
		}
	}

	public override string ToString()
	{
		return Serialize();
	}

	internal static Uri GetApplicationSecurityTokenServicesUri(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		SPSecurityTokenServiceConnectionInformation sPSecurityTokenServiceConnectionInformation = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(serviceContext);
		return sPSecurityTokenServiceConnectionInformation.S2SEndpointUri;
	}
}
