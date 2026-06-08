using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Security.Permissions;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200163A RID: 5690
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPRsaFederatedClientCredentialsSecurityTokenManager : FederatedClientCredentialsSecurityTokenManager
	{
		// Token: 0x0600E7B7 RID: 59319 RVA: 0x005AD763 File Offset: 0x005AB963
		public SPRsaFederatedClientCredentialsSecurityTokenManager(FederatedClientCredentials federatedClientCredentials)
			: base(federatedClientCredentials)
		{
		}

		// Token: 0x0600E7B8 RID: 59320 RVA: 0x005AD76C File Offset: 0x005AB96C
		public override SecurityTokenProvider CreateSecurityTokenProvider(SecurityTokenRequirement tokenRequirement)
		{
			SPRsaFederatedClientCredentials sprsaFederatedClientCredentials = base.ClientCredentials as SPRsaFederatedClientCredentials;
			if (sprsaFederatedClientCredentials == null)
			{
				ULS.SendTraceTag(24749196U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The ClientCredentials property is not a SPRsaFederatedClientCredentials object so throwing.");
				throw new InvalidOperationException("Invalid client credentials");
			}
			if (tokenRequirement.TokenType == "http://schemas.microsoft.com/ws/2006/05/identitymodel/tokens/Rsa" && tokenRequirement.KeyType == SecurityKeyType.AsymmetricKey && sprsaFederatedClientCredentials != null && sprsaFederatedClientCredentials.RsaSecurityToken != null)
			{
				return new SPRsaSecurityTokenProvider(sprsaFederatedClientCredentials.RsaSecurityToken);
			}
			return base.CreateSecurityTokenProvider(tokenRequirement);
		}
	}
}
