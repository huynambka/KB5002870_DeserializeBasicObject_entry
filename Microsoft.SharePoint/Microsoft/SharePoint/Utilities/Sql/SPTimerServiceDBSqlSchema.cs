using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x020034A5 RID: 13477
	[Serializable]
	internal class SPTimerServiceDBSqlSchema : SqlSchema
	{
		// Token: 0x1700A204 RID: 41476
		// (get) Token: 0x0601F6C1 RID: 128705 RVA: 0x00ACDBF1 File Offset: 0x00ACBDF1
		internal static SPTimerServiceDBSqlSchema SchemaBase
		{
			get
			{
				return SPTimerServiceDBSqlSchema.s_schemaBase;
			}
		}

		// Token: 0x1700A205 RID: 41477
		// (get) Token: 0x0601F6C2 RID: 128706 RVA: 0x00ACDBF8 File Offset: 0x00ACBDF8
		internal static SPTimerServiceDBSqlSchema SchemaLatest
		{
			get
			{
				return SPTimerServiceDBSqlSchema.s_schemaUpgraded;
			}
		}

		// Token: 0x0601F6C3 RID: 128707 RVA: 0x00ACDBFF File Offset: 0x00ACBDFF
		internal static SPTimerServiceDBSqlSchema GetSchemaForVersion(Version ver, SPTimerServiceDBSqlSchema schema = null, TextWriter tw = null)
		{
			if (schema == null)
			{
				schema = (SPTimerServiceDBSqlSchema)SPTimerServiceDBSqlSchema.SchemaBase.Copy();
			}
			return schema;
		}

		// Token: 0x0601F6C4 RID: 128708 RVA: 0x00ACDC16 File Offset: 0x00ACBE16
		public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
		{
			return false;
		}

		// Token: 0x0601F6C5 RID: 128709 RVA: 0x00ACDC19 File Offset: 0x00ACBE19
		internal override void AddTVF(string tvfName, Index idx, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F6C6 RID: 128710 RVA: 0x00ACDC2B File Offset: 0x00ACBE2B
		internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
		{
			base.AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
		}

		// Token: 0x0601F6C7 RID: 128711 RVA: 0x00ACDC40 File Offset: 0x00ACBE40
		private static SPTimerServiceDBSqlSchema BuildSchema()
		{
			SPTimerServiceDBSqlSchema sptimerServiceDBSqlSchema = new SPTimerServiceDBSqlSchema(null);
			sptimerServiceDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column[]
			{
				new Column("GuidValue", SqlDbType.UniqueIdentifier, false)
			});
			Table table = sptimerServiceDBSqlSchema.AddTable("TimerJobHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new Column[]
			{
				new IdentityColumn("Id", SqlDbType.BigInt, "1,1", false),
				new Column("ServiceId", SqlDbType.UniqueIdentifier, false),
				new Column("WebApplicationId", SqlDbType.UniqueIdentifier, true),
				new Column("JobId", SqlDbType.UniqueIdentifier, false),
				new Column("ServerId", SqlDbType.UniqueIdentifier, false),
				new Column("Status", SqlDbType.Int, false),
				new Column("StartTime", SqlDbType.DateTime, false),
				new Column("EndTime", SqlDbType.DateTime, false),
				new Column("WebApplicationName", SqlDbType.NVarChar, 255, true),
				new Column("JobTitle", SqlDbType.NVarChar, 255, true),
				new Column("ServerName", SqlDbType.NVarChar, 128, false),
				new Column("DatabaseName", SqlDbType.NVarChar, 128, true),
				new Column("ErrorMessage", SqlDbType.NVarChar, 1000, true)
			});
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_Id", table, IndexType.ClusteredUnique, FillFactor.Full, new string[] { "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_JobId_Id", table, IndexType.NonClusteredUnique, new string[] { "JobId", "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_ServerId_Id", table, IndexType.NonClusteredUnique, new string[] { "ServerId", "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_ServiceId_Id", table, IndexType.NonClusteredUnique, new string[] { "ServiceId", "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_WebApplicationId_Id", table, IndexType.NonClusteredUnique, new string[] { "WebApplicationId", "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_Status_Id", table, IndexType.NonClusteredUnique, new string[] { "Status", "Id" });
			sptimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_StartTime_Id", table, IndexType.NonClusteredUnique, FillFactor.Full, new string[] { "StartTime", "Id" });
			sptimerServiceDBSqlSchema.AddDefaultRoles();
			return sptimerServiceDBSqlSchema;
		}

		// Token: 0x0601F6C8 RID: 128712 RVA: 0x00ACDEBB File Offset: 0x00ACC0BB
		public SPTimerServiceDBSqlSchema(SqlDbType? partitionType)
			: base(partitionType)
		{
		}

		// Token: 0x0601F6C9 RID: 128713 RVA: 0x00ACDEC4 File Offset: 0x00ACC0C4
		internal override void GenerateSchemaForClean(TextWriter sw)
		{
			base.GenerateSchemaForClean(sw);
			this.GenerateCustomTypes(sw, true);
			this.GenerateTables(sw, true, false);
			this.GenerateTableOptions(sw);
			this.GenerateIndicies(sw, false, true);
			this.GenerateIndexOptions(sw);
			this.GenerateTVFs(sw, true);
			this.GenerateConstraints(sw, true, false);
		}

		// Token: 0x0601F6CA RID: 128714 RVA: 0x00ACDF11 File Offset: 0x00ACC111
		internal override void GenerateSchemaForUpgrade(TextWriter sw)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601F6CB RID: 128715 RVA: 0x00ACDF18 File Offset: 0x00ACC118
		internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateCustomTypes(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6CC RID: 128716 RVA: 0x00ACDF38 File Offset: 0x00ACC138
		internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTables(tw, dropExisting, createIfNotExists);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6CD RID: 128717 RVA: 0x00ACDF59 File Offset: 0x00ACC159
		internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
		{
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateTVFs(tw, dropExisting);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6CE RID: 128718 RVA: 0x00ACDF79 File Offset: 0x00ACC179
		internal override void GenerateRoles(TextWriter tw)
		{
			tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint TimerServiceDB SQL Roles\r\n/// </summary>\r\n///----------------------------------------------------------------------------\r\n");
			tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
			base.GenerateRoles(tw);
			tw.WriteLine("\r\n#endif\r\n");
		}

		// Token: 0x0601F6CF RID: 128719 RVA: 0x00ACDFA3 File Offset: 0x00ACC1A3
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
		{
			this.AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
		}

		// Token: 0x0601F6D0 RID: 128720 RVA: 0x00ACDFB4 File Offset: 0x00ACC1B4
		public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
		{
			tvfName = tvfName.Substring(4);
			int num = tvfName.IndexOf('_');
			string text = tvfName.Substring(0, num);
			string text2 = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
			base.AddTVFWithUnionAllForLastParam(text, text2, idx, ciIndexForUnion, lockHints, args);
		}

		// Token: 0x04019CCA RID: 105674
		private static SPTimerServiceDBSqlSchema s_schemaBase = SPTimerServiceDBSqlSchema.BuildSchema();

		// Token: 0x04019CCB RID: 105675
		private static SPTimerServiceDBSqlSchema s_schemaUpgraded = SPTimerServiceDBSqlSchema.GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue), null, null);
	}
}
