using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031C9 RID: 12745
	[TargetSchemaVersion("16.0.3.0")]
	internal sealed class RefreshClaimEncodingForReleaseProgramClaim : RefreshClaimEncoding
	{
		// Token: 0x17009D35 RID: 40245
		// (get) Token: 0x0601E70D RID: 124685 RVA: 0x00A7C257 File Offset: 0x00A7A457
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForReleaseProgramClaimType";
			}
		}

		// Token: 0x17009D36 RID: 40246
		// (get) Token: 0x0601E70E RID: 124686 RVA: 0x00A7C25E File Offset: 0x00A7A45E
		public override string Description
		{
			get
			{
				return "Upgrade action to get the claim encodings properly refreshed for the ReleaseProgram claim type";
			}
		}

		// Token: 0x17009D37 RID: 40247
		// (get) Token: 0x0601E70F RID: 124687 RVA: 0x00A7C265 File Offset: 0x00A7A465
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
