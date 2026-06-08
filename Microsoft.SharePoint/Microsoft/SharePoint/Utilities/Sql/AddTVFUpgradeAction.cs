using System;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF6 RID: 11510
	internal class AddTVFUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009148 RID: 37192
		// (get) Token: 0x0601BDA4 RID: 114084 RVA: 0x00976B93 File Offset: 0x00974D93
		// (set) Token: 0x0601BDA5 RID: 114085 RVA: 0x00976B9B File Offset: 0x00974D9B
		private string TvfName { get; set; }

		// Token: 0x17009149 RID: 37193
		// (get) Token: 0x0601BDA6 RID: 114086 RVA: 0x00976BA4 File Offset: 0x00974DA4
		// (set) Token: 0x0601BDA7 RID: 114087 RVA: 0x00976BAC File Offset: 0x00974DAC
		private string IndexName { get; set; }

		// Token: 0x1700914A RID: 37194
		// (get) Token: 0x0601BDA8 RID: 114088 RVA: 0x00976BB5 File Offset: 0x00974DB5
		// (set) Token: 0x0601BDA9 RID: 114089 RVA: 0x00976BBD File Offset: 0x00974DBD
		private string TableName { get; set; }

		// Token: 0x1700914B RID: 37195
		// (get) Token: 0x0601BDAA RID: 114090 RVA: 0x00976BC6 File Offset: 0x00974DC6
		// (set) Token: 0x0601BDAB RID: 114091 RVA: 0x00976BCE File Offset: 0x00974DCE
		private TVF.LockHint LockHints { get; set; }

		// Token: 0x1700914C RID: 37196
		// (get) Token: 0x0601BDAC RID: 114092 RVA: 0x00976BD7 File Offset: 0x00974DD7
		// (set) Token: 0x0601BDAD RID: 114093 RVA: 0x00976BDF File Offset: 0x00974DDF
		private ForceSeekOptions FsOptions { get; set; }

		// Token: 0x0601BDAE RID: 114094 RVA: 0x00976BE8 File Offset: 0x00974DE8
		public AddTVFUpgradeAction(string tableName, string indexName, string tvfName, TVF.LockHint lockHints, ForceSeekOptions fsOption, params Restriction[] args)
		{
			this.FsOptions = fsOption;
			this.TvfName = tvfName;
			this.IndexName = indexName;
			this.TableName = tableName;
			this.LockHints = lockHints;
			this.Params = args;
		}

		// Token: 0x0601BDAF RID: 114095 RVA: 0x00976C20 File Offset: 0x00974E20
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			TVF tvf = null;
			try
			{
				tvf = schema.Tables[this.TableName].TVFs[this.TvfName];
			}
			catch (Exception)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[] { this.TvfName }));
			}
			SPDataAccessPermissionManager spdataAccessPermissionManager = new SPDataAccessPermissionManager(schema.SchemaName);
			tvf.GenerateTVF(tw, true, true, spdataAccessPermissionManager, schema.SchemaName);
		}

		// Token: 0x0601BDB0 RID: 114096 RVA: 0x00976CA8 File Offset: 0x00974EA8
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			schema.AddTVF(this.TvfName, schema.Tables[this.TableName].Indicies[this.IndexName], this.LockHints, this.FsOptions, ColumnCollection.AllColumns, this.Params);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}

		// Token: 0x04017500 RID: 95488
		private Restriction[] Params;
	}
}
