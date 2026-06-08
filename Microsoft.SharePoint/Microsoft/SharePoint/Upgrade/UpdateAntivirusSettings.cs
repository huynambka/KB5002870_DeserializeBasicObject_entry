using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003272 RID: 12914
	[TargetSchemaVersion("16.0.20.0")]
	internal class UpdateAntivirusSettings : SPWebServiceAction
	{
		// Token: 0x17009E08 RID: 40456
		// (get) Token: 0x0601E985 RID: 125317 RVA: 0x00A87C5F File Offset: 0x00A85E5F
		public override string Description
		{
			get
			{
				return "Update Antivirus Settings.";
			}
		}

		// Token: 0x0601E986 RID: 125318 RVA: 0x00A87C66 File Offset: 0x00A85E66
		public override void Upgrade()
		{
		}
	}
}
