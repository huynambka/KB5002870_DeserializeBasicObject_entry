using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328E RID: 12942
	[TargetSchemaVersion("16.0.1.0")]
	internal class UpgradeToPersistedObjectWnsSettings : SPWebApplicationAction
	{
		// Token: 0x17009E1F RID: 40479
		// (get) Token: 0x0601E9D6 RID: 125398 RVA: 0x00A888C2 File Offset: 0x00A86AC2
		public override string Description
		{
			get
			{
				return "Removes the serialized entry for WnsSettings in the serialized string of the SPWebApplication.";
			}
		}

		// Token: 0x0601E9D7 RID: 125399 RVA: 0x00A888C9 File Offset: 0x00A86AC9
		public override void Upgrade()
		{
		}
	}
}
