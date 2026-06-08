using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel.Description;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001639 RID: 5689
	internal sealed class SPRsaFederatedClientCredentials : FederatedClientCredentials
	{
		// Token: 0x0600E7B2 RID: 59314 RVA: 0x005AD6CC File Offset: 0x005AB8CC
		public SPRsaFederatedClientCredentials(RsaSecurityToken rsaSecurityToken)
		{
			if (rsaSecurityToken == null)
			{
				ULS.SendTraceTag(24749194U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The rsaSecurityToken is null so throwing.");
				throw new ArgumentNullException("rsaSecurityToken");
			}
			this.m_RsaSecurityToken = rsaSecurityToken;
		}

		// Token: 0x0600E7B3 RID: 59315 RVA: 0x005AD700 File Offset: 0x005AB900
		public SPRsaFederatedClientCredentials(ClientCredentials other)
			: base(other)
		{
			SPRsaFederatedClientCredentials sprsaFederatedClientCredentials = other as SPRsaFederatedClientCredentials;
			if (sprsaFederatedClientCredentials == null)
			{
				ULS.SendTraceTag(24749195U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The other is not a SPRsaFederatedClientCredentials object so throwing.");
				throw new ArgumentOutOfRangeException("other");
			}
			this.m_RsaSecurityToken = sprsaFederatedClientCredentials.RsaSecurityToken;
		}

		// Token: 0x170046BD RID: 18109
		// (get) Token: 0x0600E7B4 RID: 59316 RVA: 0x005AD74B File Offset: 0x005AB94B
		public RsaSecurityToken RsaSecurityToken
		{
			get
			{
				return this.m_RsaSecurityToken;
			}
		}

		// Token: 0x0600E7B5 RID: 59317 RVA: 0x005AD753 File Offset: 0x005AB953
		public override SecurityTokenManager CreateSecurityTokenManager()
		{
			return new SPRsaFederatedClientCredentialsSecurityTokenManager(this);
		}

		// Token: 0x0600E7B6 RID: 59318 RVA: 0x005AD75B File Offset: 0x005AB95B
		protected override ClientCredentials CloneCore()
		{
			return new SPRsaFederatedClientCredentials(this);
		}

		// Token: 0x040091BB RID: 37307
		private RsaSecurityToken m_RsaSecurityToken;
	}
}
