using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CD RID: 12749
	[TargetSchemaVersion("16.0.7.0")]
	internal sealed class RefreshClaimEncodingForGroupObjectId : RefreshClaimEncoding
	{
		// Token: 0x17009D3D RID: 40253
		// (get) Token: 0x0601E71D RID: 124701 RVA: 0x00A7CAC9 File Offset: 0x00A7ACC9
		public override string Name
		{
			get
			{
				return "RefreshClaimEncodingForGroupObjectId";
			}
		}

		// Token: 0x17009D3E RID: 40254
		// (get) Token: 0x0601E71E RID: 124702 RVA: 0x00A7CAD0 File Offset: 0x00A7ACD0
		public override string Description
		{
			get
			{
				return "Adds claim encoding for SPClaimTypes.GroupObjectId";
			}
		}

		// Token: 0x17009D3F RID: 40255
		// (get) Token: 0x0601E71F RID: 124703 RVA: 0x00A7CAD7 File Offset: 0x00A7ACD7
		protected override bool ForceUpdate
		{
			get
			{
				return true;
			}
		}
	}
}
