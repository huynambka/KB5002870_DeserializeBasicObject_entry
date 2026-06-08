using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SecureStoreService.Server.Upgrade;

[ActionBaseType(typeof(SecureStoreDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.2.0")]
[Guid("46E1BAFD-78E4-4b36-8F8D-F8DAAF5F764E")]
[TargetSchemaVersion("15.0.3.0")]
[TargetUpgradableObject(typeof(SecureStoreServiceDatabase))]
internal class SecureStoreDatabaseSequence : SPDatabaseSequence, IBuildVersioned
{
	private static readonly Guid BuildVersionId = Guid.Empty;

	private static readonly Version SecureStore2010RtmVersion = new Version("14.0.4730.1010");

	public Version BuildVersion
	{
		get
		{
			Version version = ((SPDatabaseSequence)this).GetVersion(BuildVersionId, MinSupportedBuildVersion);
			((SPDelegate)this).Log.Debug(string.Format(CultureInfo.InvariantCulture, "SecureStoreDatabaseSequence returns BuildVersion '{0}'", new object[1] { (version == null) ? "(null)" : version.ToString() }));
			return version;
		}
		set
		{
			((SPDelegate)this).Log.Debug(string.Format(CultureInfo.InvariantCulture, "Setting SecureStoreDatabaseSequence version (guid '{0}') to BuildVersion '{1}'", new object[2]
			{
				BuildVersionId,
				(value == null) ? "(null)" : value.ToString()
			}));
			((SPDatabaseSequence)this).SetVersion(BuildVersionId, value);
		}
	}

	public Version MinSupportedBuildVersion => SecureStore2010RtmVersion;

	public Version TargetBuildVersion => SecureStoreProviderInformation.CurrentBuildFileVersion;

	internal SecureStoreServiceDatabase SecureStoreDatabase => ((SPSequence)this).UpgradableObject as SecureStoreServiceDatabase;

	protected override string DatabaseConnectionString => ((SPDatabase)SecureStoreDatabase).DatabaseConnectionString;

	public override void Upgrade()
	{
		DropAllRoles();
		((SPDatabaseSequence)this).Upgrade();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Template\\sql\\SecureStoreDb.sql");
		((SPDelegate)this).Log.Debug("Recreating stored procedures, functions, indexes and constraints.");
		SecureStoreDatabase.SqlSession.ExecuteScript(currentGenericSetupPath);
		SecureStoreServiceApplication serviceApplication = SecureStoreDatabase.ServiceApplication;
		if ((SPPersistedObject)(object)serviceApplication != (SPPersistedObject)null)
		{
			serviceApplication.GrantApplicationPoolAccess();
		}
	}

	private void DropAllRoles()
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandTimeout = 0;
			sqlCommand.CommandText = "\r\n                    IF DATABASE_PRINCIPAL_ID(@Role) IS NOT NULL\r\n                        BEGIN\r\n                            DECLARE @RoleMemberName sysname;\r\n                            DECLARE Member_Cursor CURSOR LOCAL FAST_FORWARD FOR\r\n\r\n                            SELECT name\r\n                            FROM sys.database_principals\r\n                            WHERE principal_id IN (\r\n                                SELECT member_principal_id\r\n                                FROM sys.database_role_members\r\n                                WHERE role_principal_id IN (\r\n                                    SELECT principal_id\r\n                                    FROM sys.database_principals\r\n                                    WHERE name = @Role AND type = 'R'));\r\n\r\n                            OPEN Member_Cursor;\r\n\r\n                            FETCH NEXT FROM Member_Cursor\r\n                            INTO @RoleMemberName\r\n\r\n                            WHILE @@FETCH_STATUS = 0\r\n                            BEGIN\r\n                                EXEC sp_droprolemember @rolename = @Role, @membername = @RoleMemberName\r\n\r\n                                FETCH NEXT FROM Member_Cursor\r\n                                INTO @RoleMemberName\r\n                            END;\r\n\r\n                            CLOSE Member_Cursor;\r\n                            DEALLOCATE Member_Cursor;\r\n\r\n                            DECLARE @Sql NVARCHAR(4000) = N'DROP ROLE ' + QUOTENAME(@Role);\r\n                            EXECUTE sp_executesql @Sql;\r\n                        END\r\n                    ";
			sqlCommand.Parameters.Add("@Role", SqlDbType.NVarChar).Value = "SPReadOnly";
			SecureStoreDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
			sqlCommand.Parameters["@Role"].Value = "SPDataAccess";
			SecureStoreDatabase.SqlSession.ExecuteNonQuery(sqlCommand);
		}
		((SPDelegate)this).Log.Debug("Dropping all SQL roles and rolemembers of db_owner.");
	}
}
