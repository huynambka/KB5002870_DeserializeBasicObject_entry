using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DB RID: 12763
	[TargetSchemaVersion("16.0.22.0")]
	internal sealed class RefreshClaimEncodingForUserPolicyClaim2 : RefreshClaimEncoding
	{
		// Token: 0x17009D53 RID: 40275
		// (get) Token: 0x0601E74E RID: 124750 RVA: 0x00A7D414 File Offset: 0x00A7B614
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForUserPolicyClaim2";
			}
		}

		// Token: 0x17009D54 RID: 40276
		// (get) Token: 0x0601E74F RID: 124751 RVA: 0x00A7D41B File Offset: 0x00A7B61B
		public override string Description
		{
			get
			{
				return "Upgrade action to get the claim encodings properly refreshed for the user policy attributes claim type, now with the claim added to FillClaimTypes";
			}
		}

		// Token: 0x17009D55 RID: 40277
		// (get) Token: 0x0601E750 RID: 124752 RVA: 0x00A7D422 File Offset: 0x00A7B622
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
