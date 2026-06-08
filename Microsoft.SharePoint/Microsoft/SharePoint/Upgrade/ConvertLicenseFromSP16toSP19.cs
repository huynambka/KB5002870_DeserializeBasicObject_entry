using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DC RID: 12764
	[TargetSchemaVersion("16.0.23.0")]
	internal sealed class ConvertLicenseFromSP16toSP19 : SPFarmAction
	{
		// Token: 0x17009D56 RID: 40278
		// (get) Token: 0x0601E752 RID: 124754 RVA: 0x00A7D42D File Offset: 0x00A7B62D
		public override string Description
		{
			get
			{
				return "No-op";
			}
		}

		// Token: 0x0601E753 RID: 124755 RVA: 0x00A7D434 File Offset: 0x00A7B634
		public override void Upgrade()
		{
		}
	}
}
