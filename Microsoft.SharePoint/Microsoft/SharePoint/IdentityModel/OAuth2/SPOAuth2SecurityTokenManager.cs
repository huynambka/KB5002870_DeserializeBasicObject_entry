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
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IPAddressPolicy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D50 RID: 7504
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPOAuth2SecurityTokenManager
	{
		// Token: 0x0601290A RID: 76042 RVA: 0x0071EB14 File Offset: 0x0071CD14
		private static SPWeakReferenceMruCache<SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey, SPOAuth2SecurityTokenManager.RawSecurityToken> InitializeActorTokenCache()
		{
			return new SPWeakReferenceMruCache<SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey, SPOAuth2SecurityTokenManager.RawSecurityToken>("OAuth2ActorTokenCache", SPSecurityTokenServiceManager.LocalOrThrow.MinApplicationTokenCacheItems, SPSecurityTokenServiceManager.LocalOrThrow.MaxApplicationTokenCacheItems);
		}

		// Token: 0x17005A19 RID: 23065
		// (get) Token: 0x0601290B RID: 76043 RVA: 0x0071EB34 File Offset: 0x0071CD34
		private static TimeSpan ApplicationTokenCacheExpirationWindow
		{
			get
			{
				return SPSecurityTokenServiceManager.LocalOrThrow.ApplicationTokenCacheExpirationWindow;
			}
		}

		// Token: 0x0601290C RID: 76044 RVA: 0x0071EB40 File Offset: 0x0071CD40
		private static string GetTokenIssuerNameForBackwardCompatibility(SPServiceContext serviceContext)
		{
			string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			string text2;
			if (localOrThrow.PidEnabled)
			{
				if (text == null)
				{
					text2 = "00000003-0000-0ff1-ce00-000000000000";
				}
				else
				{
					text2 = "00000003-0000-0ff1-ce00-000000000000@" + text;
				}
			}
			else if (text == null)
			{
				text2 = "microsoft.sharepoint";
			}
			else
			{
				text2 = "microsoft.sharepoint@" + text;
			}
			return text2;
		}

		// Token: 0x0601290D RID: 76045 RVA: 0x0071EB94 File Offset: 0x0071CD94
		internal static string IssueESTSBearerTokenString(SPTrustedSecurityTokenService trustedProvider, string resource, string realm, IEnumerable<global::System.Security.Claims.Claim> claims, WebRequest webRequest)
		{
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
			string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/", new object[]
			{
				trustedProvider.AuthorizationEndPointUri.GetLeftPart(UriPartial.Authority),
				realm
			});
			ULS.SendTraceTag(19224134U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Sending OAuth request to ESTS endpoint {0}.", new object[] { text });
			string text2 = string.Empty;
			DateTime dateTime;
			if (!SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.ESTSCacheKillSwitch, "05/31/2017", "SPPOP_ESTSTokenCacheFeature"))
			{
				if (!SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.TokenIssueTimerKillSwitch, "09/05/2017", "SPPOP_TokenIssueTimerFeature"))
				{
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken = SPOAuth2SecurityTokenManager.IssueEstsToken(text, resource);
					stopwatch.Stop();
					if (webRequest != null)
					{
						webRequest.Headers.Add("Auth-Token-Time", stopwatch.ElapsedMilliseconds.ToString());
					}
					text2 = rawSecurityToken.Value;
					dateTime = rawSecurityToken.ValidTo;
				}
				else
				{
					SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken2 = SPOAuth2SecurityTokenManager.IssueEstsToken(text, resource);
					text2 = rawSecurityToken2.Value;
					dateTime = rawSecurityToken2.ValidTo;
				}
			}
			else
			{
				RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
				{
					RequestType = "ests/issue",
					AppliesTo = text,
					ApplicationContext = resource
				};
				ULS.SendTraceTag(19273044U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request ESTS Issued Token.");
				RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
				string text3 = string.Empty;
				if (requestApplicationSecurityTokenResponse == null)
				{
					text3 = "Response from Issued ESTS token is null.";
					ULS.SendTraceTag(19273045U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "{0}.", new object[] { text3 });
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { text3 }));
				}
				if (string.IsNullOrEmpty(requestApplicationSecurityTokenResponse.RawToken))
				{
					text3 = "ESTS token response has empty raw token.";
					ULS.SendTraceTag(19273046U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "{0}.", new object[] { text3 });
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { text3 }));
				}
				text2 = requestApplicationSecurityTokenResponse.RawToken;
				dateTime = requestApplicationSecurityTokenResponse.ValidTo;
			}
			if (claims == null)
			{
				ULS.SendTraceTag(19224140U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Claims are null, so returing ESTS AppOnly token.");
				return text2;
			}
			List<global::System.Security.Claims.Claim> list = SPOAuth2SecurityTokenManager.GenerateClaims(text2, claims);
			list.Add(new global::System.Security.Claims.Claim("exp", SPOAuth2SecurityTokenManager.ToUnixTime(dateTime).ToString()));
			string text4 = "00000003-0000-0ff1-ce00-000000000000";
			string text5 = string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[] { text4, realm });
			ULS.SendTraceTag(19224141U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Trying to build outer STS token.");
			JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(text5, resource, list, new DateTime?(DateTime.UtcNow), null, null);
			return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
		}

		// Token: 0x0601290E RID: 76046 RVA: 0x0071EEA0 File Offset: 0x0071D0A0
		private static SPOAuth2SecurityTokenManager.RawSecurityToken IssueEstsToken(string evoEndPoint, string resource)
		{
			ULS.SendTraceTag(23352527U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issue ESTS token");
			SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken2;
			using (new SPMonitoredScope("Get ESTS token"))
			{
				OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create(null, null, new Uri(resource));
				SPOAuth2SecurityTokenType spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
				SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey spoauth2SecurityTokenCacheKey = new SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey(evoEndPoint, spoauth2SecurityTokenType, oauth2EndpointIdentity);
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthTokenDistributedCache);
				SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken;
				if (SPOAuth2SecurityTokenManager.s_ActorTokenCache.TryGetValue(spoauth2SecurityTokenCacheKey, out rawSecurityToken))
				{
					ULS.SendTraceTag(23352528U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}'.", new object[] { rawSecurityToken.OriginalCorrelationId });
				}
				else if (flag && SPOAuthTokenDistributedCache.GetCacheObject(spoauth2SecurityTokenCacheKey.ToString(), out rawSecurityToken))
				{
					ULS.SendTraceTag(24446929U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}' Cache Key: '{1}'.", new object[]
					{
						rawSecurityToken.OriginalCorrelationId,
						spoauth2SecurityTokenCacheKey.ToString()
					});
					if (!SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.ESTSAddToLocalCacheIfFoundinDCKillSwitch, "01/09/2018", "ESTSAddToLocalCacheIfFoundinDCKillSwitch"))
					{
						SPOAuth2SecurityTokenManager.s_ActorTokenCache.Add(spoauth2SecurityTokenCacheKey, rawSecurityToken, SPOAuth2SecurityTokenManager.RandomCacheExpirationTime(rawSecurityToken.ValidTo, SPOAuth2SecurityTokenManager.ApplicationTokenCacheExpirationWindow));
					}
				}
				else
				{
					ULS.SendTraceTag(23352529U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "ESTS token not found in Cache.");
					RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
					{
						RequestType = "ests/issue",
						AppliesTo = evoEndPoint,
						ApplicationContext = resource
					};
					ULS.SendTraceTag(23352530U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request ESTS Issued Token.");
					RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
					string text = string.Empty;
					if (requestApplicationSecurityTokenResponse == null)
					{
						text = "Response from Issued ESTS token is null.";
						ULS.SendTraceTag(23352531U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "{0}.", new object[] { text });
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { text }));
					}
					if (string.IsNullOrEmpty(requestApplicationSecurityTokenResponse.RawToken))
					{
						text = "ESTS token response has empty raw token.";
						ULS.SendTraceTag(23352532U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "{0}.", new object[] { text });
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "{0}", new object[] { text }));
					}
					rawSecurityToken = new SPOAuth2SecurityTokenManager.RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
					SPOAuth2SecurityTokenManager.s_ActorTokenCache.Add(spoauth2SecurityTokenCacheKey, rawSecurityToken, SPOAuth2SecurityTokenManager.RandomCacheExpirationTime(rawSecurityToken.ValidTo, SPOAuth2SecurityTokenManager.ApplicationTokenCacheExpirationWindow));
					if (flag)
					{
						ULS.SendTraceTag(24446930U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add item in Distributed Cache.");
						SPOAuthTokenDistributedCache.TryPut(spoauth2SecurityTokenCacheKey.ToString(), rawSecurityToken, rawSecurityToken.ValidTo - SPOAuth2SecurityTokenManager.ApplicationTokenCacheExpirationWindow);
					}
				}
				rawSecurityToken2 = rawSecurityToken;
			}
			return rawSecurityToken2;
		}

		// Token: 0x0601290F RID: 76047 RVA: 0x0071F168 File Offset: 0x0071D368
		private static DateTime RandomCacheExpirationTime(DateTime validTo, TimeSpan expirationWindow)
		{
			if (!SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.ESTSGenerateApplicationTokenCacheExpirationWindow, "01/09/2018", "ESTSGenerateApplicationTokenCacheExpirationWindow"))
			{
				try
				{
					long num = expirationWindow.Ticks / 2L;
					long num2 = SPOAuth2SecurityTokenManager.RandomLong(num);
					expirationWindow = new TimeSpan(num2 + num);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34939026U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Failure generating new ExpirationTime : {0}", new object[] { ex.Message });
				}
			}
			return validTo - expirationWindow;
		}

		// Token: 0x06012910 RID: 76048 RVA: 0x0071F1EC File Offset: 0x0071D3EC
		private static long RandomLong(long max)
		{
			byte[] array = new byte[8];
			if (SPOAuth2SecurityTokenManager.rd == null)
			{
				SPOAuth2SecurityTokenManager.rd = new Random(Guid.NewGuid().GetHashCode());
			}
			SPOAuth2SecurityTokenManager.rd.NextBytes(array);
			long num = BitConverter.ToInt64(array, 0);
			return Math.Abs(num % max);
		}

		// Token: 0x06012911 RID: 76049 RVA: 0x0071F240 File Offset: 0x0071D440
		private static long ToUnixTime(DateTime date)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return Convert.ToInt64((date - dateTime).TotalSeconds);
		}

		// Token: 0x06012912 RID: 76050 RVA: 0x0071F288 File Offset: 0x0071D488
		private static List<global::System.Security.Claims.Claim> GenerateClaims(string actorToken, IEnumerable<global::System.Security.Claims.Claim> outerClaims)
		{
			List<global::System.Security.Claims.Claim> list = new List<global::System.Security.Claims.Claim>();
			list.Add(new global::System.Security.Claims.Claim("actortoken", actorToken));
			list.AddRange(outerClaims.Select<global::System.Security.Claims.Claim, global::System.Security.Claims.Claim>((global::System.Security.Claims.Claim c) => new global::System.Security.Claims.Claim(c.Type, c.Value)));
			return list;
		}

		// Token: 0x06012913 RID: 76051 RVA: 0x0071F2D8 File Offset: 0x0071D4D8
		public static string GetReadableTokenString(string token)
		{
			string[] array = new string[] { "family_name", "given_name", "name", "upn" };
			if (string.IsNullOrEmpty(token))
			{
				return token;
			}
			string text7;
			try
			{
				string[] array2 = token.Split(new char[] { '.' });
				string text = array2[0];
				string text2 = array2[1];
				Dictionary<string, object> dictionary = SPOAuth2SecurityTokenManager.DeserializeFromJson(SPBase64UrlEncoder.Decode(text));
				Dictionary<string, object> dictionary2 = SPOAuth2SecurityTokenManager.DeserializeFromJson(SPBase64UrlEncoder.Decode(text2));
				object obj = null;
				if (dictionary2.TryGetValue(SPServerToServerProtocolConstants.ActorTokenClaimType, out obj))
				{
					dictionary2[SPServerToServerProtocolConstants.ActorTokenClaimType] = "...";
				}
				foreach (string text3 in array)
				{
					object obj2 = null;
					if (dictionary2.TryGetValue(text3, out obj2))
					{
						string text4 = obj2 as string;
						text4 = "<name>" + text4 + "</name>";
						dictionary2.Remove(text3);
						dictionary2.Add(text3, text4);
					}
				}
				string text5 = SPOAuth2SecurityTokenManager.SerializeToJson(dictionary2);
				text5 = text5.Replace("\\u003c", "<");
				text5 = text5.Replace("\\u003e", ">");
				string text6 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
				{
					SPOAuth2SecurityTokenManager.SerializeToJson(dictionary),
					text5
				});
				if (obj == null)
				{
					text7 = text6;
				}
				else
				{
					text7 = string.Format(CultureInfo.InvariantCulture, "{0}; actor: {1}", new object[]
					{
						text6,
						SPOAuth2SecurityTokenManager.GetReadableTokenString(obj as string)
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19224142U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPApplicationAuthenticationModule: GetReadableTokenString throw unexpected exception: {0}", new object[] { ex.ToString() });
				text7 = token;
			}
			return text7;
		}

		// Token: 0x06012914 RID: 76052 RVA: 0x0071F4C4 File Offset: 0x0071D6C4
		private static Dictionary<string, object> DeserializeFromJson(string value)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<Dictionary<string, object>>(value);
		}

		// Token: 0x06012915 RID: 76053 RVA: 0x0071F4E0 File Offset: 0x0071D6E0
		private static string SerializeToJson(object value)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(value);
		}

		// Token: 0x06012916 RID: 76054 RVA: 0x0071F4FC File Offset: 0x0071D6FC
		internal static string IssueBearerTokenString(SPServiceContext serviceContext, SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, IEnumerable<JsonWebTokenClaim> claims, string homeRealm, string targetRealm, string audianceUrl)
		{
			if (null == endpointIdentity)
			{
				throw new ArgumentNullException("endpointIdentity");
			}
			if (tokenType == SPOAuth2SecurityTokenType.CrossTenant)
			{
				ULS.SendTraceTag(20227231U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "This is cross tenant call, validate input parameters.");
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
			ULS.SendTraceTag(1591304U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing OAuth2 S2S token for identity '{0}'. tokenType: {1}", new object[]
			{
				endpointIdentity,
				(int)tokenType
			});
			string text;
			if (stsInfo == null)
			{
				if (SPSecurityTokenServiceManager.LocalOrThrow.HybridStsSelectionEnabled)
				{
					text = SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;
				}
				else
				{
					text = SPOAuth2SecurityTokenManager.GetTokenIssuerNameForBackwardCompatibility(serviceContext);
				}
			}
			else
			{
				text = stsInfo.ClientNameIdentifier;
			}
			if (tokenType != SPOAuth2SecurityTokenType.ApplicationOnly)
			{
				if (tokenType != SPOAuth2SecurityTokenType.CrossTenant)
				{
					goto IL_014B;
				}
			}
			string text2;
			try
			{
				using (new SPPerformanceCounterMonitoredScope(PCID.IssueOAuthS2SApplicationOnlyTokenLatency, "Auth.SPOAuth2SecurityTokenManager.IssueS2SAppToken", new ISPScopedPerformanceMonitor[0]))
				{
					SPOAuth2SecurityTokenManager.RawSecurityToken rawBearerToken = SPOAuth2SecurityTokenManager.GetRawBearerToken(text, stsInfo, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
					text2 = rawBearerToken.Value;
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SApplicationOnlyToken, 1L);
				}
				goto IL_0245;
			}
			catch (Exception ex)
			{
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SApplicationOnlyTokenErrors, 1L);
				if (!(ex is ThreadAbortException))
				{
					ULS.SendExceptionTag(1623499U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
			IL_014B:
			if (tokenType == SPOAuth2SecurityTokenType.ApplicationAsUser)
			{
				try
				{
					using (new SPPerformanceCounterMonitoredScope(PCID.IssueOAuthS2SUserDelegationTokenLatency, "Auth.SPOAuth2SecurityTokenManager.IssueUserDelegationAppToken", new ISPScopedPerformanceMonitor[0]))
					{
						SPOAuth2SecurityTokenManager.RawSecurityToken rawBearerToken2 = SPOAuth2SecurityTokenManager.GetRawBearerToken(text, stsInfo, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
						List<JsonWebTokenClaim> list = ((claims == null) ? new List<JsonWebTokenClaim>() : new List<JsonWebTokenClaim>(claims));
						list.Add(new JsonWebTokenClaim("actortoken", rawBearerToken2.Value));
						JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken(text, endpointIdentity.ToString(), rawBearerToken2.ValidFrom, rawBearerToken2.ValidTo, list);
						JsonWebSecurityTokenHandler jsonWebSecurityTokenHandler = new JsonWebSecurityTokenHandler();
						text2 = jsonWebSecurityTokenHandler.WriteTokenAsString(jsonWebSecurityToken);
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SUserDelegationToken, 1L);
					}
					goto IL_0245;
				}
				catch (Exception ex2)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueOAuthS2SUserDelegationTokenErrors, 1L);
					if (!(ex2 is ThreadAbortException))
					{
						ULS.SendExceptionTag(1623500U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex2);
					}
					throw;
				}
			}
			Exception ex3 = new NotSupportedException("Unsupported token type requested.");
			ULS.SendExceptionTag(1623501U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex3);
			throw ex3;
			IL_0245:
			ULS.SendTraceTag(1869535U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 S2S Bearer Token: {0}", new object[] { SPOAuth2SecurityTokenManager.GetCompactJwtDisplayString(text2) });
			return text2;
		}

		// Token: 0x06012917 RID: 76055 RVA: 0x0071F7B0 File Offset: 0x0071D9B0
		private static SPOAuth2SecurityTokenManager.RawSecurityToken GetRawBearerToken(string nameIdentifier, SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, string homeRealm, string targetRealm, string audianceUrl)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (null == endpointIdentity)
			{
				throw new ArgumentNullException("endpointIdentity");
			}
			ULS.SendTraceTag(1591306U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting OAuth2 actor token for identity '{0}'.", new object[] { endpointIdentity });
			SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken2;
			using (new SPMonitoredScope("Get OAuth2 actor token"))
			{
				SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey spoauth2SecurityTokenCacheKey = new SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey(nameIdentifier, tokenType, endpointIdentity);
				SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken;
				if (SPOAuth2SecurityTokenManager.s_ActorTokenCache.TryGetValue(spoauth2SecurityTokenCacheKey, out rawSecurityToken))
				{
					ULS.SendTraceTag(2185035U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Token request correlation id: '{0}'.", new object[] { rawSecurityToken.OriginalCorrelationId });
				}
				else
				{
					if (stsInfo == null)
					{
						ULS.SendTraceTag(20227232U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "StsInfo is null, Get self Issue token");
						rawSecurityToken = SPOAuth2SecurityTokenManager.RequestRawSelfIssuedToken(nameIdentifier, endpointIdentity, tokenType, homeRealm, targetRealm, audianceUrl);
					}
					else
					{
						rawSecurityToken = SPOAuth2SecurityTokenManager.RequestRawOAuthToken(stsInfo, endpointIdentity);
					}
					SPOAuth2SecurityTokenManager.s_ActorTokenCache.Add(spoauth2SecurityTokenCacheKey, rawSecurityToken, rawSecurityToken.ValidTo - SPOAuth2SecurityTokenManager.ApplicationTokenCacheExpirationWindow);
				}
				rawSecurityToken2 = rawSecurityToken;
			}
			return rawSecurityToken2;
		}

		// Token: 0x06012918 RID: 76056 RVA: 0x0071F8CC File Offset: 0x0071DACC
		private static SPOAuth2SecurityTokenManager.RawSecurityToken RequestRawSelfIssuedToken(string nameIdentifier, OAuth2EndpointIdentity endpointIdentity, SPOAuth2SecurityTokenType tokenType, string homeRealm, string targetRealm, string audianceUrl)
		{
			if (null == endpointIdentity)
			{
				throw new ArgumentNullException("endpointIdentity");
			}
			string text = endpointIdentity.ToString();
			string text2;
			if (tokenType == SPOAuth2SecurityTokenType.ApplicationAsUser)
			{
				text2 = "delegation/issue";
			}
			else if (tokenType == SPOAuth2SecurityTokenType.ApplicationOnly)
			{
				text2 = "application/issue";
			}
			else
			{
				if (tokenType != SPOAuth2SecurityTokenType.CrossTenant)
				{
					throw new ArgumentOutOfRangeException("tokenType", (int)tokenType, "Invalid token type specified.");
				}
				text2 = "crosstenant/issue";
				text = audianceUrl;
				nameIdentifier = "00000003-0000-0ff1-ce00-000000000000@" + targetRealm;
				ULS.SendTraceTag(20227233U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Type: '{0}' Applies To: '{1}' Name Identifier: '{2}'.", new object[] { text2, text, nameIdentifier });
			}
			RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
			{
				RequestType = text2,
				NameId = nameIdentifier,
				AppliesTo = text,
				HomeRealm = homeRealm,
				TargetRealm = targetRealm
			};
			RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
			return new SPOAuth2SecurityTokenManager.RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
		}

		// Token: 0x06012919 RID: 76057 RVA: 0x0071F9C0 File Offset: 0x0071DBC0
		private static SPOAuth2SecurityTokenManager.RawSecurityToken RequestRawOAuthToken(SPSecurityTokenServiceConnectionInformation stsInfo, OAuth2EndpointIdentity endpointIdentity)
		{
			if (stsInfo == null)
			{
				throw new ArgumentNullException("stsInfo");
			}
			if (null == endpointIdentity)
			{
				throw new ArgumentNullException("endpointIdentity");
			}
			SecurityToken securityToken = SPOAuth2SecurityTokenManager.RequestAuthenticatorToken(stsInfo, stsInfo.S2SEndpointUri);
			OAuth2AccessTokenRequest oauth2AccessTokenRequest = OAuth2MessageFactory.CreateAccessTokenRequestWithAssertion(securityToken, endpointIdentity.ToString());
			OAuth2AccessTokenResponse oauth2AccessTokenResponse = SPOAuth2Client.RequestOAuthToken(stsInfo.S2SEndpointUri, oauth2AccessTokenRequest);
			DateTime notBefore = oauth2AccessTokenResponse.NotBefore;
			DateTime expiresOn = oauth2AccessTokenResponse.ExpiresOn;
			return new SPOAuth2SecurityTokenManager.RawSecurityToken(oauth2AccessTokenResponse.AccessToken, notBefore, expiresOn);
		}

		// Token: 0x0601291A RID: 76058 RVA: 0x0071FA34 File Offset: 0x0071DC34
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
			ULS.SendTraceTag(1591307U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Getting OAuth2 authenticator token for target '{0}'.", new object[] { targetUri });
			SecurityToken securityToken2;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Get OAuth2 authenticator token"))
			{
				SPSecurityTokenServiceConnectionInformation spsecurityTokenServiceConnectionInformation = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(serviceContext);
				try
				{
					SecurityToken securityToken = SPOAuth2SecurityTokenManager.RequestAuthenticatorToken(spsecurityTokenServiceConnectionInformation, targetUri);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.GetAuthenticatorToken, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.GetAuthenticatorTokenLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
					ULS.SendTraceTag(2185036U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Acquired OAuth authenticator token");
					securityToken2 = securityToken;
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.GetAuthenticatorTokenErrors, 1L);
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(1623503U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					}
					throw;
				}
			}
			return securityToken2;
		}

		// Token: 0x0601291B RID: 76059 RVA: 0x0071FB4C File Offset: 0x0071DD4C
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
			RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
			{
				RequestType = "authenticator/issue",
				AppliesTo = securityTokenAppliesTo,
				NameId = stsInfo.ClientNameIdentifier
			};
			RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
			byte[] bytes = Encoding.UTF8.GetBytes(requestApplicationSecurityTokenResponse.RawToken);
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("wsse", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			xmlElement.SetAttribute("ValueType", "http://oauth.net/grant_type/jwt/1.0/bearer");
			xmlElement.SetAttribute("EncodingType", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary");
			xmlElement.InnerText = Convert.ToBase64String(bytes);
			return new GenericXmlSecurityToken(xmlElement, null, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo, null, null, null);
		}

		// Token: 0x0601291C RID: 76060 RVA: 0x0071FC30 File Offset: 0x0071DE30
		internal static JsonWebSecurityToken GetImpersonationToken(JsonWebSecurityToken primaryToken)
		{
			if (primaryToken == null)
			{
				throw new ArgumentNullException("primaryToken");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2168400U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting an impersonation token for primary token '{0}'.", new object[] { SPOAuth2SecurityTokenManager.GetJwtDisplayString(primaryToken) });
			}
			JsonWebSecurityToken token;
			try
			{
				using (new SPMonitoredScope("Request impersonation token"))
				{
					RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
					{
						RequestType = "impersonation/issue",
						AppliesTo = "local",
						OnBehalfOf = primaryToken
					};
					RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(2168401U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Impersonation Token: {0}", new object[] { (requestApplicationSecurityTokenResponse == null) ? "(null)" : SPOAuth2SecurityTokenManager.GetJwtDisplayString(requestApplicationSecurityTokenResponse.Token) });
					}
					token = requestApplicationSecurityTokenResponse.Token;
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException))
				{
					ULS.SendExceptionTag(2168402U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
			return token;
		}

		// Token: 0x0601291D RID: 76061 RVA: 0x0071FD54 File Offset: 0x0071DF54
		internal static string IssueLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, out DateTime validTo)
		{
			return SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(endpointAddress, user, applicationContext, SPOAuthTokenScenario.Default, out validTo);
		}

		// Token: 0x0601291E RID: 76062 RVA: 0x0071FD60 File Offset: 0x0071DF60
		internal static string IssueLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, SPOAuthTokenScenario scenario, out DateTime validTo)
		{
			ULS.SendTraceTag(2397696U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing loopback token for SPUser for endpoint '{0}'.", new object[] { endpointAddress });
			string text;
			using (new SPMonitoredScope("Issue loopback token for SPUser"))
			{
				SPIdentityContext spidentityContext = SPIdentityContext.Create(user);
				text = SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(endpointAddress, spidentityContext, applicationContext, scenario, out validTo);
			}
			return text;
		}

		// Token: 0x0601291F RID: 76063 RVA: 0x0071FDCC File Offset: 0x0071DFCC
		internal static string IssueProofTokenString(Uri endpointAddress, out SymmetricSecurityKey securityKey, out DateTime expiry)
		{
			securityKey = null;
			ULS.SendTraceTag(3536898U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing a proof token.");
			string rawToken;
			try
			{
				using (new SPMonitoredScope("Issue a proof token"))
				{
					OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create("*", "00000003-0000-0ff1-ce00-000000000000", endpointAddress);
					JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken("local", oauth2EndpointIdentity.ToString(), DateTime.UtcNow, DateTime.UtcNow, new List<JsonWebTokenClaim>());
					OAuth2EndpointIdentity oauth2EndpointIdentity2 = OAuth2EndpointIdentity.Create("*", "00000003-0000-0ff1-ce00-000000000000", null);
					RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
					{
						RequestType = "proof/issue",
						AppliesTo = jsonWebSecurityToken.Audience,
						OnBehalfOf = jsonWebSecurityToken,
						NameId = oauth2EndpointIdentity2.ToString()
					};
					RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
					securityKey = new InMemorySymmetricSecurityKey(Convert.FromBase64String(requestApplicationSecurityTokenResponse.RequestedProofKey));
					if (securityKey == null)
					{
						ULS.SendTraceTag(3536899U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Failed to issue a symmetric security key.");
						throw new InvalidOperationException("Couldn't generate a Symmetric Security Key");
					}
					expiry = requestApplicationSecurityTokenResponse.ValidTo;
					rawToken = requestApplicationSecurityTokenResponse.RawToken;
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException))
				{
					ULS.SendExceptionTag(3536900U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
			return rawToken;
		}

		// Token: 0x06012920 RID: 76064 RVA: 0x0071FF18 File Offset: 0x0071E118
		internal static string IssueLoopbackTokenString(Uri endpointAddress, SPIdentityContext identityContext, string applicationContext, out DateTime validTo)
		{
			return SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(endpointAddress, identityContext, applicationContext, SPOAuthTokenScenario.Default, out validTo);
		}

		// Token: 0x06012921 RID: 76065 RVA: 0x0071FF24 File Offset: 0x0071E124
		internal static string IssueLoopbackTokenString(Uri endpointAddress, SPIdentityContext identityContext, string applicationContext, SPOAuthTokenScenario scenario, out DateTime validTo)
		{
			validTo = DateTime.MinValue;
			if (null == endpointAddress)
			{
				throw new ArgumentNullException("endpointAddress");
			}
			ULS.SendTraceTag(1591305U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issuing loopback token for SPIdentityContext for endpoint '{0}'.", new object[] { endpointAddress });
			string value;
			try
			{
				using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Issue loopback token"))
				{
					SPServiceContext spserviceContext = SPServiceContext.Current;
					string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(spserviceContext);
					string text2 = "wopi";
					List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
					foreach (Microsoft.IdentityModel.Claims.Claim claim in identityContext.GetLoopbackClaims(true, scenario))
					{
						list.Add(new JsonWebTokenClaim(claim.ClaimType, claim.Value));
					}
					JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken("local", "*", DateTime.UtcNow, DateTime.UtcNow, list);
					OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create(text, text2, endpointAddress);
					SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken = SPOAuth2SecurityTokenManager.RequestRawLoopbackToken(oauth2EndpointIdentity, jsonWebSecurityToken, applicationContext);
					validTo = rawSecurityToken.ValidTo;
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackToken, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.IssueLoopbackTokenLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
					ULS.SendTraceTag(1869536U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Loopback Token: {0}", new object[] { SPOAuth2SecurityTokenManager.GetCompactJwtDisplayString(rawSecurityToken.Value) });
					if (!SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.LoggingKillSwitch, "04/24/2018", "SPPOP_AuthLogging"))
					{
						ULS.SendTraceTag(37003295U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Issuing loopback token for SPIdentityContext for endpoint.");
					}
					value = rawSecurityToken.Value;
				}
			}
			catch (Exception ex)
			{
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
				if (!(ex is ThreadAbortException))
				{
					ULS.SendExceptionTag(1623502U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				}
				throw;
			}
			return value;
		}

		// Token: 0x06012922 RID: 76066 RVA: 0x0072014C File Offset: 0x0071E34C
		internal static string IssueVerificationLoopbackTokenString(Uri endpointAddress, SPUser user, string applicationContext, bool isAppRequest, string applicationId, string tenantId, string scopes, bool shortLived, out DateTime validTo)
		{
			if (null == endpointAddress)
			{
				throw new ArgumentNullException("endpointAddress");
			}
			validTo = DateTime.MinValue;
			ULS.SendTraceTag(6624846U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Issuing verification loopback token for SPUser for endpoint '{0}'.", new object[] { endpointAddress });
			string value;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Issue verification loopback token for SPUser"))
			{
				try
				{
					SPIdentityContext spidentityContext = SPIdentityContext.Create(user);
					SPServiceContext spserviceContext = SPServiceContext.Current;
					string text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(spserviceContext);
					string text2 = "wopi";
					List<JsonWebTokenClaim> list = new List<JsonWebTokenClaim>();
					foreach (Microsoft.IdentityModel.Claims.Claim claim in spidentityContext.GetVerificationLoopbackClaims(isAppRequest))
					{
						list.Add(new JsonWebTokenClaim(claim.ClaimType, claim.Value));
					}
					if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && isAppRequest)
					{
						if (string.IsNullOrWhiteSpace(scopes) || string.IsNullOrWhiteSpace(applicationId) || string.IsNullOrWhiteSpace(tenantId))
						{
							ULS.SendTraceTag(16783440U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Unable to create a noauth wopi token because scopes: {0} or appid: {1} or tid: {2} are null or empty.", new object[]
							{
								(scopes == null) ? "null" : scopes,
								(applicationId == null) ? "null" : applicationId,
								(tenantId == null) ? "null" : tenantId
							});
							throw new SPException("Unable to create a noauth wopi token because scopes or appid are null or empty.");
						}
						ULS.SendTraceTag(16819418U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating a noauth wopi token with scopes: {0} and appid: {1} and tid: {2}.", new object[] { scopes, applicationId, tenantId });
						list.Add(new JsonWebTokenClaim("appid", applicationId));
						list.Add(new JsonWebTokenClaim("tid", tenantId));
						string text3 = "scp";
						if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenCreationForConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
						{
							text3 = "wopi_ap";
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WopiTokenTrimScopes))
						{
							string text4 = SPAppPermissionProvider.TransformPermissionsFromToken(scopes);
							list.Add(new JsonWebTokenClaim(text3, text4));
						}
						else
						{
							list.Add(new JsonWebTokenClaim(text3, scopes));
						}
					}
					else
					{
						list.Add(new JsonWebTokenClaim(SPServerToServerProtocolConstants.RequiresAuthenticationTokenClaimType, "true"));
					}
					JsonWebSecurityToken jsonWebSecurityToken = new JsonWebSecurityToken("local", "*", DateTime.UtcNow, DateTime.UtcNow, list);
					OAuth2EndpointIdentity oauth2EndpointIdentity = OAuth2EndpointIdentity.Create(text, text2, endpointAddress);
					SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken;
					if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && isAppRequest)
					{
						rawSecurityToken = SPOAuth2SecurityTokenManager.RequestRawAppPlusUserWopiToken(oauth2EndpointIdentity, jsonWebSecurityToken, applicationContext, shortLived, spidentityContext.IsAppOnly);
					}
					else
					{
						rawSecurityToken = SPOAuth2SecurityTokenManager.RequestRawLoopbackToken(oauth2EndpointIdentity, jsonWebSecurityToken, applicationContext);
					}
					validTo = rawSecurityToken.ValidTo;
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackToken, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.IssueLoopbackTokenLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
					ULS.SendTraceTag(6624847U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "S2S Verification Loopback Token: {0}", new object[] { SPOAuth2SecurityTokenManager.GetCompactJwtDisplayString(rawSecurityToken.Value) });
					value = rawSecurityToken.Value;
				}
				catch (ThreadAbortException)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
					throw;
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.IssueLoopbackTokenErrors, 1L);
					ULS.SendExceptionTag(6624848U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					throw;
				}
			}
			return value;
		}

		// Token: 0x06012923 RID: 76067 RVA: 0x007204E8 File Offset: 0x0071E6E8
		private static SPOAuth2SecurityTokenManager.RawSecurityToken RequestRawLoopbackToken(OAuth2EndpointIdentity endpointIdentity, JsonWebSecurityToken onBehalfOf, string applicationContext)
		{
			int num = 0;
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext != null && spserviceContext.SiteSubscriptionId != null)
			{
				Guid id = spserviceContext.SiteSubscriptionId.Id;
				SPIPAddressPolicyManager manager = SPIPAddressPolicyManager.GetManager(spserviceContext.SiteSubscriptionId.Id);
				if (manager != null)
				{
					num = manager.IPAddressWACTokenLifetime;
					ULS.SendTraceTag(18923554U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IPAddressEnforcement: Tenant is configured for loopback lifetime of:{0} minutes", new object[] { num });
				}
				else
				{
					ULS.SendTraceTag(18923555U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "IPAddressEnforcement: Tenant is not configured for IPAddress Policy, or no SPIPAddressPolicyManager returned");
				}
			}
			else
			{
				ULS.SendTraceTag(18923584U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IPAddressEnforcement:Couldn't get SPServiceContext or SubscriptionId, therefore using default loopback lifetime");
			}
			RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
			{
				RequestType = "loopback/issue",
				AppliesTo = endpointIdentity.ToString(),
				OnBehalfOf = onBehalfOf,
				ApplicationContext = applicationContext,
				LoopbackLifetime = num
			};
			RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
			return new SPOAuth2SecurityTokenManager.RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
		}

		// Token: 0x06012924 RID: 76068 RVA: 0x007205F4 File Offset: 0x0071E7F4
		private static SPOAuth2SecurityTokenManager.RawSecurityToken RequestRawAppPlusUserWopiToken(OAuth2EndpointIdentity endpointIdentity, JsonWebSecurityToken onBehalfOf, string applicationContext, bool shortLived, bool isAppOnlyToken)
		{
			RequestApplicationSecurityToken requestApplicationSecurityToken = new RequestApplicationSecurityToken
			{
				AppliesTo = endpointIdentity.ToString(),
				OnBehalfOf = onBehalfOf,
				ApplicationContext = applicationContext
			};
			if (shortLived)
			{
				requestApplicationSecurityToken.RequestType = "preauthwopi/issue";
			}
			else
			{
				requestApplicationSecurityToken.RequestType = "appplususerwopi/issue";
				if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/10/2016", "WopiAppOnlyTokenFeature") && isAppOnlyToken)
				{
					requestApplicationSecurityToken.RequestType = "apponlywopi/issue";
				}
			}
			RequestApplicationSecurityTokenResponse requestApplicationSecurityTokenResponse = SPApplicationSecurityTokenServiceClient.RequestSelfIssuedToken(requestApplicationSecurityToken);
			return new SPOAuth2SecurityTokenManager.RawSecurityToken(requestApplicationSecurityTokenResponse.RawToken, requestApplicationSecurityTokenResponse.ValidFrom, requestApplicationSecurityTokenResponse.ValidTo);
		}

		// Token: 0x06012925 RID: 76069 RVA: 0x00720681 File Offset: 0x0071E881
		internal static string GetJwtDisplayString(JsonWebSecurityToken token)
		{
			if (token == null)
			{
				return "(null)";
			}
			return token.ToString();
		}

		// Token: 0x06012926 RID: 76070 RVA: 0x00720694 File Offset: 0x0071E894
		internal static string GetCompactJwtDisplayString(string jwtString)
		{
			string text = string.Empty;
			if (jwtString != null)
			{
				int num = jwtString.IndexOf('.', 0);
				if (++num > 0)
				{
					num = jwtString.IndexOf('.', num);
					if (num >= 0)
					{
						text = jwtString.Substring(0, num);
					}
				}
			}
			return text;
		}

		// Token: 0x06012927 RID: 76071 RVA: 0x007206D4 File Offset: 0x0071E8D4
		private static bool TryGetAuthenticationRealm(SPServiceContext serviceContext, out string authenticationRealm)
		{
			bool flag = false;
			authenticationRealm = null;
			try
			{
				if (SPKillSwitch.IsActivated(SPOAuth2SecurityTokenManager.CachedAuthenticationRealmKillSwitch, "08/12/2016", "SPPOP_CachedAuthenticationRealmKillSwitch"))
				{
					authenticationRealm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
					if (!string.IsNullOrEmpty(authenticationRealm))
					{
						ULS.SendTraceTag(19793878U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from SPSecurityTokenServiceDiscoveryManager. Realm: '{0}'.", new object[] { flag });
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(19793879U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm.");
					}
				}
				else if (null == serviceContext)
				{
					ULS.SendTraceTag(19793880U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm as service context is null.");
				}
				else if (SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(serviceContext, out authenticationRealm) && !string.IsNullOrEmpty(authenticationRealm))
				{
					ULS.SendTraceTag(19793881U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from realm cache. Realm: '{0}'.", new object[] { authenticationRealm });
					flag = true;
				}
				else
				{
					string text;
					authenticationRealm = (text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(serviceContext));
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(19793882U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Acquired realm from subscription settings. Realm: '{0}'.", new object[] { authenticationRealm });
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(19793883U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Could not acquire realm.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19793884U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An exception ocurred while acquiring authentication realm. Details: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0400C3A2 RID: 50082
		private static readonly Guid CachedAuthenticationRealmKillSwitch = new Guid("F7D95F1F-0575-48DD-888C-6B96CAB2234A");

		// Token: 0x0400C3A3 RID: 50083
		private static readonly Guid ESTSCacheKillSwitch = new Guid("6fb777bd-5db3-4e81-ad55-06708dc49e1f");

		// Token: 0x0400C3A4 RID: 50084
		private static readonly Guid TokenIssueTimerKillSwitch = new Guid("8280c81c-38dd-4b8c-88ff-fc5e6e265d65");

		// Token: 0x0400C3A5 RID: 50085
		private static readonly Guid ESTSAddToLocalCacheIfFoundinDCKillSwitch = new Guid("EFFCA548-1A4A-4F43-8478-0DAC939BF5D8");

		// Token: 0x0400C3A6 RID: 50086
		private static readonly Guid ESTSGenerateApplicationTokenCacheExpirationWindow = new Guid("0358EBDF-3925-4FDC-A38D-0B5B25475AE6");

		// Token: 0x0400C3A7 RID: 50087
		private static Guid LoggingKillSwitch = new Guid("37f1e21e-3549-4682-8ab7-3ecc3b0cd58b");

		// Token: 0x0400C3A8 RID: 50088
		private static readonly SPWeakReferenceMruCache<SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey, SPOAuth2SecurityTokenManager.RawSecurityToken> s_ActorTokenCache = SPOAuth2SecurityTokenManager.InitializeActorTokenCache();

		// Token: 0x0400C3A9 RID: 50089
		[ThreadStatic]
		private static Random rd;

		// Token: 0x02001D51 RID: 7505
		private sealed class SPOAuth2SecurityTokenCacheKey
		{
			// Token: 0x0601292A RID: 76074 RVA: 0x007208D4 File Offset: 0x0071EAD4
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
				this._nameIdentifier = string.Intern(nameIdentifier);
				this._tokenType = tokenType;
				this._endpointIdentity = endpointIdentity;
			}

			// Token: 0x0601292B RID: 76075 RVA: 0x00720923 File Offset: 0x0071EB23
			public override string ToString()
			{
				return this._nameIdentifier + this._tokenType.ToString() + this._endpointIdentity.ToString();
			}

			// Token: 0x0601292C RID: 76076 RVA: 0x0072094B File Offset: 0x0071EB4B
			public override int GetHashCode()
			{
				return this._nameIdentifier.GetHashCode() ^ this._tokenType.GetHashCode() ^ this._endpointIdentity.GetHashCode();
			}

			// Token: 0x0601292D RID: 76077 RVA: 0x00720978 File Offset: 0x0071EB78
			public override bool Equals(object obj)
			{
				if (obj == null)
				{
					return false;
				}
				SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey spoauth2SecurityTokenCacheKey = obj as SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey;
				return spoauth2SecurityTokenCacheKey != null && this._nameIdentifier == spoauth2SecurityTokenCacheKey._nameIdentifier && this._tokenType == spoauth2SecurityTokenCacheKey._tokenType && this._endpointIdentity == spoauth2SecurityTokenCacheKey._endpointIdentity;
			}

			// Token: 0x0601292E RID: 76078 RVA: 0x007209CE File Offset: 0x0071EBCE
			public bool Equals(SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey other)
			{
				return other != null && this._nameIdentifier == other._nameIdentifier && this._tokenType == other._tokenType && this._endpointIdentity == other._endpointIdentity;
			}

			// Token: 0x0601292F RID: 76079 RVA: 0x00720A10 File Offset: 0x0071EC10
			public static bool operator ==(SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey a, SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey b)
			{
				return object.ReferenceEquals(a, b) || (a != null && b != null && a._nameIdentifier == b._nameIdentifier && a._tokenType == b._tokenType && a._endpointIdentity == b._endpointIdentity);
			}

			// Token: 0x06012930 RID: 76080 RVA: 0x00720A62 File Offset: 0x0071EC62
			public static bool operator !=(SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey a, SPOAuth2SecurityTokenManager.SPOAuth2SecurityTokenCacheKey b)
			{
				return !(a == b);
			}

			// Token: 0x0400C3AB RID: 50091
			private string _nameIdentifier;

			// Token: 0x0400C3AC RID: 50092
			private SPOAuth2SecurityTokenType _tokenType;

			// Token: 0x0400C3AD RID: 50093
			private OAuth2EndpointIdentity _endpointIdentity;
		}

		// Token: 0x02001D52 RID: 7506
		internal sealed class RawSecurityToken : SecurityToken
		{
			// Token: 0x06012931 RID: 76081 RVA: 0x00720A70 File Offset: 0x0071EC70
			public RawSecurityToken(string rawToken, DateTime validFrom, DateTime validTo)
			{
				this._rawToken = rawToken;
				this._validFrom = validFrom;
				this._validTo = validTo;
				this._correlationId = ULS.CorrelationGet().ToString("D");
			}

			// Token: 0x17005A1A RID: 23066
			// (get) Token: 0x06012932 RID: 76082 RVA: 0x00720AB0 File Offset: 0x0071ECB0
			public override string Id
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x17005A1B RID: 23067
			// (get) Token: 0x06012933 RID: 76083 RVA: 0x00720AB7 File Offset: 0x0071ECB7
			public override ReadOnlyCollection<SecurityKey> SecurityKeys
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			// Token: 0x17005A1C RID: 23068
			// (get) Token: 0x06012934 RID: 76084 RVA: 0x00720ABE File Offset: 0x0071ECBE
			public override DateTime ValidFrom
			{
				get
				{
					return this._validFrom;
				}
			}

			// Token: 0x17005A1D RID: 23069
			// (get) Token: 0x06012935 RID: 76085 RVA: 0x00720AC6 File Offset: 0x0071ECC6
			public override DateTime ValidTo
			{
				get
				{
					return this._validTo;
				}
			}

			// Token: 0x17005A1E RID: 23070
			// (get) Token: 0x06012936 RID: 76086 RVA: 0x00720ACE File Offset: 0x0071ECCE
			public string Value
			{
				get
				{
					return this._rawToken;
				}
			}

			// Token: 0x17005A1F RID: 23071
			// (get) Token: 0x06012937 RID: 76087 RVA: 0x00720AD6 File Offset: 0x0071ECD6
			public string OriginalCorrelationId
			{
				get
				{
					return this._correlationId;
				}
			}

			// Token: 0x0400C3AE RID: 50094
			private string _rawToken;

			// Token: 0x0400C3AF RID: 50095
			private DateTime _validFrom;

			// Token: 0x0400C3B0 RID: 50096
			private DateTime _validTo;

			// Token: 0x0400C3B1 RID: 50097
			private string _correlationId;
		}
	}
}
