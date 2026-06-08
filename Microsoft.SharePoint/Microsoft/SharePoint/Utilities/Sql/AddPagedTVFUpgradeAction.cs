using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF7 RID: 11511
	internal class AddPagedTVFUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x1700914D RID: 37197
		// (get) Token: 0x0601BDB1 RID: 114097 RVA: 0x00976D04 File Offset: 0x00974F04
		// (set) Token: 0x0601BDB2 RID: 114098 RVA: 0x00976D0C File Offset: 0x00974F0C
		private string TvfName { get; set; }

		// Token: 0x1700914E RID: 37198
		// (get) Token: 0x0601BDB3 RID: 114099 RVA: 0x00976D15 File Offset: 0x00974F15
		// (set) Token: 0x0601BDB4 RID: 114100 RVA: 0x00976D1D File Offset: 0x00974F1D
		private string IndexName { get; set; }

		// Token: 0x1700914F RID: 37199
		// (get) Token: 0x0601BDB5 RID: 114101 RVA: 0x00976D26 File Offset: 0x00974F26
		// (set) Token: 0x0601BDB6 RID: 114102 RVA: 0x00976D2E File Offset: 0x00974F2E
		private string TableName { get; set; }

		// Token: 0x17009150 RID: 37200
		// (get) Token: 0x0601BDB7 RID: 114103 RVA: 0x00976D37 File Offset: 0x00974F37
		// (set) Token: 0x0601BDB8 RID: 114104 RVA: 0x00976D3F File Offset: 0x00974F3F
		private Restriction[] Restrictions { get; set; }

		// Token: 0x17009151 RID: 37201
		// (get) Token: 0x0601BDB9 RID: 114105 RVA: 0x00976D48 File Offset: 0x00974F48
		// (set) Token: 0x0601BDBA RID: 114106 RVA: 0x00976D50 File Offset: 0x00974F50
		private TVF.LockHint LockHints { get; set; }

		// Token: 0x0601BDBB RID: 114107 RVA: 0x00976D59 File Offset: 0x00974F59
		public AddPagedTVFUpgradeAction(string tableName, string indexName, string tvfName, params Restriction[] restricts)
			: this(tableName, indexName, tvfName, TVF.LockHint.None, restricts)
		{
		}

		// Token: 0x0601BDBC RID: 114108 RVA: 0x00976D67 File Offset: 0x00974F67
		public AddPagedTVFUpgradeAction(string tableName, string indexName, string tvfName, TVF.LockHint lockHints, params Restriction[] restricts)
		{
			this.TvfName = tvfName;
			this.IndexName = indexName;
			this.TableName = tableName;
			this.Restrictions = restricts;
			this.LockHints = lockHints;
		}

		// Token: 0x0601BDBD RID: 114109 RVA: 0x00976D94 File Offset: 0x00974F94
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			TVF tvf = schema.Tables[this.TableName].TVFs[this.TvfName];
			SPDataAccessPermissionManager spdataAccessPermissionManager = new SPDataAccessPermissionManager(schema.SchemaName);
			tvf.GenerateTVF(tw, true, true, spdataAccessPermissionManager, schema.SchemaName);
		}

		// Token: 0x0601BDBE RID: 114110 RVA: 0x00976DE0 File Offset: 0x00974FE0
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			schema.AddPagedTVF(this.TvfName, schema.Tables[this.TableName].Indicies[this.IndexName], this.LockHints, this.Restrictions);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
