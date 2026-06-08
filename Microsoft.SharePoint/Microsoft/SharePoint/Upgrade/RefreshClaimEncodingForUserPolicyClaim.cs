using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D9 RID: 12761
	[TargetSchemaVersion("16.0.20.0")]
	internal sealed class RefreshClaimEncodingForUserPolicyClaim : RefreshClaimEncoding
	{
		// Token: 0x17009D4F RID: 40271
		// (get) Token: 0x0601E747 RID: 124743 RVA: 0x00A7D3EA File Offset: 0x00A7B5EA
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForUserPolicyClaim";
			}
		}

		// Token: 0x17009D50 RID: 40272
		// (get) Token: 0x0601E748 RID: 124744 RVA: 0x00A7D3F1 File Offset: 0x00A7B5F1
		public override string Description
		{
			get
			{
				return "Upgrade action to get the claim encodings properly refreshed for the user policy attributes claim type.";
			}
		}

		// Token: 0x17009D51 RID: 40273
		// (get) Token: 0x0601E749 RID: 124745 RVA: 0x00A7D3F8 File Offset: 0x00A7B5F8
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
