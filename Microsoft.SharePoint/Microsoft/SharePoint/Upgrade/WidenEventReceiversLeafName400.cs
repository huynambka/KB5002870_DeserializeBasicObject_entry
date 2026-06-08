using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003178 RID: 12664
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.28")]
	internal class WidenEventReceiversLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CA9 RID: 40105
		// (get) Token: 0x0601E60B RID: 124427 RVA: 0x00A79C5E File Offset: 0x00A77E5E
		public override string Description
		{
			get
			{
				return "Widen EventReceivers LeafName to support 400 characters.";
			}
		}

		// Token: 0x17009CAA RID: 40106
		// (get) Token: 0x0601E60C RID: 124428 RVA: 0x00A79C65 File Offset: 0x00A77E65
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenEventReceiversLeafName400();
			}
		}
	}
}
