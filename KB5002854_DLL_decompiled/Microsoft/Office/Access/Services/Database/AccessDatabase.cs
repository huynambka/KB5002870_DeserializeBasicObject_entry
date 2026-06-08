using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class AccessDatabase : ApplicationDatabase
{
	private readonly Version m_targetSystemSchemaVersion;

	private readonly Version m_targetProtocolVersion;

	private readonly SqlString m_provisionScript;

	private readonly SqlString m_provisionSqlSecurityScript;

	private readonly SqlString m_provisionSqlServerScript;

	protected readonly SqlDatabase m_database;

	protected override IDatabase Database => m_database;

	public override ApplicationDatabaseType Type => ApplicationDatabaseType.Access;

	internal TimeZoneInfo TimeZone => TimeZoneInfo.FindSystemTimeZoneById(base.DatabaseContext.TimeZone);

	internal AccessDatabase(DatabaseContext databaseContext, SqlDatabase database)
		: base(databaseContext)
	{
		m_targetSystemSchemaVersion = ServerUpgradeVersionManager.TargetSystemSchemaVersion;
		m_targetProtocolVersion = ServerUpgradeVersionManager.TargetProtocolVersion;
		m_provisionScript = ServerUpgradeVersionManager.LoadProvisioningResource(m_targetSystemSchemaVersion, "ProvisionApplication.sql");
		m_provisionSqlSecurityScript = ServerUpgradeVersionManager.LoadProvisioningResource(m_targetSystemSchemaVersion, "ProvisionApplicationDBProviderSqlSecurity.sql");
		m_provisionSqlServerScript = ServerUpgradeVersionManager.LoadProvisioningResource(m_targetSystemSchemaVersion, "ProvisionSqlServerApplication.sql");
		m_database = database;
	}

	private void ProvisionBlank()
	{
		ExecuteOperation(ProvisionBlankInternal, "ProvisionBlank");
	}

	private void ProvisionPackage()
	{
		ExecuteOperation(ProvisionPackageInternal, "ProvisionPackage");
	}

	internal void RunOnDeployDataMacro()
	{
		ExecuteOperation(RunOnDeployDataMacroInternal, "RunOnDeployDataMacro");
	}

	private void ProvisionDataMacroTrace()
	{
		ExecuteOperation(ProvisionDataMacroTraceInternal, "ProvisionDataMacroTrace");
	}

	private void ProvisionSchemaObjects()
	{
		ExecuteOperation(ProvisionSchemaObjectsInternal, "ProvisionSchemaObjects");
	}

	private void AlterDatabaseProperties()
	{
		ExecuteOperation(AlterDatabasePropertiesInternal, "AlterDatabaseProperties");
	}

	private void ProvisionSecurityObjects()
	{
		ExecuteOperation(ProvisionSecurityObjectsInternal, "ProvisionSecurityObjects");
	}

	private void ProvisionTimeZoneInfo()
	{
		ExecuteOperation(ProvisionTimeZoneInfoInternal, "ProvisionTimeZoneInfo");
	}

	private void CreateCatalog(bool addIndexes)
	{
		ExecuteOperation(delegate
		{
			CreateCatalogInternal(addIndexes);
		}, "CreateCatalog");
	}

	private void SetApplicationProperties()
	{
		ExecuteOperation(SetNewImageProperty, "SetApplicationProperties");
	}

	private void UpdateTimeZoneInfo()
	{
		ExecuteOperation(UpdateTimeZoneInfoInternal, "UpdateTimeZoneInfo");
	}

	private void AttachHostProperties(bool fromPackage = false)
	{
		ExecuteOperation(delegate
		{
			AttachHostPropertiesInternal(fromPackage);
		}, "AttachHostProperties");
	}

	protected override void ValidateIsUpgradable()
	{
		HostProperties.ValidateIsUpgradable(m_database.ConnectionScope);
	}

	protected override void PostUpgradeActions()
	{
		RunOnDeployDataMacro();
		HostProperties.UpdateHostInfo(m_database.Connection, base.DatabaseContext);
	}

	internal override void ProvisionInternal(bool fromPackage)
	{
		if (fromPackage)
		{
			ProvisionPackage();
		}
		else
		{
			ProvisionBlank();
		}
		AttachHostProperties();
	}

	internal void ProvisionBlankInternal()
	{
		Database.SetRecursiveTriggers();
		Database.Lock();
		try
		{
			ProvisionSchemaObjects();
			ProvisionSecurityObjects();
			CreateCatalog(addIndexes: false);
			ProvisionTimeZoneInfo();
			ProvisionDataMacroTrace();
			SetApplicationProperties();
		}
		finally
		{
			Database.Unlock();
		}
	}

	internal void ProvisionPackageInternal()
	{
		UpdateTimeZoneInfo();
		AlterDatabaseProperties();
		RunOnDeployDataMacro();
		CreateCatalog(addIndexes: true);
	}

	protected virtual void AttachHostPropertiesInternal(bool fromPackage)
	{
		HostProperties.AttachHostInfo(m_database.Connection, base.DatabaseContext, fromPackage);
	}

	private void ProvisionDataMacroTraceInternal()
	{
		Table table = new Table();
		table.Name = ApplicationDatabase.TraceTableName;
		table.RefreshObjectFromSqlData(m_database.ConnectionScope);
	}

	private void ProvisionSchemaObjectsInternal()
	{
		if (!(m_database.Server is SqlAzureServer))
		{
			AlterDatabaseProperties();
		}
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(m_database.Connection);
		SqlString script = SqlString.Format(m_provisionScript, SqlString.Value(m_targetProtocolVersion.ToString()), SqlString.Value(m_targetSystemSchemaVersion.ToString()));
		sqlScriptBatcher.ExecuteDynamicScript(script);
	}

	private void UpdateTimeZoneInfoInternal()
	{
		ClearTimeZoneTables();
		ProvisionTimeZoneInfo();
	}

	private void AlterDatabasePropertiesInternal()
	{
		if (m_database.Server is SqlAzureServer)
		{
			Database.SetRecursiveTriggers();
			return;
		}
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(m_database.Connection);
		SqlString script = SqlString.Format(m_provisionSqlServerScript, SqlString.Identifier(m_database.Name));
		sqlScriptBatcher.ExecuteDynamicScript(script);
	}

	private void ProvisionSecurityObjectsInternal()
	{
		SqlScriptBatcher sqlScriptBatcher = new SqlScriptBatcher(m_database.Connection);
		sqlScriptBatcher.ExecuteDynamicScript(m_provisionSqlSecurityScript);
	}

	private void ProvisionTimeZoneInfoInternal()
	{
		CreateTimeZoneDataTables(TimeZone, out var definitionsTable, out var rulesTable);
		using SecureSqlCommand secureSqlCommand = m_database.Connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Constant("[AccessSystem].[PopulateTimeZoneData]");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = secureSqlCommand.Parameters.Add("Rules", SqlDbType.Structured);
		sqlParameter.TypeName = "[AccessSystem].[TimeZoneRules]";
		sqlParameter.Value = rulesTable;
		SqlParameter sqlParameter2 = secureSqlCommand.Parameters.Add("Definitions", SqlDbType.Structured);
		sqlParameter2.TypeName = "[AccessSystem].[TimeZoneDefinitions]";
		sqlParameter2.Value = definitionsTable;
		secureSqlCommand.ExecuteNonQuery();
	}

	private void RunOnDeployDataMacroInternal()
	{
		if (!AccessObject.IsObjectPresent(m_database.Connection, "Access_OnDeploy", AccessObjectType.DataMacro))
		{
			ULS.SendTraceTag(7620041u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabase.RunOnDeployDataMacro: Access_OnDeploy macro does not exist. Skipping operation.");
			return;
		}
		using SecureSqlCommand secureSqlCommand = m_database.Connection.CreateCommand();
		secureSqlCommand.Parameters.Clear();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("EXEC {0}", SqlString.QualifiedIdentifier("Access", "Access_OnDeploy"));
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	private void CreateCatalogInternal(bool addIndexes)
	{
		FtsCatalogManager.CreateFulltextCatalogDuringProvisioningIfSupported(m_database.Connection, Database.Configuration.LocaleId, addIndexes);
	}

	private static void CreateTimeZoneDataTables(TimeZoneInfo timeZone, out DataTable definitionsTable, out DataTable rulesTable)
	{
		definitionsTable = new DataTable();
		definitionsTable.Locale = CultureInfo.InvariantCulture;
		definitionsTable.Columns.Add("ModifiedOn", typeof(DateTime));
		definitionsTable.Columns.Add("TimeZoneCode", typeof(int));
		definitionsTable.Columns.Add("OrganizationId", typeof(Guid));
		definitionsTable.Columns.Add("TimeZoneDefinitionId", typeof(Guid));
		definitionsTable.Columns.Add("CreatedOn", typeof(DateTime));
		definitionsTable.Columns.Add("Bias", typeof(int));
		definitionsTable.Columns.Add("DaylightName", typeof(string));
		definitionsTable.Columns.Add("CreatedBy", typeof(Guid));
		definitionsTable.Columns.Add("UserInterfaceName", typeof(string));
		definitionsTable.Columns.Add("StandardName", typeof(string));
		definitionsTable.Columns.Add("ModifiedBy", typeof(Guid));
		definitionsTable.Columns.Add("CreatedOnBehalfBy", typeof(Guid));
		definitionsTable.Columns.Add("ModifiedOnBehalfBy", typeof(Guid));
		rulesTable = new DataTable();
		rulesTable.Locale = CultureInfo.InvariantCulture;
		rulesTable.Columns.Add("ModifiedBy", typeof(Guid));
		rulesTable.Columns.Add("StandardDay", typeof(int));
		rulesTable.Columns.Add("ModifiedOn", typeof(DateTime));
		rulesTable.Columns.Add("StandardMinute", typeof(int));
		rulesTable.Columns.Add("StandardBias", typeof(int));
		rulesTable.Columns.Add("StandardYear", typeof(int));
		rulesTable.Columns.Add("DaylightMonth", typeof(int));
		rulesTable.Columns.Add("StandardDayOfWeek", typeof(int));
		rulesTable.Columns.Add("DaylightSecond", typeof(int));
		rulesTable.Columns.Add("Bias", typeof(int));
		rulesTable.Columns.Add("TimeZoneRuleVersionNumber", typeof(int));
		rulesTable.Columns.Add("DaylightBias", typeof(int));
		rulesTable.Columns.Add("StandardMonth", typeof(int));
		rulesTable.Columns.Add("EffectiveDateTime", typeof(DateTime));
		rulesTable.Columns.Add("CreatedBy", typeof(Guid));
		rulesTable.Columns.Add("DaylightHour", typeof(int));
		rulesTable.Columns.Add("StandardHour", typeof(int));
		rulesTable.Columns.Add("CreatedOn", typeof(DateTime));
		rulesTable.Columns.Add("DaylightYear", typeof(int));
		rulesTable.Columns.Add("StandardSecond", typeof(int));
		rulesTable.Columns.Add("DaylightMinute", typeof(int));
		rulesTable.Columns.Add("TimeZoneDefinitionId", typeof(Guid));
		rulesTable.Columns.Add("DaylightDayOfWeek", typeof(int));
		rulesTable.Columns.Add("TimeZoneRuleId", typeof(Guid));
		rulesTable.Columns.Add("DaylightDay", typeof(int));
		rulesTable.Columns.Add("OrganizationId", typeof(Guid));
		rulesTable.Columns.Add("ModifiedOnBehalfBy", typeof(Guid));
		rulesTable.Columns.Add("CreatedOnBehalfBy", typeof(Guid));
		DataRow dataRow = definitionsTable.NewRow();
		DateTime utcNow = DateTime.UtcNow;
		Guid guid = Guid.NewGuid();
		dataRow["ModifiedOn"] = utcNow;
		dataRow["CreatedOn"] = utcNow;
		dataRow["TimeZoneCode"] = 0;
		dataRow["TimeZoneDefinitionId"] = guid;
		dataRow["StandardName"] = timeZone.StandardName;
		dataRow["DaylightName"] = timeZone.DaylightName;
		dataRow["UserInterfaceName"] = timeZone.DisplayName;
		definitionsTable.Rows.Add(dataRow);
		if (timeZone.SupportsDaylightSavingTime)
		{
			TimeZoneInfo.AdjustmentRule[] sortedAdjustmentRules = GetSortedAdjustmentRules(timeZone);
			for (int i = 0; i < sortedAdjustmentRules.Length; i++)
			{
				TimeZoneInfo.AdjustmentRule adjustmentRule = sortedAdjustmentRules[i];
				PopulateTimeZoneRow(timeZone, rulesTable, utcNow, guid, adjustmentRule, adjustmentRule.DateStart);
				if (i < sortedAdjustmentRules.Length - 1)
				{
					TimeZoneInfo.AdjustmentRule adjustmentRule2 = sortedAdjustmentRules[i + 1];
					DateTime dateTime = adjustmentRule.DateEnd.Date.AddDays(1.0);
					if (dateTime != adjustmentRule2.DateStart.Date)
					{
						PopulateTimeZoneRow(timeZone, rulesTable, utcNow, guid, null, dateTime);
					}
				}
				else if (adjustmentRule.DateEnd.Date != DateTime.MaxValue.Date)
				{
					DateTime effectiveDateTime = adjustmentRule.DateEnd.Date.AddDays(1.0);
					PopulateTimeZoneRow(timeZone, rulesTable, utcNow, guid, null, effectiveDateTime);
				}
			}
		}
		else
		{
			PopulateTimeZoneRow(timeZone, rulesTable, utcNow, guid, null, DateTime.MinValue);
		}
	}

	private static TimeZoneInfo.AdjustmentRule[] GetSortedAdjustmentRules(TimeZoneInfo timeZone)
	{
		TimeZoneInfo.AdjustmentRule[] adjustmentRules = timeZone.GetAdjustmentRules();
		Array.Sort(adjustmentRules, (TimeZoneInfo.AdjustmentRule x, TimeZoneInfo.AdjustmentRule y) => DateTime.Compare(x.DateStart, y.DateStart));
		return adjustmentRules;
	}

	private static void PopulateTimeZoneRow(TimeZoneInfo timeZone, DataTable rulesTable, DateTime now, Guid timeZoneDefinitionId, TimeZoneInfo.AdjustmentRule rule, DateTime effectiveDateTime)
	{
		DataRow dataRow = rulesTable.NewRow();
		dataRow["EffectiveDateTime"] = effectiveDateTime.Date;
		dataRow["ModifiedOn"] = now;
		dataRow["CreatedOn"] = now;
		dataRow["TimeZoneRuleVersionNumber"] = 0;
		dataRow["TimeZoneDefinitionId"] = timeZoneDefinitionId;
		dataRow["TimeZoneRuleId"] = Guid.NewGuid();
		dataRow["Bias"] = -(int)timeZone.BaseUtcOffset.TotalMinutes;
		dataRow["StandardBias"] = 0;
		dataRow["StandardYear"] = 0;
		dataRow["DaylightYear"] = 0;
		if (rule != null)
		{
			TimeZoneInfo.TransitionTime daylightTransitionStart = rule.DaylightTransitionStart;
			TimeZoneInfo.TransitionTime daylightTransitionEnd = rule.DaylightTransitionEnd;
			dataRow["StandardMonth"] = daylightTransitionEnd.Month;
			dataRow["StandardDay"] = daylightTransitionEnd.Week;
			dataRow["StandardDayOfWeek"] = daylightTransitionEnd.DayOfWeek;
			dataRow["StandardHour"] = daylightTransitionEnd.TimeOfDay.Hour;
			dataRow["StandardMinute"] = daylightTransitionEnd.TimeOfDay.Minute;
			dataRow["StandardSecond"] = daylightTransitionEnd.TimeOfDay.Second;
			dataRow["DaylightBias"] = -(int)rule.DaylightDelta.TotalMinutes;
			dataRow["DaylightMonth"] = daylightTransitionStart.Month;
			dataRow["DaylightDay"] = daylightTransitionStart.Week;
			dataRow["DaylightDayOfWeek"] = daylightTransitionStart.DayOfWeek;
			dataRow["DaylightHour"] = daylightTransitionStart.TimeOfDay.Hour;
			dataRow["DaylightMinute"] = daylightTransitionStart.TimeOfDay.Minute;
			dataRow["DaylightSecond"] = daylightTransitionStart.TimeOfDay.Second;
		}
		else
		{
			dataRow["StandardMonth"] = 0;
			dataRow["StandardDay"] = 0;
			dataRow["StandardDayOfWeek"] = 0;
			dataRow["StandardHour"] = 0;
			dataRow["StandardMinute"] = 0;
			dataRow["StandardSecond"] = 0;
			dataRow["DaylightBias"] = 0;
			dataRow["DaylightMonth"] = 0;
			dataRow["DaylightDay"] = 0;
			dataRow["DaylightDayOfWeek"] = 0;
			dataRow["DaylightHour"] = 0;
			dataRow["DaylightMinute"] = 0;
			dataRow["DaylightSecond"] = 0;
		}
		rulesTable.Rows.Add(dataRow);
	}

	private void ClearTimeZoneTables()
	{
		using SecureSqlCommand secureSqlCommand = m_database.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("DELETE FROM [AccessSystem].[TimeZoneRuleBase]; DELETE FROM [AccessSystem].[TimeZoneDefinitionBase];");
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	private void SetNewImageProperty()
	{
		using SecureSqlCommand secureSqlCommand = m_database.Connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ApplicationPropertiesInsert");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = ApplicationProperty.NewImageStorage.ToString();
		secureSqlCommand.Parameters.Add("@value", SqlDbType.NVarChar, -1).Value = "true";
		secureSqlCommand.ExecuteNonQueryLogged();
	}
}
