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

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D49 RID: 7497
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPOAuth2BearerCredentials : OAuth2BearerCredentials
	{
		// Token: 0x060128CC RID: 75980 RVA: 0x0071C674 File Offset: 0x0071A874
		private SPOAuth2BearerCredentials(SPServiceContext serviceContext, string clientId, string realm, SPIdentityContext identity)
			: this(serviceContext, clientId, realm, identity, SPIssuerType.ACS, null)
		{
		}

		// Token: 0x060128CD RID: 75981 RVA: 0x0071C684 File Offset: 0x0071A884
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
			this._serviceContext = serviceContext;
			this._identity = identity;
			this._clientId = clientId;
			this._realm = realm;
			this._issuerType = issuerType;
			this._scopes = scopes;
			this._clientAppId = string.Empty;
			this._roles = string.Empty;
			this._identityType = SPIncomingOAuthIdentityType.NotSet;
			this._crossTenant = false;
			this._crossGeo = false;
			this._getResourceFrom401Challange = false;
			this._resource = null;
		}

		// Token: 0x17005A0E RID: 23054
		// (get) Token: 0x060128CE RID: 75982 RVA: 0x0071C720 File Offset: 0x0071A920
		private string ClientId
		{
			get
			{
				return this._clientId;
			}
		}

		// Token: 0x17005A0F RID: 23055
		// (get) Token: 0x060128CF RID: 75983 RVA: 0x0071C728 File Offset: 0x0071A928
		private string Realm
		{
			get
			{
				return this._realm;
			}
		}

		// Token: 0x17005A10 RID: 23056
		// (get) Token: 0x060128D0 RID: 75984 RVA: 0x0071C730 File Offset: 0x0071A930
		// (set) Token: 0x060128D1 RID: 75985 RVA: 0x0071C738 File Offset: 0x0071A938
		public bool CrossTenant
		{
			get
			{
				return this._crossTenant;
			}
			set
			{
				this._crossTenant = value;
			}
		}

		// Token: 0x17005A11 RID: 23057
		// (get) Token: 0x060128D2 RID: 75986 RVA: 0x0071C741 File Offset: 0x0071A941
		// (set) Token: 0x060128D3 RID: 75987 RVA: 0x0071C749 File Offset: 0x0071A949
		public bool ServiceAsserted
		{
			get
			{
				return this._serviceAsserted;
			}
			set
			{
				this._serviceAsserted = value;
			}
		}

		// Token: 0x17005A12 RID: 23058
		// (get) Token: 0x060128D4 RID: 75988 RVA: 0x0071C752 File Offset: 0x0071A952
		// (set) Token: 0x060128D5 RID: 75989 RVA: 0x0071C75A File Offset: 0x0071A95A
		public bool CrossGeo
		{
			get
			{
				return this._crossGeo;
			}
			set
			{
				this._crossGeo = value;
			}
		}

		// Token: 0x17005A13 RID: 23059
		// (get) Token: 0x060128D6 RID: 75990 RVA: 0x0071C763 File Offset: 0x0071A963
		// (set) Token: 0x060128D7 RID: 75991 RVA: 0x0071C76B File Offset: 0x0071A96B
		private bool GetResourceFrom401Challange
		{
			get
			{
				return this._getResourceFrom401Challange;
			}
			set
			{
				this._getResourceFrom401Challange = value;
			}
		}

		// Token: 0x060128D8 RID: 75992 RVA: 0x0071C774 File Offset: 0x0071A974
		public static SPOAuth2BearerCredentials Create(SPIdentityContext identity)
		{
			return SPOAuth2BearerCredentials.Create(identity, null, null);
		}

		// Token: 0x060128D9 RID: 75993 RVA: 0x0071C780 File Offset: 0x0071A980
		public static SPOAuth2BearerCredentials Create(SPIdentityContext identity, string clientId, string realm)
		{
			SPOAuth2BearerCredentials spoauth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, clientId, realm, identity);
			spoauth2BearerCredentials._isM4ElevationBehaviorEnabled = true;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2168397U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", new object[] { spoauth2BearerCredentials.ToString() });
			}
			return spoauth2BearerCredentials;
		}

		// Token: 0x060128DA RID: 75994 RVA: 0x0071C7D8 File Offset: 0x0071A9D8
		public static SPOAuth2BearerCredentials CreateESTSCredential(SPIdentityContext identity, string scopes)
		{
			return SPOAuth2BearerCredentials.CreateESTSCredential(identity, scopes, null);
		}

		// Token: 0x060128DB RID: 75995 RVA: 0x0071C7E4 File Offset: 0x0071A9E4
		public static SPOAuth2BearerCredentials CreateESTSCredential(SPIdentityContext identity, string scopes, string realm)
		{
			SPOAuth2BearerCredentials spoauth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, null, realm, identity, SPIssuerType.ESTS, scopes);
			spoauth2BearerCredentials._isM4ElevationBehaviorEnabled = true;
			ULS.SendTraceTag(19224074U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Created OAuth2 bearer credentials for ESTS: realm: {0}, scopes: {1}", new object[] { realm, scopes });
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(19224075U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", new object[] { spoauth2BearerCredentials.ToString() });
			}
			return spoauth2BearerCredentials;
		}

		// Token: 0x060128DC RID: 75996 RVA: 0x0071C864 File Offset: 0x0071AA64
		public static SPOAuth2BearerCredentials CreateESTSCredential()
		{
			SPOutgoingContext withoutCreating = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
			SPOAuth2BearerCredentials spoauth2BearerCredentials;
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(19224076U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Context is null.");
				spoauth2BearerCredentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, null);
			}
			else
			{
				spoauth2BearerCredentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, withoutCreating.ScpClaim, null);
				spoauth2BearerCredentials._clientAppId = withoutCreating.ClientAppId;
				spoauth2BearerCredentials._identityType = withoutCreating.IdentityType;
				spoauth2BearerCredentials._roles = withoutCreating.RoleClaim;
				ULS.SendTraceTag(19224077U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Request Context: ClientAppId = {0} IdentityType = {1} Scopes = {2} Roles = {3}", new object[]
				{
					spoauth2BearerCredentials._clientAppId,
					spoauth2BearerCredentials._identityType.ToString(),
					spoauth2BearerCredentials._scopes,
					spoauth2BearerCredentials._roles
				});
			}
			return spoauth2BearerCredentials;
		}

		// Token: 0x060128DD RID: 75997 RVA: 0x0071C928 File Offset: 0x0071AB28
		private string GetAcsBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
		{
			if (webRequest == null)
			{
				throw new ArgumentNullException("webRequest");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (!localOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(webRequest.RequestUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("RequestRequiresSSL", new object[] { webRequest.RequestUri.ToString() }));
			}
			SPSecurityTokenServiceConnectionInformation spsecurityTokenServiceConnectionInformation;
			HttpAuthenticationChallenge httpAuthenticationChallenge;
			if (localOrThrow.HybridStsSelectionEnabled)
			{
				this.SelectTokenIssuer(challenges, out spsecurityTokenServiceConnectionInformation, out httpAuthenticationChallenge);
			}
			else
			{
				this.SelectTokenIssuerForBackwardCompatibility(challenges, out spsecurityTokenServiceConnectionInformation, out httpAuthenticationChallenge);
			}
			if (httpAuthenticationChallenge == null)
			{
				return null;
			}
			OAuth2EndpointIdentity oauth2EndpointIdentity = this.DiscoverEndpointIdentity(httpAuthenticationChallenge, webRequest);
			SPOAuth2SecurityTokenType spoauth2SecurityTokenType;
			IEnumerable<JsonWebTokenClaim> enumerable;
			if (this._identity.IsElevated || (this._isM4ElevationBehaviorEnabled && SPIdentityContext.IsThreadElevated) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthMakeSystemTenantAppOnly) && this._identity.IsSystemTenant))
			{
				ULS.SendTraceTag(2168398U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using elevated OAuth2 bearer credentials.");
				if (this.CrossTenant)
				{
					ULS.SendTraceTag(20227226U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Making a Cross Tenant Call.");
					spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.CrossTenant;
					this.DiscoverClientProperties(httpAuthenticationChallenge, webRequest);
				}
				else
				{
					spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
				}
				enumerable = null;
			}
			else
			{
				ULS.SendTraceTag(2168399U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Using delegated user OAuth2 bearer credentials.");
				spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.ApplicationAsUser;
				enumerable = this._identity.GetOutboundS2SClaims();
			}
			string text = string.Empty;
			string text2 = string.Empty;
			if (this.CrossTenant)
			{
				text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(this._serviceContext);
				ULS.SendTraceTag(20227227U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm: '{0}' Target Realm: '{1}'.", new object[] { text, this._realm });
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(20227228U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is null");
					throw new SPException("Home Realm is null.");
				}
				if (text.Equals(this._realm, StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(20227229U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is equal to target realm. It's not allowed in cross tenant mode.");
					throw new SPException("Home Realm is equal to target realm. It's not allowed in cross tenant mode.");
				}
				if (null != webRequest.RequestUri)
				{
					text2 = webRequest.RequestUri.GetLeftPart(UriPartial.Authority);
				}
				ULS.SendTraceTag(20227230U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Audaince URL: '{0}'.", new object[] { text2 });
			}
			string text3 = SPOAuth2SecurityTokenManager.IssueBearerTokenString(this._serviceContext, spsecurityTokenServiceConnectionInformation, oauth2EndpointIdentity, spoauth2SecurityTokenType, enumerable, text, this._realm, text2);
			try
			{
				string readableTokenString = SPOAuth2SecurityTokenManager.GetReadableTokenString(text3);
				ULS.SendTraceTag(19224078U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "OAuth Outgoing Token: {0}", new object[] { readableTokenString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19224079U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Exception while decoding token: {0}", new object[] { ex.ToString() });
			}
			if (webRequest != null)
			{
				webRequest.Headers.Remove(HttpRequestHeader.Authorization);
			}
			return text3;
		}

		// Token: 0x060128DE RID: 75998 RVA: 0x0071CBF8 File Offset: 0x0071ADF8
		internal override string GetBearerToken(HttpAuthenticationChallenge[] challenges, WebRequest webRequest)
		{
			if (this._issuerType == SPIssuerType.ACS)
			{
				ULS.SendTraceTag(19224080U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Get ACS bearer token.");
				return this.GetAcsBearerToken(challenges, webRequest);
			}
			if (webRequest == null)
			{
				throw new ArgumentNullException("webRequest");
			}
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (!localOrThrow.AllowOAuthOverHttp && !Uri.UriSchemeHttps.Equals(webRequest.RequestUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(19224081U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "OAuth request transport requirement failure.");
				throw new SPException(SPResource.GetString("RequestRequiresSSL", new object[] { webRequest.RequestUri.ToString() }));
			}
			SPTrustedSecurityTokenService providerByName = localOrThrow.TrustedSecurityTokenServices.GetProviderByName("EvoSTS-Trust");
			if (null == providerByName)
			{
				ULS.SendTraceTag(19224082U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "ESTS trusted issuer does not exist.");
				throw new InvalidOperationException("ESTS SPTrustedSecurityTokenService does not exist.");
			}
			HttpAuthenticationChallenge httpAuthenticationChallenge;
			this.Select401Challenge(challenges, providerByName, out httpAuthenticationChallenge);
			if (httpAuthenticationChallenge == null)
			{
				ULS.SendTraceTag(19224083U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Fail to authenticate, 401 challenge is not selected.");
				return null;
			}
			this.DiscoverClientProperties(httpAuthenticationChallenge, webRequest);
			ULS.SendTraceTag(19224084U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Realm being used is: {0}.", new object[] { this._realm });
			if (!SPOAuth2BearerCredentials.VerifyHomeRealm(this._serviceContext, this._identity, this._realm))
			{
				ULS.SendTraceTag(19224085U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Home realm and specified realm is not same.");
				throw new SPException("Home realm and specified realm is not same.");
			}
			string text;
			if (string.IsNullOrEmpty(this._resource))
			{
				text = webRequest.RequestUri.GetLeftPart(UriPartial.Authority);
				ULS.SendTraceTag(19224086U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Resource found from httpWebRequest {0}.", new object[] { text });
			}
			else
			{
				text = this._resource;
				ULS.SendTraceTag(21501956U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Resource found from 401 challange {0}.", new object[] { text });
			}
			IEnumerable<global::System.Security.Claims.Claim> enumerable;
			if (this._identity.IsElevated || (this._isM4ElevationBehaviorEnabled && SPIdentityContext.IsThreadElevated) || (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOAuthMakeSystemTenantAppOnly) && this._identity.IsSystemTenant))
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenServiceAssertedAppV1ForOutgoing))
				{
					ULS.SendTraceTag(36533661U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "IsAppOnly: '{0}', ScopesIsEmpty: '{1}', ClientAppIdIsEmpty: '{2}'.", new object[]
					{
						this._identityType == SPIncomingOAuthIdentityType.ApplicationOnly,
						string.IsNullOrEmpty(this._scopes),
						string.IsNullOrEmpty(this._clientAppId)
					});
					if (this.ServiceAsserted)
					{
						ULS.SendTraceTag(36533662U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct Service Asserted App V1 for SP outgoing.");
						enumerable = this.GetServiceAssertedAppV1Claims();
					}
					else
					{
						ULS.SendTraceTag(36533663U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using elevated OAuth2 bearer credentials for ESTS.");
						enumerable = null;
					}
				}
				else
				{
					ULS.SendTraceTag(19224087U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using elevated OAuth2 bearer credentials for ESTS.");
					enumerable = null;
				}
			}
			else
			{
				ULS.SendTraceTag(19224088U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using delegated user OAuth2 bearer credentials for ESTS.");
				if (this._identityType == SPIncomingOAuthIdentityType.ApplicationOnly)
				{
					if (!string.IsNullOrEmpty(this._clientAppId))
					{
						ULS.SendTraceTag(19224089U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct Service Asserted App V1.");
						enumerable = this.GetServiceAssertedAppV1Claims();
					}
					else
					{
						ULS.SendTraceTag(19224090U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Client AppId is not set on outgoing token context, so use ESTS AppOnly.");
						enumerable = null;
					}
				}
				else
				{
					ULS.SendTraceTag(19224091U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Construct App Asserted User V1.");
					enumerable = this.GetAppAssertedUserV1Claims();
				}
			}
			string text2 = SPOAuth2SecurityTokenManager.IssueESTSBearerTokenString(providerByName, text, this._realm, enumerable, webRequest);
			try
			{
				string readableTokenString = SPOAuth2SecurityTokenManager.GetReadableTokenString(text2);
				ULS.SendTraceTag(19224092U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "OAuth Outgoing Token: {0}", new object[] { readableTokenString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19224093U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Exception while decoding token: {0}", new object[] { ex.ToString() });
			}
			if (webRequest != null)
			{
				webRequest.Headers.Remove(HttpRequestHeader.Authorization);
			}
			return text2;
		}

		// Token: 0x060128DF RID: 75999 RVA: 0x0071D000 File Offset: 0x0071B200
		private static bool VerifyHomeRealm(SPServiceContext serviceContext, SPIdentityContext identityContext, string realm)
		{
			if (null == serviceContext)
			{
				ULS.SendTraceTag(19224094U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "ServiceContext is null.");
				throw new ArgumentNullException("serviceContext");
			}
			string text;
			if (identityContext != null && identityContext.IsSystemTenant)
			{
				ULS.SendTraceTag(19224095U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Current SPIdentity is SystemTenant Identity: {0}.", new object[] { identityContext.IsSystemTenant });
				text = SPFarm.LocalOrThrow.SystemTenantRealm;
				ULS.SendTraceTag(19224096U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Can retrieve system tenant realm for context: '{0}'. value: '{1}'", new object[]
				{
					null != text,
					text
				});
			}
			else
			{
				text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			}
			if (text == null)
			{
				ULS.SendTraceTag(19224097U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm is null");
				return false;
			}
			ULS.SendTraceTag(19224098U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Home Realm: '{0}'. Specified Realm: '{1}'", new object[] { text, realm });
			return text.Equals(realm, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x060128E0 RID: 76000 RVA: 0x0071D358 File Offset: 0x0071B558
		internal IEnumerable<global::System.Security.Claims.Claim> GetServiceAssertedAppV1Claims()
		{
			yield return new global::System.Security.Claims.Claim("ver", "service_asserted_app_v1");
			yield return new global::System.Security.Claims.Claim("tid", this._realm);
			string value = string.Empty;
			if (!string.IsNullOrEmpty(this._roles))
			{
				value = this._roles;
			}
			yield return new global::System.Security.Claims.Claim("roles", value);
			value = "00000003-0000-0ff1-ce00-000000000000";
			if (!string.IsNullOrEmpty(this._clientAppId))
			{
				value = this._clientAppId;
			}
			yield return new global::System.Security.Claims.Claim("clientappid", value);
			yield return new global::System.Security.Claims.Claim("appid", "00000003-0000-0ff1-ce00-000000000000");
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenServiceAssertedAppV1ForOutgoing))
			{
				value = string.Empty;
				if (!string.IsNullOrEmpty(this._scopes) && string.IsNullOrEmpty(this._roles))
				{
					value = SPOAuth2BearerCredentials.CovertToJsonArray(this._scopes);
				}
				yield return new global::System.Security.Claims.Claim("roles", value);
			}
			yield break;
		}

		// Token: 0x060128E1 RID: 76001 RVA: 0x0071D378 File Offset: 0x0071B578
		private static string CovertToJsonArray(string str)
		{
			if (string.IsNullOrWhiteSpace(str))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in str.Split(new char[] { ',' }))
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

		// Token: 0x060128E2 RID: 76002 RVA: 0x0071D7E0 File Offset: 0x0071B9E0
		internal IEnumerable<global::System.Security.Claims.Claim> GetAppAssertedUserV1Claims()
		{
			if (this._identity.IsAppOnly)
			{
				ULS.SendTraceTag(19224099U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Do not create outbound claims for app only identity.");
				throw new NotSupportedException("Do not know how to create outbound claims for app only identity");
			}
			if (this._identity.IsElevated)
			{
				ULS.SendTraceTag(19224128U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Return no outbound claims for the elevated identity.");
				throw new NotSupportedException("Do not know how to create outbound claims for elevated identity");
			}
			if (this._identity.IsSystemTenant)
			{
				ULS.SendTraceTag(19224129U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Return no outbound claims for the system tenant identity.");
				throw new NotSupportedException("Do not know how to create outbound claims for System Tenant");
			}
			if (!string.IsNullOrEmpty(this._identity.UPN))
			{
				yield return new global::System.Security.Claims.Claim("upn", this._identity.UPN);
				if (!string.IsNullOrEmpty(this._identity.NameId))
				{
					yield return new global::System.Security.Claims.Claim("puid", this._identity.NameId);
				}
				yield return new global::System.Security.Claims.Claim("ver", "app_asserted_user_v1");
				yield return new global::System.Security.Claims.Claim("tid", this._realm);
				string value = string.Empty;
				if (!string.IsNullOrEmpty(this._scopes))
				{
					value = this._scopes;
				}
				yield return new global::System.Security.Claims.Claim("scp", value);
				value = "00000003-0000-0ff1-ce00-000000000000";
				if (!string.IsNullOrEmpty(this._clientAppId))
				{
					value = this._clientAppId;
				}
				yield return new global::System.Security.Claims.Claim("clientappid", value);
				yield return new global::System.Security.Claims.Claim("appid", "00000003-0000-0ff1-ce00-000000000000");
				if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.IPAddressClaimForOAuthOutgoing, "02/04/2018", "SPPOP_IPAddressClaimForOAuthOutgoingKillSwitch"))
				{
					SPOutgoingContext reqCtx = SPThreadContext.GetWithoutCreating<SPOutgoingContext>();
					if (reqCtx != null && !string.IsNullOrWhiteSpace(reqCtx.IPAddress))
					{
						ULS.SendTraceTag(35774995U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Add IP Address of user.");
						yield return new global::System.Security.Claims.Claim(SPServerToServerProtocolConstants.IPAddressClaimType, reqCtx.IPAddress);
					}
				}
				yield break;
			}
			ULS.SendTraceTag(19224130U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "UPN value is null or empty.");
			throw new NotSupportedException("UPN is Null");
		}

		// Token: 0x060128E3 RID: 76003 RVA: 0x0071D800 File Offset: 0x0071BA00
		private void Select401Challenge(HttpAuthenticationChallenge[] challenges, SPTrustedSecurityTokenService trustedProvider, out HttpAuthenticationChallenge selectedChallenge)
		{
			selectedChallenge = null;
			if (challenges != null)
			{
				foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
				{
					if (httpAuthenticationChallenge != null)
					{
						ULS.SendTraceTag(19224131U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "401 challenge is {0}.", new object[] { httpAuthenticationChallenge.ToString() });
						if (selectedChallenge == null)
						{
							selectedChallenge = httpAuthenticationChallenge;
						}
						foreach (string text in httpAuthenticationChallenge.TrustedIssuers)
						{
							if (SPTrustedIssuerComparer.Matches(text, trustedProvider.RegisteredIssuerName))
							{
								selectedChallenge = httpAuthenticationChallenge;
								return;
							}
						}
					}
				}
				if (selectedChallenge == null)
				{
					ULS.SendTraceTag(19224132U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "No 401 challenge is selected.");
					return;
				}
				ULS.SendTraceTag(19224133U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Selected 401 challenge is {0}.", new object[] { selectedChallenge.ToString() });
			}
		}

		// Token: 0x060128E4 RID: 76004 RVA: 0x0071D8F8 File Offset: 0x0071BAF8
		private void SelectTokenIssuer(HttpAuthenticationChallenge[] challenges, out SPSecurityTokenServiceConnectionInformation stsInfo, out HttpAuthenticationChallenge selectedChallenge)
		{
			stsInfo = null;
			selectedChallenge = null;
			if (challenges != null)
			{
				string nameIdentifier = SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier;
				foreach (HttpAuthenticationChallenge httpAuthenticationChallenge in challenges)
				{
					if (httpAuthenticationChallenge != null)
					{
						if (selectedChallenge == null)
						{
							selectedChallenge = httpAuthenticationChallenge;
						}
						if (SPKillSwitch.IsActivated(SPOAuth2BearerCredentials.CrossGeoKillSwitch, "11/28/2017", "SPPOP_CrossGeoKillSwitch") || !this.CrossGeo)
						{
							foreach (string text in httpAuthenticationChallenge.TrustedIssuers)
							{
								if (SPTrustedIssuerComparer.Matches(text, nameIdentifier))
								{
									selectedChallenge = httpAuthenticationChallenge;
									stsInfo = null;
									return;
								}
							}
						}
					}
				}
				if (!this.CrossTenant)
				{
					SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(this._serviceContext, this._identity, out stsInfo);
				}
			}
		}

		// Token: 0x060128E5 RID: 76005 RVA: 0x0071D9CC File Offset: 0x0071BBCC
		private void DiscoverClientProperties(HttpAuthenticationChallenge challenge, WebRequest webRequest)
		{
			this._realm = SPOAuth2BearerCredentials.ResolveChallengeParameter(challenge, "realm", this._realm);
			if (this.GetResourceFrom401Challange)
			{
				this._resource = SPOAuth2BearerCredentials.ResolveChallengeParameter(challenge, "resource", this._resource);
			}
		}

		// Token: 0x060128E6 RID: 76006 RVA: 0x0071DA04 File Offset: 0x0071BC04
		private OAuth2EndpointIdentity DiscoverEndpointIdentity(HttpAuthenticationChallenge challenge, WebRequest webRequest)
		{
			string text = SPOAuth2BearerCredentials.ResolveChallengeParameter(challenge, "realm", this._realm);
			string text2 = SPOAuth2BearerCredentials.ResolveChallengeParameter(challenge, "client_id", this._clientId);
			return OAuth2EndpointIdentity.Create(text, text2, webRequest.RequestUri);
		}

		// Token: 0x060128E7 RID: 76007 RVA: 0x0071DA44 File Offset: 0x0071BC44
		private static string ResolveChallengeParameter(HttpAuthenticationChallenge challenge, string parameterName, string specifiedValue)
		{
			string text = null;
			if (challenge != null)
			{
				text = challenge.GetParameter(parameterName);
			}
			string text2;
			if (string.IsNullOrWhiteSpace(specifiedValue))
			{
				if (text == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Authentication {0} value must be specified either in the request or in the challenge.", new object[] { parameterName }));
				}
				text2 = text;
			}
			else
			{
				if (!string.IsNullOrWhiteSpace(text) && string.Compare(specifiedValue, text, StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The specified authentication {0} value '{1}' does not match the server authentication {0} value '{2}'.", new object[] { parameterName, specifiedValue, text }));
				}
				text2 = specifiedValue;
			}
			return text2;
		}

		// Token: 0x060128E8 RID: 76008 RVA: 0x0071DACE File Offset: 0x0071BCCE
		public static SPOAuth2BearerCredentials Create()
		{
			return SPOAuth2BearerCredentials.Create(null, null);
		}

		// Token: 0x060128E9 RID: 76009 RVA: 0x0071DAD8 File Offset: 0x0071BCD8
		public static SPOAuth2BearerCredentials Create(string clientId, string realm)
		{
			SPOAuth2BearerCredentials spoauth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, clientId, realm, SPIdentityContext.Current);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1869529U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created OAuth2 bearer credentials: {0}", new object[] { spoauth2BearerCredentials.ToString() });
			}
			return spoauth2BearerCredentials;
		}

		// Token: 0x060128EA RID: 76010 RVA: 0x0071DB30 File Offset: 0x0071BD30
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
			if (!this.CrossTenant)
			{
				SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(this._serviceContext, out stsInfo);
			}
		}

		// Token: 0x060128EB RID: 76011 RVA: 0x0071DB74 File Offset: 0x0071BD74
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
			ULS.SendTraceTag(1591302U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Serializing OAuth2 bearer credentials.");
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Serializing OAuth2 bearer credentials"))
			{
				try
				{
					SPOAuth2SecurityTokenType spoauth2SecurityTokenType = (this._identity.IsElevated ? SPOAuth2SecurityTokenType.ApplicationOnly : SPOAuth2SecurityTokenType.ApplicationAsUser);
					using (XmlWriter xmlWriter = JsonReaderWriterFactory.CreateJsonWriter(stream, Encoding.UTF8, false))
					{
						xmlWriter.WriteStartElement("root", null);
						xmlWriter.WriteAttributeString("type", "object");
						xmlWriter.WriteStartElement("typ");
						xmlWriter.WriteAttributeString("type", "number");
						xmlWriter.WriteValue((int)spoauth2SecurityTokenType);
						xmlWriter.WriteEndElement();
						if (SPOAuth2SecurityTokenType.ApplicationAsUser == spoauth2SecurityTokenType)
						{
							IEnumerable<Microsoft.IdentityModel.Claims.Claim> identityResolverClaims = this._identity.GetIdentityResolverClaims();
							byte[] identityKey = resolver.GetIdentityKey(identityResolverClaims);
							if (identityKey != null)
							{
								xmlWriter.WriteStartElement("idk");
								xmlWriter.WriteBase64(identityKey, 0, identityKey.Length);
								xmlWriter.WriteEndElement();
							}
						}
						if (this.ClientId != null)
						{
							xmlWriter.WriteElementString("cid", this.ClientId);
						}
						if (this.Realm != null)
						{
							xmlWriter.WriteElementString("rlm", this.Realm);
						}
						xmlWriter.WriteEndElement();
						xmlWriter.Flush();
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentials, 1L);
						SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.SerializeOAuthS2SCredentialsLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
					}
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.SerializeOAuthS2SCredentialsErrors, 1L);
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(1639771U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					}
					throw;
				}
			}
		}

		// Token: 0x060128EC RID: 76012 RVA: 0x0071DD64 File Offset: 0x0071BF64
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
			ULS.SendTraceTag(1591303U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Deserializing OAuth2 bearer credentials.");
			SPOAuth2BearerCredentials spoauth2BearerCredentials2;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Deserializing OAuth2 bearer credentials"))
			{
				try
				{
					SPOAuth2SecurityTokenType spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.Invalid;
					byte[] array = null;
					string text = null;
					string text2 = null;
					using (XmlDictionaryReader xmlDictionaryReader = JsonReaderWriterFactory.CreateJsonReader(stream, Encoding.UTF8, XmlDictionaryReaderQuotas.Max, null))
					{
						xmlDictionaryReader.MoveToContent();
						while (!xmlDictionaryReader.EOF)
						{
							if (xmlDictionaryReader.NodeType == XmlNodeType.Element)
							{
								if (xmlDictionaryReader.LocalName == "typ")
								{
									spoauth2SecurityTokenType = (SPOAuth2SecurityTokenType)xmlDictionaryReader.ReadElementContentAsInt();
									continue;
								}
								if (xmlDictionaryReader.LocalName == "idk")
								{
									array = xmlDictionaryReader.ReadElementContentAsBase64();
									continue;
								}
								if (xmlDictionaryReader.LocalName == "cid")
								{
									text = xmlDictionaryReader.ReadElementContentAsString();
									continue;
								}
								if (xmlDictionaryReader.LocalName == "rlm")
								{
									text2 = xmlDictionaryReader.ReadElementContentAsString();
									continue;
								}
							}
							xmlDictionaryReader.Read();
						}
					}
					if (spoauth2SecurityTokenType == SPOAuth2SecurityTokenType.Invalid)
					{
						throw new InvalidOperationException("Invalid credential type while reading credentials.");
					}
					IEnumerable<Microsoft.IdentityModel.Claims.Claim> enumerable;
					if (spoauth2SecurityTokenType == SPOAuth2SecurityTokenType.ApplicationOnly)
					{
						enumerable = null;
					}
					else
					{
						if (spoauth2SecurityTokenType != SPOAuth2SecurityTokenType.ApplicationAsUser)
						{
							throw new NotSupportedException("Unsupported credential type while reading credentials.");
						}
						if (SPSecurity.ImpersonatingSelf)
						{
							spoauth2SecurityTokenType = SPOAuth2SecurityTokenType.ApplicationOnly;
							enumerable = null;
						}
						else
						{
							if (array == null)
							{
								throw new InvalidOperationException("Invalid user identity key while reading credentials.");
							}
							enumerable = resolver.GetIdentityClaims(array);
							if (enumerable == null)
							{
								throw new InvalidOperationException("No claims resolved from user identity key while reading credentials.");
							}
						}
					}
					SPIdentityContext spidentityContext = SPIdentityContext.DoNotCallThisTemporaryApi(spoauth2SecurityTokenType, enumerable);
					SPOAuth2BearerCredentials spoauth2BearerCredentials = new SPOAuth2BearerCredentials(SPServiceContext.Current, text, text2, spidentityContext);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentials, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.DeserializeOAuthS2SCredentialsLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
					spoauth2BearerCredentials2 = spoauth2BearerCredentials;
				}
				catch (Exception ex)
				{
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.DeserializeOAuthS2SCredentialsErrors, 1L);
					if (!(ex is ThreadAbortException))
					{
						ULS.SendExceptionTag(1639772U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					}
					throw;
				}
			}
			return spoauth2BearerCredentials2;
		}

		// Token: 0x060128ED RID: 76013 RVA: 0x0071DFB0 File Offset: 0x0071C1B0
		public override string ToString()
		{
			string text;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (XmlDictionaryWriter xmlDictionaryWriter = JsonReaderWriterFactory.CreateJsonWriter(memoryStream, Encoding.UTF8, false))
					{
						xmlDictionaryWriter.WriteStartElement("root", null);
						xmlDictionaryWriter.WriteAttributeString("type", "object");
						if (this._clientId != null)
						{
							xmlDictionaryWriter.WriteStartElement("clientId");
							xmlDictionaryWriter.WriteValue(this._clientId);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (this._realm != null)
						{
							xmlDictionaryWriter.WriteStartElement("realm");
							xmlDictionaryWriter.WriteValue(this._realm);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (null != this._serviceContext.SiteSubscriptionId && this._serviceContext.SiteSubscriptionId != SPSiteSubscriptionIdentifier.Default)
						{
							xmlDictionaryWriter.WriteStartElement("siteSubscription");
							xmlDictionaryWriter.WriteValue(this._serviceContext.SiteSubscriptionId.ToString());
							xmlDictionaryWriter.WriteEndElement();
						}
						IEnumerable<JsonWebTokenClaim> enumerable = null;
						if (!this._identity.IsSystemTenant && !this._identity.IsElevated && (!this._isM4ElevationBehaviorEnabled || !SPIdentityContext.IsThreadElevated))
						{
							enumerable = this._identity.GetOutboundS2SClaims();
						}
						if (this._identity != null && enumerable != null)
						{
							xmlDictionaryWriter.WriteStartElement("claims");
							xmlDictionaryWriter.WriteAttributeString("type", "object");
							foreach (JsonWebTokenClaim jsonWebTokenClaim in enumerable)
							{
								xmlDictionaryWriter.WriteStartElement(jsonWebTokenClaim.ClaimType);
								xmlDictionaryWriter.WriteValue(jsonWebTokenClaim.Value);
								xmlDictionaryWriter.WriteEndElement();
							}
							xmlDictionaryWriter.WriteEndElement();
						}
						if (this._isM4ElevationBehaviorEnabled)
						{
							xmlDictionaryWriter.WriteStartElement("_isM4ElevationBehaviorEnabled");
							xmlDictionaryWriter.WriteValue(this._isM4ElevationBehaviorEnabled);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (!string.IsNullOrEmpty(this._roles))
						{
							xmlDictionaryWriter.WriteStartElement("roles");
							xmlDictionaryWriter.WriteValue(this._roles);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (!string.IsNullOrEmpty(this._scopes))
						{
							xmlDictionaryWriter.WriteStartElement("scopes");
							xmlDictionaryWriter.WriteValue(this._scopes);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (!string.IsNullOrEmpty(this._clientAppId))
						{
							xmlDictionaryWriter.WriteStartElement("clientAppId");
							xmlDictionaryWriter.WriteValue(this._clientAppId);
							xmlDictionaryWriter.WriteEndElement();
						}
						if (this._identityType != SPIncomingOAuthIdentityType.NotSet)
						{
							xmlDictionaryWriter.WriteStartElement("IdentityType");
							xmlDictionaryWriter.WriteValue(this._identityType.ToString());
							xmlDictionaryWriter.WriteEndElement();
						}
						xmlDictionaryWriter.WriteEndElement();
					}
					text = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
			}
			catch (Exception)
			{
				text = "Unkown Exception: Hit exception in ToString function, Ignoring exception.";
			}
			return text;
		}

		// Token: 0x0400C381 RID: 50049
		private const string TokenTypeElementName = "typ";

		// Token: 0x0400C382 RID: 50050
		private const string IdentityKeyElementName = "idk";

		// Token: 0x0400C383 RID: 50051
		private const string IdentityProviderElementName = "idp";

		// Token: 0x0400C384 RID: 50052
		private const string ClientIdElementName = "cid";

		// Token: 0x0400C385 RID: 50053
		private const string RealmElementName = "rlm";

		// Token: 0x0400C386 RID: 50054
		private SPIdentityContext _identity;

		// Token: 0x0400C387 RID: 50055
		private string _clientId;

		// Token: 0x0400C388 RID: 50056
		private string _realm;

		// Token: 0x0400C389 RID: 50057
		private SPIssuerType _issuerType;

		// Token: 0x0400C38A RID: 50058
		private string _scopes;

		// Token: 0x0400C38B RID: 50059
		private string _roles;

		// Token: 0x0400C38C RID: 50060
		private SPIncomingOAuthIdentityType _identityType;

		// Token: 0x0400C38D RID: 50061
		private string _clientAppId;

		// Token: 0x0400C38E RID: 50062
		private bool _crossTenant;

		// Token: 0x0400C38F RID: 50063
		private bool _serviceAsserted;

		// Token: 0x0400C390 RID: 50064
		private bool _crossGeo;

		// Token: 0x0400C391 RID: 50065
		private bool _getResourceFrom401Challange;

		// Token: 0x0400C392 RID: 50066
		private string _resource;

		// Token: 0x0400C393 RID: 50067
		private static readonly Guid CrossGeoKillSwitch = new Guid("ee38097d-7357-4c38-8e6f-caa8a5ac0d22");

		// Token: 0x0400C394 RID: 50068
		private SPServiceContext _serviceContext;

		// Token: 0x0400C395 RID: 50069
		private bool _isM4ElevationBehaviorEnabled;
	}
}
