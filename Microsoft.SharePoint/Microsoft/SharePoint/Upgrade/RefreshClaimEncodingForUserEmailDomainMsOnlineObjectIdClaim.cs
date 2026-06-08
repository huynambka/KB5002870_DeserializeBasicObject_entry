using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D0 RID: 12752
	[TargetSchemaVersion("16.0.11.0")]
	internal sealed class RefreshClaimEncodingForUserEmailDomainMsOnlineObjectIdClaim : RefreshClaimEncoding
	{
		// Token: 0x17009D44 RID: 40260
		// (get) Token: 0x0601E728 RID: 124712 RVA: 0x00A7CC91 File Offset: 0x00A7AE91
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForUserEmailDomainMsOnlineObjectIdClaim";
			}
		}

		// Token: 0x17009D45 RID: 40261
		// (get) Token: 0x0601E729 RID: 124713 RVA: 0x00A7CC98 File Offset: 0x00A7AE98
		public override string Description
		{
			get
			{
				return "Upgrade action to get the claim encodings properly refreshed for the UserEmailDomain and MsOnlineObjectId claim type.";
			}
		}

		// Token: 0x17009D46 RID: 40262
		// (get) Token: 0x0601E72A RID: 124714 RVA: 0x00A7CC9F File Offset: 0x00A7AE9F
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
