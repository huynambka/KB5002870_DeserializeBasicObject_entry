using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CA RID: 12746
	[TargetSchemaVersion("16.0.4.0")]
	internal sealed class RefreshClaimEncodingForSuiteNavClaim : RefreshClaimEncoding
	{
		// Token: 0x17009D38 RID: 40248
		// (get) Token: 0x0601E711 RID: 124689 RVA: 0x00A7C270 File Offset: 0x00A7A470
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForSuiteNavClaim";
			}
		}

		// Token: 0x17009D39 RID: 40249
		// (get) Token: 0x0601E712 RID: 124690 RVA: 0x00A7C277 File Offset: 0x00A7A477
		public override string Description
		{
			get
			{
				return "Upgrade action to get the claim encodings properly refreshed for the SuiteNav claim type";
			}
		}

		// Token: 0x17009D3A RID: 40250
		// (get) Token: 0x0601E713 RID: 124691 RVA: 0x00A7C27E File Offset: 0x00A7A47E
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
