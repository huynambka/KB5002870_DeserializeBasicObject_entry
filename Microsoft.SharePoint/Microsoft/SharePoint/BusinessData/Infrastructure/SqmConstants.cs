using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003624 RID: 13860
	internal class SqmConstants
	{
		// Token: 0x02003625 RID: 13861
		internal enum SqmBcsCallScope
		{
			// Token: 0x0401A522 RID: 107810
			Unknown,
			// Token: 0x0401A523 RID: 107811
			AppScope,
			// Token: 0x0401A524 RID: 107812
			Tenant
		}

		// Token: 0x02003626 RID: 13862
		internal enum SqmServerInstallationType
		{
			// Token: 0x0401A526 RID: 107814
			Unknown,
			// Token: 0x0401A527 RID: 107815
			Online,
			// Token: 0x0401A528 RID: 107816
			OnPremise
		}

		// Token: 0x02003627 RID: 13863
		internal enum SqmLobAuthenticationMode
		{
			// Token: 0x0401A52A RID: 107818
			Unknown,
			// Token: 0x0401A52B RID: 107819
			PassThrough,
			// Token: 0x0401A52C RID: 107820
			RevertToSelf,
			// Token: 0x0401A52D RID: 107821
			Credentials,
			// Token: 0x0401A52E RID: 107822
			WindowsCredentials,
			// Token: 0x0401A52F RID: 107823
			DigestCredentials,
			// Token: 0x0401A530 RID: 107824
			ClientCertificate,
			// Token: 0x0401A531 RID: 107825
			Anonymous,
			// Token: 0x0401A532 RID: 107826
			RdbCredentials
		}

		// Token: 0x02003628 RID: 13864
		internal enum SqmWebAppAuthMode
		{
			// Token: 0x0401A534 RID: 107828
			Unknown,
			// Token: 0x0401A535 RID: 107829
			Windows,
			// Token: 0x0401A536 RID: 107830
			FbaClaims,
			// Token: 0x0401A537 RID: 107831
			TrustedProvider,
			// Token: 0x0401A538 RID: 107832
			SecurityTokenService,
			// Token: 0x0401A539 RID: 107833
			ClaimProvider,
			// Token: 0x0401A53A RID: 107834
			WindowsClassic = 10
		}

		// Token: 0x02003629 RID: 13865
		internal enum SqmCallerType
		{
			// Token: 0x0401A53C RID: 107836
			Unkonwn,
			// Token: 0x0401A53D RID: 107837
			CSOM,
			// Token: 0x0401A53E RID: 107838
			Server
		}

		// Token: 0x0200362A RID: 13866
		internal enum LobHostLocationType
		{
			// Token: 0x0401A540 RID: 107840
			Intranet,
			// Token: 0x0401A541 RID: 107841
			Internet
		}

		// Token: 0x0200362B RID: 13867
		internal enum SqmLobConnectionType
		{
			// Token: 0x0401A543 RID: 107843
			Unknown,
			// Token: 0x0401A544 RID: 107844
			NonHybrid,
			// Token: 0x0401A545 RID: 107845
			Hybrid
		}
	}
}
