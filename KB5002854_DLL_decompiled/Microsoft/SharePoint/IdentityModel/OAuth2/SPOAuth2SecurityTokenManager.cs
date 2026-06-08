using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Protocols.OAuth2;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IPAddressPolicy;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPOAuth2SecurityTokenManager
{
	private sealed class SPOAuth2SecurityTokenCacheKey
	{
		private string _nameIdentifier;

		private SPOAuth2SecurityTokenType _tokenType;

		private OAuth2EndpointIdentity _endpointIdentity;

		internal SPOAuth2SecurityTokenCacheKey(string nameIdentifier, SPOAuth2SecurityTokenType tokenType, OAuth2EndpointIdentity endpointIdentity)
		{
			if (nameIdentifier == null)
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (null == endpointIdentity)
			{
				throw new ArgumentNullException("endpointIdentity");
			}
			_nameIdentifier = string.Intern(nameIdentifier);
			_tokenType = tokenType;
			_endpointIdentity = endpointIdentity;
		}

		public override string ToString()
		{
			return _nameIdentifier + _tokenType.ToString() + _endpointIdentity.ToString();
		}

		public override int GetHashCode()
		{
			return _nameIdentifier.GetHashCode() ^ _tokenType.GetHashCode() ^ _endpointIdentity.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			SPOAuth2SecurityTokenCacheKey sPOAuth2SecurityTokenCacheKey = obj as SPOAuth2SecurityTokenCacheKey;
			if (sPOAuth2SecurityTokenCacheKey != null && _nameIdentifier == sPOAuth2SecurityTokenCacheKey._nameIdentifier && _tokenType == sPOAuth2SecurityTokenCacheKey._tokenType)
			{
				return _endpointIdentity == sPOAuth2SecurityTokenCacheKey._endpointIdentity;
			}
			return false;
		}

		public bool Equals(SPOAuth2SecurityTokenCacheKey other)
		{
			if (other != null && _nameIdentifier == other._nameIdentifier && _tokenType == other._tokenType)
			{
				return _endpointIdentity == other._endpointIdentity;
			}
			return false;
		}

		public static bool operator ==(SPOAuth2SecurityTokenCacheKey a, SPOAuth2SecurityTokenCacheKey b)
		{
			if (!object.ReferenceEquals(a, b))
			{
				if ((object)a != null && (object)b != null && a._nameIdentifier == b._nameIdentifier && a._tokenType == b._tokenType)
				{
					return a._endpointIdentity == b._endpointIdentity;
				}
				return false;
			}
			return true;
		}

		public static bool operator !=(SPOAuth2SecurityTokenCacheKey a, SPOAuth2SecurityTokenCacheKey b)
		{
			return !(a == b);
		}
	}

	internal sealed class RawSecurityToken : SecurityToken
	{
		private string _rawToken;

		private DateTime _validFrom;

		private DateTime _validTo;

		private string _correlationId;

		public override string Id
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override ReadOnlyCollection<SecurityKey> SecurityKeys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override DateTime ValidFrom => _validFrom;

		public override DateTime ValidTo => _validTo;

		public string Value => _rawToken;

		public string OriginalCorrelationId => _correlationId;

		public RawSecurityToken(string rawToken, DateTime validFrom, DateTime validTo)
		{
			_rawToken = rawToken;
			_validFrom = validFrom;
			_validTo = validTo;
			_correlationId = ULS.CorrelationGet().ToString("D");
		}
	}

	private static readonly Guid CachedAuthenticationRealmKillSwitch = new Guid("F7D95F1F-0575-48DD-888C-6B96CAB2234A");

	private static readonly Guid ESTSCacheKillSwitch = new Guid("6fb777bd-5db3-4e81-ad55-06708dc49e1f");

	private static readonly Guid TokenIssueTimerKillSwitch = new Guid("8280c81c-38dd-4b8c-88ff-fc5e6e265d65");

	private static readonly Guid ESTSAddToLocalCacheIfFoundinDCKillSwitch = new Guid("EFFCA548-1A4A-4F43-8478-0DAC939BF5D8");

	private static readonly Guid ESTSGenerateApplicationTokenCacheExpirationWindow = new Guid("0358EBDF-3925-4FDC-A38D-0B5B25475AE6");

	private static Guid LoggingKillSwitch = new Guid("37f1e21e-3549-4682-8ab7-3ecc3b0cd58b");

	private static readonly SPWeakReferenceMruCache<SPOAuth2SecurityTokenCacheKey, RawSecurityToken> s_ActorTokenCache = InitializeActorTokenCache();

	[ThreadStatic]
	private static Random rd;

	private static TimeSpan ApplicationTokenCacheExpirationWindow => SPSecurityTokenServiceManager.LocalOrThrow.ApplicationTokenCacheExpirationWindow;

	private static SPWeakReferenceMruCache<SPOAuth2SecurityTokenCacheKey, RawSecurityToken> InitializeActorTokenCache()
	{
		return new SPWeakReferenceMruCache<SPOAuth2SecurityTokenCacheKey, RawSecurityToken>("OAuth2ActorTokenCache", SPSecurityTokenServiceManager.LocalOrThrow.MinApplicationTokenCacheItems, SPSecurityTokenServiceManager.LocalOrThrow.MaxApplicationTokenCacheItems);
	}

	private static string GetTokenIssuerNameForBackwardCompatibility(SPServiceContext serviceContext)
	{
		string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		if (localOrThrow.PidEnabled)
		{
			if (text == null)
			{
				return "00000003-0000-0ff1-ce00-000000000000";
			}
			return "00000003-0000-0ff1-ce00-000000000000@" + text;
		}
		if (text == null)
		{
			return "microsoft.sharepoint";
		}
		return "microsoft.sharepoint@" + text;
	}

	internal static string IssueESTSBearerTokenString(SPTrustedSecurityTokenService trustedProvider, string resource, string realm, IEnumerable<Claim> claims, WebRequest webRequest)
	{
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected O, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		if (string.IsNullOrEmpty(resource))
		{
			throw new ArgumentNullException("resource");
		}
		if (string.IsNullOrEmpty(realm))
		{
			throw new ArgumentNullException("realm");
		}
		if (null == trustedProvider)
		{
			throw new ArgumentNullException("trustedProvider");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/", new object[2]
		{
			trustedProvider.AuthorizationEndPointUri.GetLeftPart(UriPartial.Authority),
			realm
		});
		ULS.SendTraceTag(19224134u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Sending OAuth request to ESTS endpoint {0}.", text);
		string empty = string.Empty;
		DateTime validTo;
		if (!SPKillSwitch.IsActivated(ESTSCacheKillSwitch, "05/31/2017", "SPPOP_ESTSTokenCacheFeature"))
		{
			if (!SPKillSwitch.IsActivated(TokenIssueTimerKillSwitch, "09/05/2017", "SPPOP_TokenIssueTimerFeature"))
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				RawSecurityToken rawSecurityToken = IssueEstsToken(text, resource);
				stopwatch.Stop();
				webRequest?.Headers.Add("Auth-Token-Time", stopwatch.ElapsedMilliseconds.ToString());
				empty = rawSecurityToken.Value;
				validTo = rawSecurityToken.ValidTo;
			}
			else
			{
				RawSecurityToken rawSecurityToken2 = IssueEstsToken(text, resource);
				empty = rawSecurityToken2.Value;
				validTo = rawSecurityToken2.ValidTo;
			}
		}
		else
		{
			RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
			requestApplicationSecurityToken.RequestType = "ests/issue";
			requestApplicationSecurityToken.AppliesTo = text;
			requestApplicationSecurityToken.ApplicationContext = resource;
			RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
			ULS.SendTraceTag(19273044u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request ESTS Issued Token.");
			RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
			string empty2 = string.Empty;
			if (requestApplicationSecurityTokenResponse == null)
			{
				empty2 = "Response from Issued ESTS token is null.";
				ULS.SendTraceTag(19273045u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "{0}.", empty2);
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { empty2 }));
			}
			if (string.IsNullOrEmpty(requestApplicationSecurityTokenResponse.RawToken))
			{
				empty2 = "ESTS token response has empty raw token.";
				ULS.SendTraceTag(19273046u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "{0}.", empty2);
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { empty2 }));
			}
			empty = requestApplicationSecurityTokenResponse.RawToken;
			validTo = requestApplicationSecurityTokenResponse.ValidTo;
		}
		if (claims == null)
		{
			ULS.SendTraceTag(19224140u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Claims are null, so returing ESTS AppOnly token.");
			return empty;
		}
		List<Claim> list = GenerateClaims(empty, claims);
		list.Add(new Claim("exp", ToUnixTime(validTo).ToString()));
		string text2 = "00000003-0000-0ff1-ce00-000000000000";
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[2] { text2, realm });
		ULS.SendTraceTag(19224141u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Trying to build outer STS token.");
		JwtSecurityToken token = new JwtSecurityToken(text3, resource, (IEnumerable<Claim>)list, (DateTime?)DateTime.UtcNow, (DateTime?)null, (SigningCredentials)null);
		return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)token);
	}

	private static RawSecurityToken IssueEstsToken(string evoEndPoint, string resource)
	{
		ULS.SendTraceTag(23352527u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issue ESTS token");
		using (new SPMonitoredScope("Get ESTS token"))
		{
			OAuth2EndpointIdentity endpointIdentity = OAuth2EndpointIdentity.Create(null, null, new Uri(resource));
			SPOAuth2SecurityTokenType tokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
			SPOAuth2SecurityTokenCacheKey sPOAuth2SecurityTokenCacheKey = new SPOAuth2SecurityTokenCacheKey(evoEndPoint, tokenType, endpointIdentity);
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthTokenDistributedCache);
			if (s_ActorTokenCache.TryGetValue(sPOAuth2SecurityTokenCacheKey, out var value))
			{
				ULS.SendTraceTag(23352528u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}'.", value.OriginalCorrelationId);
			}
			else if (flag && SPOAuthTokenDistributedCache.GetCacheObject(sPOAuth2SecurityTokenCacheKey.ToString(), out value))
			{
				ULS.SendTraceTag(24446929u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}' Cache Key: '{1}'.", value.OriginalCorrelationId, sPOAuth2SecurityTokenCacheKey.ToString());
				if (!SPKillSwitch.IsActivated(ESTSAddToLocalCacheIfFoundinDCKillSwitch, "01/09/2018", "ESTSAddToLocalCacheIfFoundinDCKillSwitch"))
				{
					s_ActorTokenCache.Add(sPOAuth2SecurityTokenCacheKey, value, RandomCacheExpirationTime(value.ValidTo, ApplicationTokenCacheExpirationWindow));
				}
			}
			else
			{
				ULS.SendTraceTag(23352529u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "ESTS token not found in Cache.");
				RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
				requestApplicationSecurityToken.RequestType = "ests/issue";
				requestApplicationSecurityToken.AppliesTo = evoEndPoint;
				requestApplicationSecurityToken.ApplicationContext = resource;
				RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
				ULS.SendTraceTag(23352530u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request ESTS Issued Token.");
				RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
				string empty = string.Empty;
				if (requestApplicationSecurityTokenResponse == null)
				{
					empty = "Response from Issued ESTS token is null.";
					ULS.SendTraceTag(23352531u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "{0}.", empty);
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { empty }));
				}
				if (string.IsNullOrEmpty(requestApplicationSecurityTokenResponse.RawToken))
				{
					empty = "ESTS token response has empty raw token.";
					ULS.SendTraceTag(23352532u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "{0}.", empty);
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { empty }));
				}
				value = new RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
				s_ActorTokenCache.Add(sPOAuth2SecurityTokenCacheKey, value, RandomCacheExpirationTime(value.ValidTo, ApplicationTokenCacheExpirationWindow));
				if (flag)
				{
					ULS.SendTraceTag(24446930u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add item in Distributed Cache.");
					SPOAuthTokenDistributedCache.TryPut(sPOAuth2SecurityTokenCacheKey.ToString(), value, value.ValidTo - ApplicationTokenCacheExpirationWindow);
				}
			}
			return value;
		}
	}

	private static DateTime RandomCacheExpirationTime(DateTime validTo, TimeSpan expirationWindow)
	{
		if (!SPKillSwitch.IsActivated(ESTSGenerateApplicationTokenCacheExpirationWindow, "01/09/2018", "ESTSGenerateApplicationTokenCacheExpirationWindow"))
		{
			try
			{
				long num = expirationWindow.Ticks / 2;
				long num2 = RandomLong(num);
				expirationWindow = new TimeSpan(num2 + num);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34939026u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Failure generating new ExpirationTime : {0}", ex.Message);
			}
		}
		return validTo - expirationWindow;
	}

	private static long RandomLong(long max)
	{
		byte[] array = new byte[8];
		if (rd == null)
		{
			rd = new Random(Guid.NewGuid().GetHashCode());
		}
		rd.NextBytes(array);
		long num = BitConverter.ToInt64(array, 0);
		return Math.Abs(num % max);
	}

	private static long ToUnixTime(DateTime date)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return Convert.ToInt64((date - dateTime).TotalSeconds);
	}

	private static List<Claim> GenerateClaims(string actorToken, IEnumerable<Claim> outerClaims)
	{
		List<Claim> list = new List<Claim>();
		list.Add(new Claim("actortoken", actorToken));
		list.AddRange(outerClaims.Select((Claim c) => new Claim(c.Type, c.Value)));
		return list;
	}

	public static string GetReadableTokenString(string token)
	{
		string[] array = new string[4] { "family_name", "given_name", "name", "upn" };
		if (string.IsNullOrEmpty(token))
		{
			return token;
		}
		try
		{
			string[] array2 = token.Split('.');
			string arg = array2[0];
			string arg2 = array2[1];
			Dictionary<string, object> value = DeserializeFromJson(SPBase64UrlEncoder.Decode(arg));
			Dictionary<string, object> dictionary = DeserializeFromJson(SPBase64UrlEncoder.Decode(arg2));
			object value2 = null;
			if (dictionary.TryGetValue(SPServerToServerProtocolConstants.ActorTokenClaimType, out value2))
			{
				dictionary[SPServerToServerProtocolConstants.ActorTokenClaimType] = "...";
			}
			string[] array3 = array;
			foreach (string key in array3)
			{
				object value3 = null;
				if (dictionary.TryGetValue(key, out value3))
				{
					string text = value3 as string;
					text = "<name>" + text + "</name>";
					dictionary.Remove(key);
					dictionary.Add(key, text);
				}
			}
			string text2 = SerializeToJson(dictionary);
			text2 = text2.Replace("\\u003c", "<");
			text2 = text2.Replace("\\u003e", ">");
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				SerializeToJson(value),
				text2
			});
			if (value2 == null)
			{
				return text3;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}; actor: {1}", new object[2]
			{
				text3,
				GetReadableTokenString(value2 as string)
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19224142u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAuthenticationModule: GetReadableTokenString throw unexpected exception: {0}", ex.ToString());
			return token;
		}
	}

	private static Dictionary<string, object> DeserializeFromJson(string value)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Deserialize<Dictionary<string, object>>(value);
	}

	private static string SerializeToJson(object value)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return javaScriptSerializer.Serialize(value);
	}

	internal static string IssueBearerTokenString(SPServiceContext serviceContext, SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, IEnumerable<JsonWebTokenClaim> claims, string homeRealm, string targetRealm, string audianceUrl)
	{
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		if (null == endpointIdentity)
		{
			throw new ArgumentNullException("endpointIdentity");
		}
		if (tokenType == SPOAuth2SecurityTokenType.CrossTenant)
		{
			ULS.SendTraceTag(20227231u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "This is cross tenant call, validate input parameters.");
			if (string.IsNullOrEmpty(homeRealm))
			{
				throw new ArgumentNullException("homeRealm");
			}
			if (string.IsNullOrEmpty(targetRealm))
			{
				throw new ArgumentNullException("targetRealm");
			}
			if (string.IsNullOrEmpty(audianceUrl))
			{
				throw new ArgumentNullException("audianceUrl");
			}
		}
		ULS.SendTraceTag(1591304u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing OAuth2 S2S token for identity '{0}'. tokenType: {1}", endpointIdentity, (int)tokenType);
		string text = ((stsInfo != null) ? stsInfo.ClientNameIdentifier : ((!SPSecurityTokenServiceManager.LocalOrThrow.HybridStsSelectionEnabled) ? GetTokenIssuerNameForBackwardCompatibility(serviceContext) : SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier));
		string text2;
		switch (tokenType)
		{
		case SPOAuth2SecurityTokenType.ApplicationOnly:
		case SPOAuth2SecurityTokenType.CrossTenant:
			try
			{
				using (new SPPerformanceCounterMonitoredScope(PCID.IssueOAuthS2SApplicationOnlyTokenLatency, "Auth.SPOAuth2SecurityTokenManager.IssueS2SAppToken"))
				{
					RawSecurityToken rawBearerToken2 = GetRawBearerToken(text, stsInfo, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
					text2 = rawBearerToken2.Value;
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SApplicationOnlyToken, 1L);
				}
			}
			catch (Exception ex3)
			{
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SApplicationOnlyTokenErrors, 1L);
				if (!(ex3 is ThreadAbortException))
				{
					ULS.SendExceptionTag(1623499u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex3);
				}
				throw;
			}
			break;
		case SPOAuth2SecurityTokenType.ApplicationAsUser:
			try
			{
				using (new SPPerformanceCounterMonitoredScope(PCID.IssueOAuthS2SUserDelegationTokenLatency, "Auth.SPOAuth2SecurityTokenManager.IssueUserDelegationAppToken"))
				{
					RawSecurityToken rawBearerToken = GetRawBearerToken(text, stsInfo, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
					List<JsonWebTokenClaim> list = ((claims == null) ? new List<JsonWebTokenClaim>() : new List<JsonWebTokenClaim>(claims));
					list.Add(new JsonWebTokenClaim("actortoken", rawBearerToken.Value));
					JsonWebSecurityToken val = new JsonWebSecurityToken(text, endpointIdentity.ToString(), rawBearerToken.ValidFrom, rawBearerToken.ValidTo, (IEnumerable<JsonWebTokenClaim>)list);
					JsonWebSecurityTokenHandler val2 = new JsonWebSecurityTokenHandler();
					text2 = val2.WriteTokenAsString((SecurityToken)(object)val);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SUserDelegationToken, 1L);
				}
			}
			catch (Exception ex2)
			{
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SUserDelegationTokenErrors, 1L);
				if (!(ex2 is ThreadAbortException))
				{
					ULS.SendExceptionTag(1623500u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
				}
				throw;
			}
			break;
		default:
		{
			Exception ex = new NotSupportedException("Unsupported token type requested.");
			ULS.SendExceptionTag(1623501u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			throw ex;
		}
		}
		ULS.SendTraceTag(1869535u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 S2S Bearer Token: {0}", GetCompactJwtDisplayString(text2));
		return text2;
	}

	private static RawSecurityToken GetRawBearerToken(string nameIdentifier, SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, string homeRealm, string targetRealm, string audianceUrl)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (null == endpointIdentity)
		{
			throw new ArgumentNullException("endpointIdentity");
		}
		ULS.SendTraceTag(1591306u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting OAuth2 actor token for identity '{0}'.", endpointIdentity);
		using (new SPMonitoredScope("Get OAuth2 actor token"))
		{
			SPOAuth2SecurityTokenCacheKey key = new SPOAuth2SecurityTokenCacheKey(nameIdentifier, tokenType, endpointIdentity);
			if (s_ActorTokenCache.TryGetValue(key, out var value))
			{
				ULS.SendTraceTag(2185035u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}'.", value.OriginalCorrelationId);
			}
			else
			{
				if (stsInfo == null)
				{
					ULS.SendTraceTag(20227232u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "StsInfo is null, Get self Issue token");
					value = RequestRawSelfIssuedToken(nameIdentifier, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
				}
				else
				{
					value = RequestRawOAuthToken(stsInfo, endpointIdentity);
				}
				s_ActorTokenCache.Add(key, value, value.ValidTo - ApplicationTokenCacheExpirationWindow);
			}
			return value;
		}
	}

	private static RawSecurityToken RequestRawSelfIssuedToken(string nameIdentifier, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, string homeRealm, string targetRealm, string audianceUrl)
	{
		if (null == endpointIdentity)
		{
			throw new ArgumentNullException("endpointIdentity");
		}
		string text = endpointIdentity.ToString();
		string text2;
		switch (tokenType)
		{
		case SPOAuth2SecurityTokenType.ApplicationAsUser:
			text2 = "delegation/issue";
			break;
		case SPOAuth2SecurityTokenType.ApplicationOnly:
			text2 = "application/issue";
			break;
		case SPOAuth2SecurityTokenType.CrossTenant:
			text2 = "crosstenant/issue";
			text = audianceUrl;
			nameIdentifier = "00000003-0000-0ff1-ce00-000000000000@" + targetRealm;
			ULS.SendTraceTag(20227233u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Type: '{0}' Applies To: '{1}' Name Identifier: '{2}'.", text2, text, nameIdentifier);
			break;
		default:
			throw new ArgumentOutOfRangeException("tokenType", (int)tokenType, "Invalid token type specified.");
		}
		RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
		requestApplicationSecurityToken.RequestType = text2;
		requestApplicationSecurityToken.NameId = nameIdentifier;
		requestApplicationSecurityToken.AppliesTo = text;
		requestApplicationSecurityToken.HomeRealm = homeRealm;
		requestApplicationSecurityToken.TargetRealm = targetRealm;
		RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
		RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
		return new RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
	}

	private static RawSecurityToken RequestRawOAuthToken(SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity)
	{
		if (stsInfo == null)
		{
			throw new ArgumentNullException("stsInfo");
		}
		if (null == endpointIdentity)
		{
			throw new ArgumentNullException("endpointIdentity");
		}
		SecurityToken securityToken = RequestAuthenticatorToken(stsInfo, stsInfo.S2SEndpointUri);
		OAuth2AccessTokenRequest request = OAuth2MessageFactory.CreateAccessTokenRequestWithAssertion(securityToken, endpointIdentity.ToString());
		OAuth2AccessTokenResponse val = SPOAuth2Client.RequestOAuthToken(stsInfo.S2SEndpointUri, request);
		DateTime notBefore = val.NotBefore;
		DateTime expiresOn = val.ExpiresOn;
		return new RawSecurityToken(val.AccessToken, notBefore, expiresOn);
	}

	internal static SecurityToken GetAuthenticatorToken(SPServiceContext serviceContext, Uri targetUri)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (null == targetUri)
		{
			throw new ArgumentNullException("targetUri");
		}
		ULS.SendTraceTag(1591307u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting OAuth2 authenticator token for target '{0}'.", targetUri);
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Get OAuth2 authenticator token");
		SPSecurityTokenServiceConnectionInformation stsInfo = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(serviceContext);
		try
		{
			SecurityToken result = RequestAuthenticatorToken(stsInfo, targetUri);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.GetAuthenticatorToken, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.GetAuthenticatorTokenLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			ULS.SendTraceTag(2185036u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Acquired OAuth authenticator token");
			return result;
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.GetAuthenticatorTokenErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(1623503u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	private static SecurityToken RequestAuthenticatorToken(SPSecurityTokenServiceConnectionInformation stsInfo, Uri targetUri)
	{
		if (stsInfo == null)
		{
			throw new ArgumentNullException("stsInfo");
		}
		if (null == targetUri)
		{
			throw new ArgumentNullException("targetUri");
		}
		string securityTokenAppliesTo = stsInfo.GetSecurityTokenAppliesTo(targetUri);
		RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
		requestApplicationSecurityToken.RequestType = "authenticator/issue";
		requestApplicationSecurityToken.AppliesTo = securityTokenAppliesTo;
		requestApplicationSecurityToken.NameId = stsInfo.ClientNameIdentifier;
		RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
		RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
		byte[] bytes = Encoding.UTF8.GetBytes(requestApplicationSecurityTokenResponse.RawToken);
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("wsse", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
		xmlElement.SetAttribute("ValueType", "http://oauth.net/grant_type/jwt/1.0/bearer");
		xmlElement.SetAttribute("EncodingType", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary");
		xmlElement.InnerText = Convert.ToBase64String(bytes);
		return new GenericXmlSecurityToken(xmlElement, null, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo, null, null, null);
	}

	internal static JsonWebSecurityToken GetImpersonationToken(JsonWebSecurityToken primaryToken)
	{
		if (primaryToken == null)
		{
			throw new ArgumentNullException("primaryToken");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2168400u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting an impersonation token for primary token '{0}'.", GetJwtDisplayString(primaryToken));
		}
		try
		{
			using (new SPMonitoredScope("Request impersonation token"))
			{
				RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
				requestApplicationSecurityToken.RequestType = "impersonation/issue";
				requestApplicationSecurityToken.AppliesTo = "local";
				requestApplicationSecurityToken.OnBehalfOf = primaryToken;
				RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
				RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2168401u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Impersonation Token: {0}", (requestApplicationSecurityTokenResponse == null) ? "(null)" : GetJwtDisplayString(requestApplicationSecurityTokenResponse.Token));
				}
				return requestApplicationSecurityTokenResponse.Token;
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(2168402u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	internal static string IssueLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, out DateTime validTo)
	{
		return IssueLoopbackTokenString(endpointAddress, user, applicationContext, SPOAuthTokenScenario.Default, out validTo);
	}

	internal static string IssueLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, SPOAuthTokenScenario scenario, out DateTime validTo)
	{
		ULS.SendTraceTag(2397696u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing loopback token for SPUser for endpoint '{0}'.", endpointAddress);
		using (new SPMonitoredScope("Issue loopback token for SPUser"))
		{
			SPIdentityContext identityContext = SPIdentityContext.Create(user);
			return IssueLoopbackTokenString(endpointAddress, identityContext, applicationContext, scenario, out validTo);
		}
	}

	internal static string IssueProofTokenString(Uri endpointAddress, out SymmetricSecurityKey securityKey, out DateTime expiry)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		securityKey = null;
		ULS.SendTraceTag(3536898u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing a proof token.");
		try
		{
			using (new SPMonitoredScope("Issue a proof token"))
			{
				OAuth2EndpointIdentity oAuth2EndpointIdentity = OAuth2EndpointIdentity.Create("*", "00000003-0000-0ff1-ce00-000000000000", endpointAddress);
				JsonWebSecurityToken val = new JsonWebSecurityToken("local", oAuth2EndpointIdentity.ToString(), DateTime.UtcNow, DateTime.UtcNow, (IEnumerable<JsonWebTokenClaim>)new List<JsonWebTokenClaim>());
				OAuth2EndpointIdentity oAuth2EndpointIdentity2 = OAuth2EndpointIdentity.Create("*", "00000003-0000-0ff1-ce00-000000000000", null);
				RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
				requestApplicationSecurityToken.RequestType = "proof/issue";
				requestApplicationSecurityToken.AppliesTo = val.Audience;
				requestApplicationSecurityToken.OnBehalfOf = val;
				requestApplicationSecurityToken.NameId = oAuth2EndpointIdentity2.ToString();
				RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
				RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
				securityKey = new InMemorySymmetricSecurityKey(Convert.FromBase64String(requestApplicationSecurityTokenResponse.RequestedProofKey));
				if (securityKey == null)
				{
					ULS.SendTraceTag(3536899u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Failed to issue a symmetric security key.");
					throw new InvalidOperationException("Couldn't generate a Symmetric Security Key");
				}
				expiry = requestApplicationSecurityTokenResponse.ValidTo;
				return requestApplicationSecurityTokenResponse.RawToken;
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(3536900u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	internal static string IssueLoopbackTokenString(Uri endpointAddress, SPIdentityContext identityContext, string applicationContext, out DateTime validTo)
	{
		return IssueLoopbackTokenString(endpointAddress, identityContext, applicationContext, SPOAuthTokenScenario.Default, out validTo);
	}

	internal static string IssueLoopbackTokenString(Uri endpointAddress, SPIdentityContext identityContext, string applicationContext, SPOAuthTokenScenario scenario, out DateTime validTo)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		validTo = DateTime.MinValue;
		if (null == endpointAddress)
		{
			throw new ArgumentNullException("endpointAddress");
		}
		ULS.SendTraceTag(1591305u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issuing loopback token for SPIdentityContext for endpoint '{0}'.", endpointAddress);
		try
		{
			using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Issue loopback token");
			SPServiceContext current = SPServiceContext.Current;
			string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(current);
			string clientId = "wopi";
			List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
			foreach (Claim loopbackClaim in identityContext.GetLoopbackClaims(allowAppOnly: true, scenario))
			{
				list.Add(new JsonWebTokenClaim(loopbackClaim.ClaimType, loopbackClaim.Value));
			}
			JsonWebSecurityToken onBehalfOf = new JsonWebSecurityToken("local", "*", DateTime.UtcNow, DateTime.UtcNow, (IEnumerable<JsonWebTokenClaim>)list);
			OAuth2EndpointIdentity endpointIdentity = OAuth2EndpointIdentity.Create(realm, clientId, endpointAddress);
			RawSecurityToken rawSecurityToken = RequestRawLoopbackToken(endpointIdentity, onBehalfOf, applicationContext);
			validTo = rawSecurityToken.ValidTo;
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackToken, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.IssueLoopbackTokenLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			ULS.SendTraceTag(1869536u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Loopback Token: {0}", GetCompactJwtDisplayString(rawSecurityToken.Value));
			if (!SPKillSwitch.IsActivated(LoggingKillSwitch, "04/24/2018", "SPPOP_AuthLogging"))
			{
				ULS.SendTraceTag(37003295u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issuing loopback token for SPIdentityContext for endpoint.");
			}
			return rawSecurityToken.Value;
		}
		catch (Exception ex)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
			if (!(ex is ThreadAbortException))
			{
				ULS.SendExceptionTag(1623502u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
			}
			throw;
		}
	}

	internal static string IssueVerificationLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, bool isAppRequest, string applicationId, string tenantId, string scopes, bool shortLived, out DateTime validTo)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		if (null == endpointAddress)
		{
			throw new ArgumentNullException("endpointAddress");
		}
		validTo = DateTime.MinValue;
		ULS.SendTraceTag(6624846u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing verification loopback token for SPUser for endpoint '{0}'.", endpointAddress);
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Issue verification loopback token for SPUser");
		try
		{
			SPIdentityContext sPIdentityContext = SPIdentityContext.Create(user);
			SPServiceContext current = SPServiceContext.Current;
			string realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(current);
			string clientId = "wopi";
			List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
			foreach (Claim verificationLoopbackClaim in sPIdentityContext.GetVerificationLoopbackClaims(isAppRequest))
			{
				list.Add(new JsonWebTokenClaim(verificationLoopbackClaim.ClaimType, verificationLoopbackClaim.Value));
			}
			if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && isAppRequest)
			{
				if (string.IsNullOrWhiteSpace(scopes) || string.IsNullOrWhiteSpace(applicationId) || string.IsNullOrWhiteSpace(tenantId))
				{
					ULS.SendTraceTag(16783440u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Unable to create a noauth wopi token because scopes: {0} or appid: {1} or tid: {2} are null or empty.", (scopes == null) ? "null" : scopes, (applicationId == null) ? "null" : applicationId, (tenantId == null) ? "null" : tenantId);
					throw new SPException("Unable to create a noauth wopi token because scopes or appid are null or empty.");
				}
				ULS.SendTraceTag(16819418u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating a noauth wopi token with scopes: {0} and appid: {1} and tid: {2}.", scopes, applicationId, tenantId);
				list.Add(new JsonWebTokenClaim("appid", applicationId));
				list.Add(new JsonWebTokenClaim("tid", tenantId));
				string text = "scp";
				if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenCreationForConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
				{
					text = "wopi_ap";
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WopiTokenTrimScopes))
				{
					string text2 = SPAppPermissionProvider.TransformPermissionsFromToken(scopes);
					list.Add(new JsonWebTokenClaim(text, text2));
				}
				else
				{
					list.Add(new JsonWebTokenClaim(text, scopes));
				}
			}
			else
			{
				list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.RequiresAuthenticationTokenClaimType, "true"));
			}
			JsonWebSecurityToken onBehalfOf = new JsonWebSecurityToken("local", "*", DateTime.UtcNow, DateTime.UtcNow, (IEnumerable<JsonWebTokenClaim>)list);
			OAuth2EndpointIdentity endpointIdentity = OAuth2EndpointIdentity.Create(realm, clientId, endpointAddress);
			RawSecurityToken rawSecurityToken = null;
			rawSecurityToken = ((!SPWOPIHost.IsPreAuthWopiFeatureEnabled || !isAppRequest) ? RequestRawLoopbackToken(endpointIdentity, onBehalfOf, applicationContext) : RequestRawAppPlusUserWopiToken(endpointIdentity, onBehalfOf, applicationContext, shortLived, sPIdentityContext.IsAppOnly));
			validTo = rawSecurityToken.ValidTo;
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackToken, 1L);
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.IssueLoopbackTokenLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			ULS.SendTraceTag(6624847u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Verification Loopback Token: {0}", GetCompactJwtDisplayString(rawSecurityToken.Value));
			return rawSecurityToken.Value;
		}
		catch (ThreadAbortException)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
			throw;
		}
		catch (Exception ex2)
		{
			SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
			ULS.SendExceptionTag(6624848u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
			throw;
		}
	}

	private static RawSecurityToken RequestRawLoopbackToken(OAuth2EndpointIdentity endpointIdentity, JsonWebSecurityToken onBehalfOf, string applicationContext)
	{
		int num = 0;
		SPServiceContext current = SPServiceContext.Current;
		if (current != null && current.SiteSubscriptionId != null)
		{
			_ = current.SiteSubscriptionId.Id;
			SPIPAddressPolicyManager manager = SPIPAddressPolicyManager.GetManager(current.SiteSubscriptionId.Id);
			if (manager != null)
			{
				num = manager.IPAddressWACTokenLifetime;
				ULS.SendTraceTag(18923554u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IPAddressEnforcement: Tenant is configured for loopback lifetime of:{0} minutes", num);
			}
			else
			{
				ULS.SendTraceTag(18923555u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "IPAddressEnforcement: Tenant is not configured for IPAddress Policy, or no SPIPAddressPolicyManager returned");
			}
		}
		else
		{
			ULS.SendTraceTag(18923584u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IPAddressEnforcement:Couldn't get SPServiceContext or SubscriptionId, therefore using default loopback lifetime");
		}
		RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
		requestApplicationSecurityToken.RequestType = "loopback/issue";
		requestApplicationSecurityToken.AppliesTo = endpointIdentity.ToString();
		requestApplicationSecurityToken.OnBehalfOf = onBehalfOf;
		requestApplicationSecurityToken.ApplicationContext = applicationContext;
		requestApplicationSecurityToken.LoopbackLifetime = num;
		RequestApplicationSecurityToken rst = requestApplicationSecurityToken;
		RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(rst);
		return new RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
	}

	private static RawSecurityToken RequestRawAppPlusUserWopiToken(OAuth2EndpointIdentity endpointIdentity, JsonWebSecurityToken onBehalfOf, string applicationContext, bool shortLived, bool isAppOnlyToken)
	{
		RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken();
		requestApplicationSecurityToken.AppliesTo = endpointIdentity.ToString();
		requestApplicationSecurityToken.OnBehalfOf = onBehalfOf;
		requestApplicationSecurityToken.ApplicationContext = applicationContext;
		RequestApplicationSecurityToken requestApplicationSecurityToken2 = requestApplicationSecurityToken;
		if (shortLived)
		{
			requestApplicationSecurityToken2.RequestType = "preauthwopi/issue";
		}
		else
		{
			requestApplicationSecurityToken2.RequestType = "appplususerwopi/issue";
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/10/2016", "WopiAppOnlyTokenFeature") && isAppOnlyToken)
			{
				requestApplicationSecurityToken2.RequestType = "apponlywopi/issue";
			}
		}
		RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken2);
		return new RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
	}

	internal static string GetJwtDisplayString(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			return "(null)";
		}
		return ((object)token).ToString();
	}

	internal static string GetCompactJwtDisplayString(string jwtString)
	{
		string result = string.Empty;
		if (jwtString != null)
		{
			int num = jwtString.IndexOf('.', 0);
			if (++num > 0)
			{
				num = jwtString.IndexOf('.', num);
				if (num >= 0)
				{
					result = jwtString.Substring(0, num);
				}
			}
		}
		return result;
	}

	private static bool TryGetAuthenticationRealm(SPServiceContext serviceContext, out string authenticationRealm)
	{
		bool flag = false;
		authenticationRealm = null;
		try
		{
			if (SPKillSwitch.IsActivated(CachedAuthenticationRealmKillSwitch, "08/12/2016", "SPPOP_CachedAuthenticationRealmKillSwitch"))
			{
				authenticationRealm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
				if (!string.IsNullOrEmpty(authenticationRealm))
				{
					ULS.SendTraceTag(19793878u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from SPSecurityTokenServiceDiscoveryManager. Realm: '{0}'.", flag);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(19793879u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm.");
				}
			}
			else if (null == serviceContext)
			{
				ULS.SendTraceTag(19793880u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm as service context is null.");
			}
			else if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(serviceContext, out authenticationRealm) && !string.IsNullOrEmpty(authenticationRealm))
			{
				ULS.SendTraceTag(19793881u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from realm cache. Realm: '{0}'.", authenticationRealm);
				flag = true;
			}
			else if (!string.IsNullOrEmpty(authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(serviceContext)))
			{
				ULS.SendTraceTag(19793882u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from subscription settings. Realm: '{0}'.", authenticationRealm);
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(19793883u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19793884u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An exception ocurred while acquiring authentication realm. Details: {0}", ex.ToString());
		}
		return flag;
	}
}
