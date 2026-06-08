using System;
using System.Data;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class SPTimerServiceDBSqlSchema : SqlSchema
{
	private static SPTimerServiceDBSqlSchema s_schemaBase = BuildSchema();

	private static SPTimerServiceDBSqlSchema s_schemaUpgraded = GetSchemaForVersion(new Version(int.MaxValue, int.MaxValue));

	internal static SPTimerServiceDBSqlSchema SchemaBase => s_schemaBase;

	internal static SPTimerServiceDBSqlSchema SchemaLatest => s_schemaUpgraded;

	internal static SPTimerServiceDBSqlSchema GetSchemaForVersion(Version ver, SPTimerServiceDBSqlSchema schema = null, TextWriter tw = null)
	{
		if (schema == null)
		{
			schema = (SPTimerServiceDBSqlSchema)SchemaBase.Copy();
		}
		return schema;
	}

	public override bool SupportsCopyType(SqlPartitionType copyType, string tableName)
	{
		return false;
	}

	internal override void AddTVF(string tvfName, Index idx, params Restriction[] args)
	{
		AddTVF(tvfName, idx, TVF.LockHint.None, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
	}

	internal override void AddTVF(string tvfName, Index idx, TVF.LockHint lockHints, params Restriction[] args)
	{
		AddTVF(tvfName, idx, lockHints, ForceSeekOptions.IndexAndColumnHint, ColumnCollection.AllColumns, args);
	}

	private static SPTimerServiceDBSqlSchema BuildSchema()
	{
		SPTimerServiceDBSqlSchema sPTimerServiceDBSqlSchema = new SPTimerServiceDBSqlSchema(null);
		sPTimerServiceDBSqlSchema.AddTableValuedType("tvpArrayOfGuids", new Column("GuidValue", SqlDbType.UniqueIdentifier, nullable: false));
		Table tbl = sPTimerServiceDBSqlSchema.AddTable("TimerJobHistory", PartitionOptions.None, LargeValueTypesOffRowOption.NotApplicable, null, new IdentityColumn("Id", SqlDbType.BigInt, "1,1", nullable: false), new Column("ServiceId", SqlDbType.UniqueIdentifier, nullable: false), new Column("WebApplicationId", SqlDbType.UniqueIdentifier, nullable: true), new Column("JobId", SqlDbType.UniqueIdentifier, nullable: false), new Column("ServerId", SqlDbType.UniqueIdentifier, nullable: false), new Column("Status", SqlDbType.Int, nullable: false), new Column("StartTime", SqlDbType.DateTime, nullable: false), new Column("EndTime", SqlDbType.DateTime, nullable: false), new Column("WebApplicationName", SqlDbType.NVarChar, 255, nullable: true), new Column("JobTitle", SqlDbType.NVarChar, 255, nullable: true), new Column("ServerName", SqlDbType.NVarChar, 128, nullable: false), new Column("DatabaseName", SqlDbType.NVarChar, 128, nullable: true), new Column("ErrorMessage", SqlDbType.NVarChar, 1000, nullable: true));
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_Id", tbl, IndexType.ClusteredUnique, FillFactor.Full, "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_JobId_Id", tbl, IndexType.NonClusteredUnique, "JobId", "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_ServerId_Id", tbl, IndexType.NonClusteredUnique, "ServerId", "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_ServiceId_Id", tbl, IndexType.NonClusteredUnique, "ServiceId", "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_WebApplicationId_Id", tbl, IndexType.NonClusteredUnique, "WebApplicationId", "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_Status_Id", tbl, IndexType.NonClusteredUnique, "Status", "Id");
		sPTimerServiceDBSqlSchema.AddIndex("IX_TimerJobHistory_StartTime_Id", tbl, IndexType.NonClusteredUnique, FillFactor.Full, "StartTime", "Id");
		sPTimerServiceDBSqlSchema.AddDefaultRoles();
		return sPTimerServiceDBSqlSchema;
	}

	public SPTimerServiceDBSqlSchema(SqlDbType? partitionType)
		: base(partitionType)
	{
	}

	internal override void GenerateSchemaForClean(TextWriter sw)
	{
		base.GenerateSchemaForClean(sw);
		GenerateCustomTypes(sw, dropExisting: true);
		GenerateTables(sw, dropExisting: true, createIfNotExists: false);
		GenerateTableOptions(sw);
		GenerateIndicies(sw, dropExisting: false, createIfNotExists: true);
		GenerateIndexOptions(sw);
		GenerateTVFs(sw, dropExisting: true);
		GenerateConstraints(sw, dropExisting: true, createIfNotExists: false);
	}

	internal override void GenerateSchemaForUpgrade(TextWriter sw)
	{
		throw new NotImplementedException();
	}

	internal override void GenerateCustomTypes(TextWriter tw, bool dropExisting)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateCustomTypes(tw, dropExisting);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateTables(TextWriter tw, bool dropExisting, bool createIfNotExists)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateTables(tw, dropExisting, createIfNotExists);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateTVFs(TextWriter tw, bool dropExisting)
	{
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateTVFs(tw, dropExisting);
		tw.WriteLine("\r\n#endif\r\n");
	}

	internal override void GenerateRoles(TextWriter tw)
	{
		tw.WriteLine("\r\n//----------------------------------------------------------------------------\r\n/// <summary>\r\n///     SharePoint TimerServiceDB SQL Roles\r\n/// </summary>\r\n///----------------------------------------------------------------------------\r\n");
		tw.WriteLine("\r\n#ifdef CLEAN_INSTALL");
		base.GenerateRoles(tw);
		tw.WriteLine("\r\n#endif\r\n");
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, params Restriction[] args)
	{
		AddTVFWithUnionAllForLastParam(tvfName, idx, ciIndexForUnion, TVF.LockHint.None, args);
	}

	public void AddTVFWithUnionAllForLastParam(string tvfName, Index idx, Index ciIndexForUnion, TVF.LockHint lockHints, params Restriction[] args)
	{
		tvfName = tvfName.Substring(4);
		int num = tvfName.IndexOf('_');
		string tableNamePrefix = tvfName.Substring(0, num);
		string tvfNameSuffix = tvfName.Substring(num + 1, tvfName.Length - (num + 1));
		AddTVFWithUnionAllForLastParam(tableNamePrefix, tvfNameSuffix, idx, ciIndexForUnion, lockHints, args);
	}
}
