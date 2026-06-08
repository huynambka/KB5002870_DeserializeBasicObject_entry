using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032CD RID: 13005
	[TargetSchemaVersion("16.0.18.0")]
	internal class AddBigIntArrayType : SPSearchDatabaseAction
	{
		// Token: 0x17009E66 RID: 40550
		// (get) Token: 0x0601EA91 RID: 125585 RVA: 0x00A897B8 File Offset: 0x00A879B8
		public override string Description
		{
			get
			{
				return "Add BigInt table type";
			}
		}

		// Token: 0x0601EA92 RID: 125586 RVA: 0x00A897C0 File Offset: 0x00A879C0
		public override void Upgrade()
		{
			string text = "IF NOT EXISTS (SELECT TOP 1 1 FROM sys.types as t WHERE SCHEMA_NAME(t.schema_id) = 'spsearch' AND t.name = 'BigIntArray')BEGIN CREATE TYPE [spsearch].[BigIntArray] AS TABLE ([ID] bigint ) END";
			base.ExecuteSql(text, 0);
		}
	}
}
