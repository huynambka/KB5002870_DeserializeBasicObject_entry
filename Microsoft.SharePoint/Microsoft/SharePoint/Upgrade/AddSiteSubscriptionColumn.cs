using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E9 RID: 12777
	[TargetSchemaVersion("16.0.5.0")]
	internal class AddSiteSubscriptionColumn : SPGlobalExtensionUpgradeAction
	{
		// Token: 0x17009D63 RID: 40291
		// (get) Token: 0x0601E779 RID: 124793 RVA: 0x00A7DA0C File Offset: 0x00A7BC0C
		public override string Description
		{
			get
			{
				return "Add the SiteSubscription column";
			}
		}

		// Token: 0x17009D64 RID: 40292
		// (get) Token: 0x0601E77A RID: 124794 RVA: 0x00A7DA13 File Offset: 0x00A7BC13
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPGlobalExtensionSchema.AddSiteSubscriptionToGlobal();
			}
		}
	}
}
