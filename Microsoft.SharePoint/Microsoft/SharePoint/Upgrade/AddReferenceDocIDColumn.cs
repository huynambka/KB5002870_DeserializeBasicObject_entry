using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032BF RID: 12991
	[TargetSchemaVersion("16.0.3.0")]
	internal class AddReferenceDocIDColumn : SPSearchDatabaseAction
	{
		// Token: 0x17009E4F RID: 40527
		// (get) Token: 0x0601EA67 RID: 125543 RVA: 0x00A89592 File Offset: 0x00A87792
		public override string Description
		{
			get
			{
				return "Add ReferenceDocID column";
			}
		}

		// Token: 0x17009E50 RID: 40528
		// (get) Token: 0x0601EA68 RID: 125544 RVA: 0x00A89599 File Offset: 0x00A87799
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddReferenceDocIDColumn();
			}
		}
	}
}
