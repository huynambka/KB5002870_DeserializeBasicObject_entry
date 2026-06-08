using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B06 RID: 6918
	internal sealed class SPSymmetricKeyIssuerTokenResolver : SecurityTokenResolver
	{
		// Token: 0x0601135A RID: 70490 RVA: 0x006AE497 File Offset: 0x006AC697
		private SPSymmetricKeyIssuerTokenResolver(SecurityToken securityToken)
		{
			this._issuerToken = securityToken;
		}

		// Token: 0x0601135B RID: 70491 RVA: 0x006AE4A8 File Offset: 0x006AC6A8
		public static SPSymmetricKeyIssuerTokenResolver Create(SecurityToken securityToken)
		{
			if (securityToken == null)
			{
				throw new ArgumentNullException("securityToken");
			}
			if (securityToken.SecurityKeys == null || securityToken.SecurityKeys.Count < 1)
			{
				throw new ArgumentException(null, "securityToken");
			}
			ULS.SendTraceTag(3536897U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPSymmetricKeyIssuerTokenResolver: Created SymmetricKeyIssuerTokenResolver for issuerToken: '{0}' with '{1}' security keys.", new object[]
			{
				securityToken,
				securityToken.SecurityKeys.Count
			});
			return new SPSymmetricKeyIssuerTokenResolver(securityToken);
		}

		// Token: 0x0601135C RID: 70492 RVA: 0x006AE520 File Offset: 0x006AC720
		protected override bool TryResolveSecurityKeyCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityKey key)
		{
			key = this._issuerToken.SecurityKeys[0];
			return true;
		}

		// Token: 0x0601135D RID: 70493 RVA: 0x006AE536 File Offset: 0x006AC736
		protected override bool TryResolveTokenCore(SecurityKeyIdentifierClause keyIdentifierClause, out SecurityToken token)
		{
			token = this._issuerToken;
			return true;
		}

		// Token: 0x0601135E RID: 70494 RVA: 0x006AE541 File Offset: 0x006AC741
		protected override bool TryResolveTokenCore(SecurityKeyIdentifier keyIdentifier, out SecurityToken token)
		{
			token = this._issuerToken;
			return true;
		}

		// Token: 0x0400B6B7 RID: 46775
		private SecurityToken _issuerToken;
	}
}
