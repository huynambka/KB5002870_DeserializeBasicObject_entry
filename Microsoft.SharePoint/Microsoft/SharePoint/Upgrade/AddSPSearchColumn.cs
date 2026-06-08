using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031EB RID: 12779
	[TargetSchemaVersion("16.0.8.0")]
	internal class AddSPSearchColumn : SPGlobalExtensionUpgradeAction
	{
		// Token: 0x17009D66 RID: 40294
		// (get) Token: 0x0601E77F RID: 124799 RVA: 0x00A7DA4E File Offset: 0x00A7BC4E
		public override string Description
		{
			get
			{
				return "Add the SPSearch column";
			}
		}

		// Token: 0x17009D67 RID: 40295
		// (get) Token: 0x0601E780 RID: 124800 RVA: 0x00A7DA55 File Offset: 0x00A7BC55
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPGlobalExtensionSchema.AddSPSearchToGlobal();
			}
		}
	}
}
