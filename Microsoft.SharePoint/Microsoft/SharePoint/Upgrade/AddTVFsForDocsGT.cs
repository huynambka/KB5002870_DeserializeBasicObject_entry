using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003106 RID: 12550
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.21.0")]
	internal class AddTVFsForDocsGT : SPContentDatabaseAction
	{
		// Token: 0x17009BCB RID: 39883
		// (get) Token: 0x0601E4B5 RID: 124085 RVA: 0x00A78C0F File Offset: 0x00A76E0F
		public override string Description
		{
			get
			{
				return "Add TVFs for Docs GT.";
			}
		}

		// Token: 0x17009BCC RID: 39884
		// (get) Token: 0x0601E4B6 RID: 124086 RVA: 0x00A78C16 File Offset: 0x00A76E16
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ADDTVF_Docs_PIdGTDocId();
			}
		}

		// Token: 0x04019300 RID: 103168
		internal const string SchemaVersion = "16.0.21.0";
	}
}
