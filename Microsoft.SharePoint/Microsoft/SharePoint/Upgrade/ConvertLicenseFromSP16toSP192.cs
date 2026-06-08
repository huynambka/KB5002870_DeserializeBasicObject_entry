using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DD RID: 12765
	[TargetSchemaVersion("16.0.24.0")]
	internal class ConvertLicenseFromSP16toSP192 : SPFarmAction
	{
		// Token: 0x17009D57 RID: 40279
		// (get) Token: 0x0601E755 RID: 124757 RVA: 0x00A7D43E File Offset: 0x00A7B63E
		public override string Description
		{
			get
			{
				return "No-op";
			}
		}

		// Token: 0x0601E756 RID: 124758 RVA: 0x00A7D445 File Offset: 0x00A7B645
		public override void Upgrade()
		{
		}
	}
}
