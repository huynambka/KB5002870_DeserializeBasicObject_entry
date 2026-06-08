using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200163B RID: 5691
	internal sealed class SPRsaSecurityTokenProvider : SecurityTokenProvider
	{
		// Token: 0x0600E7B9 RID: 59321 RVA: 0x005AD7E2 File Offset: 0x005AB9E2
		internal SPRsaSecurityTokenProvider(RsaSecurityToken token)
		{
			if (token == null)
			{
				ULS.SendTraceTag(24749197U, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The token is null so throwing.");
				throw new ArgumentNullException("token");
			}
			this.m_Token = token;
		}

		// Token: 0x0600E7BA RID: 59322 RVA: 0x005AD815 File Offset: 0x005ABA15
		protected override SecurityToken GetTokenCore(TimeSpan timeout)
		{
			return this.m_Token;
		}

		// Token: 0x040091BC RID: 37308
		private RsaSecurityToken m_Token;
	}
}
