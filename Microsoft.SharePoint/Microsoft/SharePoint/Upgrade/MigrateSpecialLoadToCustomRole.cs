using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E7 RID: 13031
	[TargetSchemaVersion("16.0.2.0")]
	internal class MigrateSpecialLoadToCustomRole : SPServerAction
	{
		// Token: 0x17009E80 RID: 40576
		// (get) Token: 0x0601EADD RID: 125661 RVA: 0x00A8AEF8 File Offset: 0x00A890F8
		public override string Description
		{
			get
			{
				return "Migrate SPServer with SpecialLoad role to Custom role.";
			}
		}

		// Token: 0x0601EADE RID: 125662 RVA: 0x00A8AEFF File Offset: 0x00A890FF
		public override void Upgrade()
		{
		}
	}
}
