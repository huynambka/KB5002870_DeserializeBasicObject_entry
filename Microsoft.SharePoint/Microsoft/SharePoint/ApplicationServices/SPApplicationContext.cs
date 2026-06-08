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

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FF6 RID: 4086
	internal sealed class SPApplicationContext
	{
		// Token: 0x0600A5DB RID: 42459 RVA: 0x004372EC File Offset: 0x004354EC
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
			this._serviceContext = serviceContext;
			this._userIdentity = userIdentity;
			this._applicationEndPoint = applicationEndPoint;
			this._securityTokenServiceUri = SPApplicationContext.GetApplicationSecurityTokenServicesUri(serviceContext);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenMigrateOnPremSIDCacheKey))
			{
				ULS.SendTraceTag(6834400U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using cachekeys from AltNameId if available since AuthZenMigrateOnPremSIDCacheKey flight is ON.");
				this.SetCacheKeys();
				return;
			}
			ULS.SendTraceTag(6834401U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Using cachekeys from NameId since AuthZenMigrateOnPremSIDCacheKey flight is OFF.");
			this._cacheKey = new SPApplicationContextTokenCacheKey(this._serviceContext, this._userIdentity.GetUserDelegationCreationClaims(), this._applicationEndPoint);
		}

		// Token: 0x0600A5DC RID: 42460 RVA: 0x004373B7 File Offset: 0x004355B7
		public SPApplicationContext(string scope)
		{
			this._scope = scope;
		}

		// Token: 0x1700326B RID: 12907
		// (get) Token: 0x0600A5DD RID: 42461 RVA: 0x004373C6 File Offset: 0x004355C6
		public string CacheKey
		{
			get
			{
				return this._cacheKey.ToString();
			}
		}

		// Token: 0x1700326C RID: 12908
		// (get) Token: 0x0600A5DE RID: 42462 RVA: 0x004373D4 File Offset: 0x004355D4
		public string NextCacheKey
		{
			get
			{
				string text = null;
				if (this._nextCacheKey != null)
				{
					text = this._nextCacheKey.ToString();
				}
				return text;
			}
		}

		// Token: 0x1700326D RID: 12909
		// (get) Token: 0x0600A5DF RID: 42463 RVA: 0x004373F8 File Offset: 0x004355F8
		public string SecurityTokenServiceUri
		{
			get
			{
				if (null != this._securityTokenServiceUri)
				{
					return this._securityTokenServiceUri.ToString();
				}
				return null;
			}
		}

		// Token: 0x1700326E RID: 12910
		// (get) Token: 0x0600A5E0 RID: 42464 RVA: 0x00437418 File Offset: 0x00435618
		internal string DiagnosticString
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "[STSUri: {0}], [CacheKey: {1}], [Scope: {2}]", new object[]
				{
					(this.SecurityTokenServiceUri != null) ? this.SecurityTokenServiceUri : string.Empty,
					(this._cacheKey != null) ? this._cacheKey.DiagnosticString : string.Empty,
					(this._scope != null) ? this._scope : string.Empty
				});
			}
		}

		// Token: 0x0600A5E1 RID: 42465 RVA: 0x0043748C File Offset: 0x0043568C
		private void SetCacheKeys()
		{
			IEnumerable<Claim> alternateNameIdentifierClaims = this._userIdentity.GetAlternateNameIdentifierClaims();
			if (alternateNameIdentifierClaims.FirstOrDefault<Claim>() != null)
			{
				this._cacheKey = new SPApplicationContextTokenCacheKey(this._serviceContext, alternateNameIdentifierClaims, this._applicationEndPoint);
				this._nextCacheKey = new SPApplicationContextTokenCacheKey(this._serviceContext, this._userIdentity.GetUserDelegationCreationClaims(), this._applicationEndPoint);
				return;
			}
			this._cacheKey = new SPApplicationContextTokenCacheKey(this._serviceContext, this._userIdentity.GetUserDelegationCreationClaims(), this._applicationEndPoint);
		}

		// Token: 0x0600A5E2 RID: 42466 RVA: 0x0043750C File Offset: 0x0043570C
		public string Serialize()
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(this);
		}

		// Token: 0x0600A5E3 RID: 42467 RVA: 0x00437600 File Offset: 0x00435800
		public IEnumerable<Claim> GetClaimsForContextAccessTokenRequest()
		{
			yield return new Claim("applicationContext", this.Serialize());
			yield break;
		}

		// Token: 0x0600A5E4 RID: 42468 RVA: 0x00437704 File Offset: 0x00435904
		public IEnumerable<Claim> GetClaimsForImplicitFlowRequest()
		{
			if (this._scope != null)
			{
				yield return new Claim("scope", this._scope);
			}
			yield break;
		}

		// Token: 0x0600A5E5 RID: 42469 RVA: 0x00437721 File Offset: 0x00435921
		public override string ToString()
		{
			return this.Serialize();
		}

		// Token: 0x0600A5E6 RID: 42470 RVA: 0x0043772C File Offset: 0x0043592C
		internal static Uri GetApplicationSecurityTokenServicesUri(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			SPSecurityTokenServiceConnectionInformation spsecurityTokenServiceConnectionInformation = SPSecurityTokenServiceDiscoveryManager.DiscoverApplicationSecurityTokenService(serviceContext);
			return spsecurityTokenServiceConnectionInformation.S2SEndpointUri;
		}

		// Token: 0x04005FB6 RID: 24502
		private Uri _securityTokenServiceUri;

		// Token: 0x04005FB7 RID: 24503
		private SPApplicationContextTokenCacheKey _cacheKey;

		// Token: 0x04005FB8 RID: 24504
		private SPApplicationContextTokenCacheKey _nextCacheKey;

		// Token: 0x04005FB9 RID: 24505
		private string _scope;

		// Token: 0x04005FBA RID: 24506
		private SPServiceContext _serviceContext;

		// Token: 0x04005FBB RID: 24507
		private SPIdentityContext _userIdentity;

		// Token: 0x04005FBC RID: 24508
		private OAuth2EndpointIdentity _applicationEndPoint;
	}
}
