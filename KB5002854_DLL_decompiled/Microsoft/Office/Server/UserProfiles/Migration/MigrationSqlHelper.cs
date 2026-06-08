using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.UserProfiles.Migration;

internal static class MigrationSqlHelper
{
	internal static void UpdateTenantData(SqlSession session, string dbSchema, Microsoft.Office.Server.Administration.PartitionProperties partitionProperties)
	{
	}

	internal static void TruncateSearchTables(SqlSession session, string dbSchema)
	{
	}

	internal static bool DoesTenantPartitionExist(SqlSession session, string dbSchema, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetUserProfileUsers(SqlSession session, string dbSchema, Guid partitionId, List<Microsoft.Office.Server.UserProfiles.Migration.UserProfileApplicationMigrationEntity> entities)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetUserProfileGroups(SqlSession session, string dbSchema, Guid partitionId, List<Microsoft.Office.Server.UserProfiles.Migration.UserProfileApplicationMigrationEntity> entities)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<string> GetPartitionedTableNames(SqlSession session, string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ToggleTableConstraints(SqlSession session, string dbSchema, bool enableConstraint)
	{
	}

	internal static void AddDefaultPartitionData(SqlSession session, string dbSchema)
	{
	}

	internal static void CreateMigrationStoredProcedures(SqlSession session, string dbSchema)
	{
	}

	internal static bool DoMigrationStoredProceduresExist(SqlSession session, string dbSchema)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void UpdatePartitionedData(SqlSession session, string dbSchema, string tableName, Guid oldPartitionId, Guid newPartitionId)
	{
	}

	internal static void MigrateAccounts(SqlSession session, string dbSchema, Guid partitionId, IEnumerable<Microsoft.Office.Server.UserProfiles.Migration.UserProfileApplicationMigrationEntity> entities)
	{
	}

	internal static void MarkAccountsForDeletion(SqlSession session, string dbSchema, Guid partitionId, IEnumerable<Microsoft.Office.Server.UserProfiles.Migration.UserProfileApplicationMigrationEntity> entities)
	{
	}

	internal static string StripSchemaPrefix(string identifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureMigrationStatusTable(SqlSession session)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.Migration.MigrationStatus SetMigrationStatus(SqlSession session, Microsoft.Office.Server.UserProfiles.Migration.MigrationStep step, string description, Microsoft.Office.Server.UserProfiles.Migration.MigrationStatus status)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
