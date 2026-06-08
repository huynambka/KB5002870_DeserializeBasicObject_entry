using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003304 RID: 13060
	[TargetSchemaVersion("4.0.1.0")]
	internal class InitialUsageDatabaseAction : SPUsageDatabaseAction
	{
		// Token: 0x17009EA1 RID: 40609
		// (get) Token: 0x0601EB2D RID: 125741 RVA: 0x00A8BABC File Offset: 0x00A89CBC
		public override string Description
		{
			get
			{
				return "Placeholder upgrade action for Usage Database (no actual operation is performed).";
			}
		}

		// Token: 0x0601EB2E RID: 125742 RVA: 0x00A8BAC3 File Offset: 0x00A89CC3
		public override void Upgrade()
		{
		}
	}
}
