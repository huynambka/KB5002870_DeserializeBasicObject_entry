using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CF RID: 12751
	[TargetSchemaVersion("16.0.10.0")]
	internal sealed class RefreshClaimEncodingForSharing : RefreshClaimEncoding
	{
		// Token: 0x17009D41 RID: 40257
		// (get) Token: 0x0601E724 RID: 124708 RVA: 0x00A7CC78 File Offset: 0x00A7AE78
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForSharing";
			}
		}

		// Token: 0x17009D42 RID: 40258
		// (get) Token: 0x0601E725 RID: 124709 RVA: 0x00A7CC7F File Offset: 0x00A7AE7F
		public override string Description
		{
			get
			{
				return "Adds claim encoding for SPClaimTypes.Sharing";
			}
		}

		// Token: 0x17009D43 RID: 40259
		// (get) Token: 0x0601E726 RID: 124710 RVA: 0x00A7CC86 File Offset: 0x00A7AE86
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
