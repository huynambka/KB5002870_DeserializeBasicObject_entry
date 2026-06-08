using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.ApplicationServices;

internal sealed class SPApplicationContextTokenCacheKey
{
	private string _value;

	public IEnumerable<Claim> UserIdentifiers { get; private set; }

	public string Realm { get; private set; }

	public OAuth2EndpointIdentity ApplicationEndPoint { get; private set; }

	public string Value
	{
		get
		{
			if (string.IsNullOrEmpty(_value))
			{
				_value = GenerateCacheKey();
			}
			return _value;
		}
	}

	internal string DiagnosticString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Claim userIdentifier in UserIdentifiers)
			{
				stringBuilder.AppendFormat("[userIdentifier: {0}],", userIdentifier.Value);
			}
			stringBuilder.AppendFormat("[appEndPoint: {0}], [Realm: {1}]", ApplicationEndPoint.ToString(), Realm);
			stringBuilder.AppendFormat("[cacheKey: {0}]", ToString());
			return stringBuilder.ToString();
		}
	}

	public SPApplicationContextTokenCacheKey(SPServiceContext serviceContext, SPIdentityContext userIdentity, OAuth2EndpointIdentity applicationEndPoint)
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
		UserIdentifiers = userIdentity.GetUserDelegationCreationClaims();
		ApplicationEndPoint = applicationEndPoint;
		Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
	}

	internal SPApplicationContextTokenCacheKey(SPServiceContext serviceContext, IEnumerable<Claim> userIdentifiers, OAuth2EndpointIdentity applicationEndPoint)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (userIdentifiers == null)
		{
			throw new ArgumentNullException("userIdentifiers");
		}
		if (null == applicationEndPoint)
		{
			throw new ArgumentNullException("applicationEndPoint");
		}
		UserIdentifiers = userIdentifiers;
		ApplicationEndPoint = applicationEndPoint;
		Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
	}

	public override string ToString()
	{
		return Value;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	private string GenerateCacheKey()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Claim userIdentifier in UserIdentifiers)
		{
			stringBuilder.AppendFormat("{0},", userIdentifier.Value);
		}
		stringBuilder.AppendFormat("{0},{1}", ApplicationEndPoint.ToString(), Realm);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(2142721u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPContextTokenCacheKey.GenerateCacheKey: Hashing:'{0}'", text);
		byte[] array;
		using (HashAlgorithm hashAlgorithm = new SHA256Managed())
		{
			array = Encoding.UTF8.GetBytes(text);
			array = hashAlgorithm.ComputeHash(array);
		}
		text = Convert.ToBase64String(array);
		ULS.SendTraceTag(2142722u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPContextTokenCacheKey.GenerateCacheKey: Hash result: '{0}'", text);
		return text;
	}
}
