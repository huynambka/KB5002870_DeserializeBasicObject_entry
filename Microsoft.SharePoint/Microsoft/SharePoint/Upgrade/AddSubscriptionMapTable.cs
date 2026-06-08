using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E8 RID: 12776
	[TargetSchemaVersion("16.0.3.0")]
	internal class AddSubscriptionMapTable : SPGlobalExtensionUpgradeAction
	{
		// Token: 0x17009D61 RID: 40289
		// (get) Token: 0x0601E776 RID: 124790 RVA: 0x00A7D9F6 File Offset: 0x00A7BBF6
		public override string Description
		{
			get
			{
				return "Add the SubscriptionMap table";
			}
		}

		// Token: 0x17009D62 RID: 40290
		// (get) Token: 0x0601E777 RID: 124791 RVA: 0x00A7D9FD File Offset: 0x00A7BBFD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPGlobalExtensionSchema.AddSubscriptionMapTable();
			}
		}
	}
}
