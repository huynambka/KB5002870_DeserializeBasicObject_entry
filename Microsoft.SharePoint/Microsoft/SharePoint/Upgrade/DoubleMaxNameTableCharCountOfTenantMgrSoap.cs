using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003219 RID: 12825
	[TargetSchemaVersion("16.0.10.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class DoubleMaxNameTableCharCountOfTenantMgrSoap : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA4 RID: 40356
		// (get) Token: 0x0601E84F RID: 125007 RVA: 0x00A82C24 File Offset: 0x00A80E24
		public override string Description
		{
			get
			{
				return "No-op Action";
			}
		}

		// Token: 0x0601E850 RID: 125008 RVA: 0x00A82C2B File Offset: 0x00A80E2B
		public override void Upgrade()
		{
		}
	}
}
