using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001000 RID: 4096
	internal sealed class SPApplicationContextTokenCacheKey
	{
		// Token: 0x0600A63D RID: 42557 RVA: 0x00438D40 File Offset: 0x00436F40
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
			this.UserIdentifiers = userIdentity.GetUserDelegationCreationClaims();
			this.ApplicationEndPoint = applicationEndPoint;
			this.Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		}

		// Token: 0x0600A63E RID: 42558 RVA: 0x00438DA8 File Offset: 0x00436FA8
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
			this.UserIdentifiers = userIdentifiers;
			this.ApplicationEndPoint = applicationEndPoint;
			this.Realm = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		}

		// Token: 0x17003280 RID: 12928
		// (get) Token: 0x0600A63F RID: 42559 RVA: 0x00438E0B File Offset: 0x0043700B
		// (set) Token: 0x0600A640 RID: 42560 RVA: 0x00438E13 File Offset: 0x00437013
		public IEnumerable<Claim> UserIdentifiers { get; private set; }

		// Token: 0x17003281 RID: 12929
		// (get) Token: 0x0600A641 RID: 42561 RVA: 0x00438E1C File Offset: 0x0043701C
		// (set) Token: 0x0600A642 RID: 42562 RVA: 0x00438E24 File Offset: 0x00437024
		public string Realm { get; private set; }

		// Token: 0x17003282 RID: 12930
		// (get) Token: 0x0600A643 RID: 42563 RVA: 0x00438E2D File Offset: 0x0043702D
		// (set) Token: 0x0600A644 RID: 42564 RVA: 0x00438E35 File Offset: 0x00437035
		public OAuth2EndpointIdentity ApplicationEndPoint { get; private set; }

		// Token: 0x17003283 RID: 12931
		// (get) Token: 0x0600A645 RID: 42565 RVA: 0x00438E3E File Offset: 0x0043703E
		public string Value
		{
			get
			{
				if (string.IsNullOrEmpty(this._value))
				{
					this._value = this.GenerateCacheKey();
				}
				return this._value;
			}
		}

		// Token: 0x17003284 RID: 12932
		// (get) Token: 0x0600A646 RID: 42566 RVA: 0x00438E60 File Offset: 0x00437060
		internal string DiagnosticString
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Claim claim in this.UserIdentifiers)
				{
					stringBuilder.AppendFormat("[userIdentifier: {0}],", claim.Value);
				}
				stringBuilder.AppendFormat("[appEndPoint: {0}], [Realm: {1}]", this.ApplicationEndPoint.ToString(), this.Realm);
				stringBuilder.AppendFormat("[cacheKey: {0}]", this.ToString());
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600A647 RID: 42567 RVA: 0x00438EF4 File Offset: 0x004370F4
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x0600A648 RID: 42568 RVA: 0x00438EFC File Offset: 0x004370FC
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x0600A649 RID: 42569 RVA: 0x00438F0C File Offset: 0x0043710C
		private string GenerateCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Claim claim in this.UserIdentifiers)
			{
				stringBuilder.AppendFormat("{0},", claim.Value);
			}
			stringBuilder.AppendFormat("{0},{1}", this.ApplicationEndPoint.ToString(), this.Realm);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(2142721U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPContextTokenCacheKey.GenerateCacheKey: Hashing:'{0}'", new object[] { text });
			byte[] array;
			using (HashAlgorithm hashAlgorithm = new SHA256Managed())
			{
				array = Encoding.UTF8.GetBytes(text);
				array = hashAlgorithm.ComputeHash(array);
			}
			text = Convert.ToBase64String(array);
			ULS.SendTraceTag(2142722U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPContextTokenCacheKey.GenerateCacheKey: Hash result: '{0}'", new object[] { text });
			return text;
		}

		// Token: 0x04005FE3 RID: 24547
		private string _value;
	}
}
