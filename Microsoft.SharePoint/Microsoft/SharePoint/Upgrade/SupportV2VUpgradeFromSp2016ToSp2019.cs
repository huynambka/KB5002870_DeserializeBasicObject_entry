using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003305 RID: 13061
	[TargetSchemaVersion("16.0.1.1")]
	internal class SupportV2VUpgradeFromSp2016ToSp2019 : SPUsageDatabaseAction
	{
		// Token: 0x17009EA2 RID: 40610
		// (get) Token: 0x0601EB30 RID: 125744 RVA: 0x00A8BACD File Offset: 0x00A89CCD
		public override string Description
		{
			get
			{
				return "Support V2V from SP2016 to SP2019.";
			}
		}

		// Token: 0x0601EB31 RID: 125745 RVA: 0x00A8BAD4 File Offset: 0x00A89CD4
		public override void Upgrade()
		{
		}
	}
}
