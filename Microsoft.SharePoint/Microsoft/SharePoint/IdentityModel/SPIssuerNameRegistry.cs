using System;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B58 RID: 7000
	internal static class SPIssuerNameRegistry
	{
		// Token: 0x170054FC RID: 21756
		// (get) Token: 0x0601165B RID: 71259 RVA: 0x006C5D68 File Offset: 0x006C3F68
		internal static IssuerNameRegistry LocalIssuerNameRegistry
		{
			get
			{
				return new SPLocalIssuerNameRegistry();
			}
		}

		// Token: 0x170054FD RID: 21757
		// (get) Token: 0x0601165C RID: 71260 RVA: 0x006C5D6F File Offset: 0x006C3F6F
		internal static IssuerNameRegistry LoginIssuerNameRegistry
		{
			get
			{
				return new SPLoginIssuerNameRegistry();
			}
		}

		// Token: 0x170054FE RID: 21758
		// (get) Token: 0x0601165D RID: 71261 RVA: 0x006C5D76 File Offset: 0x006C3F76
		internal static IssuerNameRegistry TrustedSecurityTokenServiceIssuerNameRegistry
		{
			get
			{
				return new SPTrustedSecurityTokenServiceNameRegistery();
			}
		}

		// Token: 0x170054FF RID: 21759
		// (get) Token: 0x0601165E RID: 71262 RVA: 0x006C5D7D File Offset: 0x006C3F7D
		internal static IssuerNameRegistry ServiceIssuerNameRegistry
		{
			get
			{
				return new SPServiceIssuerNameRegistry();
			}
		}
	}
}
