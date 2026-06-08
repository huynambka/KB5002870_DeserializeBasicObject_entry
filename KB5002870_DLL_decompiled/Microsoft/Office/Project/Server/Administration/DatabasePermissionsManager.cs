using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Database;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class DatabasePermissionsManager
{
	private readonly PjSqlConnectionString _dbConnectionInfo;

	private readonly SqlServerManager _serverManager;

	private readonly SqlDatabaseManager _databaseManager;

	private IEnumerable<IServiceIdentityWithAccessToDatabase> _servicesThatNeedAccessToDatabase;

	private DatabasePermissionsManager(string sqlConnectionString)
	{
		_dbConnectionInfo = new PjSqlConnectionString(sqlConnectionString);
		_serverManager = SqlServerManager.FromConnectionString(_dbConnectionInfo.CorrespondingMaster);
		_databaseManager = SqlDatabaseManager.FromConnectionString(_dbConnectionInfo);
	}

	public static DatabasePermissionsManager GetInstance(PsiServiceApplication serviceApplication, IProjectDataStorage database)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		DatabasePermissionsManager databasePermissionsManager = new DatabasePermissionsManager(database.GetConnectionString(DatabaseAccessLevel.Admin));
		SPDatabase sPDatabase = database.SPDatabase;
		databasePermissionsManager.BuildListOfServiceIdentitiesThatNeedAccessToTheDatabase(serviceApplication, (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null));
		return databasePermissionsManager;
	}

	public void TryGrantServiceWindowsIdentitiesPermissionsToProjectServerSchema()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Granting service windows identities permissions on SQL database {0} (on {1})", new object[2] { _dbConnectionInfo.Database, _dbConnectionInfo.Server }));
		try
		{
			if (_databaseManager.IntegratedSecurity)
			{
				TryGrantServiceWindowsIdentitiesPermissionsToProjectServerDatabaseInternal();
				return;
			}
			ULS.SendTraceTag(1979976u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Skipped granting service identities permissions to the database because the database uses SQL authentication. Database name='{0}', Server name='{1}'", _dbConnectionInfo.Database, _dbConnectionInfo.Server);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void EnsureDatabaseRoles(IProjectServerSqlSession session)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Creating (and granting them permissions) SQL database roles on {0}", new object[1] { session.ConnectionStringForLogging }));
		try
		{
			SqlDatabaseRolesManager sqlDatabaseRolesManager = new SqlDatabaseRolesManager();
			ISqlDatabaseRoleDefinition sqlDatabaseRoleDefinition = sqlDatabaseRolesManager[ProjectServerDatabaseRole.PSDataAccessRole];
			SetSchemaLevelPermissions(sqlDatabaseRoleDefinition, PermissionOperation.Grant, new DataStoreEnum[4]
			{
				DataStoreEnum.PublishedStore,
				DataStoreEnum.ReportingStore,
				DataStoreEnum.VersionsStore,
				DataStoreEnum.WorkingStore
			}, SqlSchemaPermission.Execute, SqlSchemaPermission.Select, SqlSchemaPermission.Insert, SqlSchemaPermission.Update, SqlSchemaPermission.Delete, SqlSchemaPermission.ViewDefinition, SqlSchemaPermission.References);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlDatabasePermission.ViewDatabaseState);
			sqlDatabaseRoleDefinition = sqlDatabaseRolesManager[ProjectServerDatabaseRole.PSReportingSchemaAdmin];
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlDatabasePermission.CreateView);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlDatabasePermission.CreateTable);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlSchemaPermission.Alter, DataStoreEnum.ReportingStore);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlDatabasePermission.ViewDatabaseState);
			sqlDatabaseRoleDefinition = sqlDatabaseRolesManager[ProjectServerDatabaseRole.PSDataAccessRole];
			IDatabaseMetadata instance = DatabaseMetadata.GetInstance();
			SetTableLevelPermissions(sqlDatabaseRoleDefinition, PermissionOperation.Revoke, instance.Tables, SqlObjectPermission.DeniedOnPartitionedTables);
			sqlDatabaseRoleDefinition = sqlDatabaseRolesManager[ProjectServerDatabaseRole.PSDiagnosticsAccessRole];
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlSchemaPermission.Select, DataStoreEnum.DiagnosticStore);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlSchemaPermission.Execute, DataStoreEnum.DiagnosticStore);
			sqlDatabaseRoleDefinition.Update(PermissionOperation.Grant, SqlDatabasePermission.Showplan);
			sqlDatabaseRolesManager.EnsureSqlDatabaseRoles(session);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public IEnumerable<DatabasePermissionsStatus> CheckDatabaseForServiceCredentials()
	{
		ULS.SendTraceTag(4506211u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "Checking permissions for database {0} on server {1}.", _dbConnectionInfo.Database, _dbConnectionInfo.Server);
		List<DatabasePermissionsStatus> list = new List<DatabasePermissionsStatus>();
		foreach (IServiceIdentityWithAccessToDatabase item in _servicesThatNeedAccessToDatabase)
		{
			List<SqlDatabaseRole> list2 = item.SqlRolesTheIdentityMustBeIn.ToList();
			list2.Add(ContentDatabaseRole.SPDataAccessRole);
			foreach (SqlDatabaseRole item2 in list2)
			{
				DatabasePermissionsStatus databasePermissionsStatus = null;
				try
				{
					if (CheckDatabaseForCredentialInRole(item.NewUsername, item2))
					{
						databasePermissionsStatus = new DatabasePermissionsStatus(_dbConnectionInfo, item2, item, PermissionCheckResult.Success);
						ULS.SendTraceTag(4506240u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "DatabasePermissionsRule: {0}.", databasePermissionsStatus);
					}
					else
					{
						databasePermissionsStatus = new DatabasePermissionsStatus(_dbConnectionInfo, item2, item, PermissionCheckResult.Failed);
						ULS.SendTraceTag(4506241u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "DatabasePermissionsRule: {0}.", databasePermissionsStatus);
					}
				}
				catch (Exception ex)
				{
					databasePermissionsStatus = new DatabasePermissionsStatus(_dbConnectionInfo, item2, item, PermissionCheckResult.Exception, ex);
					ULS.SendExceptionTag(4506242u, ULSCat.msoulscat_PS_ProjectServerQueue, ex, "DatabasePermissionsRule: {0}.", databasePermissionsStatus);
				}
				finally
				{
					list.Add(databasePermissionsStatus);
				}
			}
		}
		return list;
	}

	private bool TryEnsureUserHasAccessToDatabase(string userName, IEnumerable<string> roles, out SqlServerLogin login)
	{
		try
		{
			_serverManager.GrantLogin(userName);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1979978u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, "Failed to add '{0}' to {1} database role on '{2}' (hosted on '{3}'). Could not grant access to the SQL server", userName, string.Join(", ", roles), _dbConnectionInfo.Database, _dbConnectionInfo.Server);
			login = null;
			return false;
		}
		if (!_serverManager.TryGetLoginByName(userName, out login))
		{
			return false;
		}
		try
		{
			_databaseManager.GrantAccess(login);
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1979979u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex2, "Failed to add '{0}' to {1} database role on '{2}' (hosted on '{3}'). Could not grant access to the database", userName, string.Join(", ", roles), _dbConnectionInfo.Database, _dbConnectionInfo.Server);
			login = null;
			return false;
		}
		return true;
	}

	internal bool TryGrantPermissionsToProjectServerSchema(IServiceIdentityWithAccessToDatabase identity)
	{
		return TryGrantPermissionsToProjectServerSchema(identity.NewUsername, identity.SqlRolesTheIdentityMustBeIn);
	}

	private bool TryGrantPermissionsToProjectServerSchema(string userName, SqlDatabaseRole[] roles, Action postAccessGranted = null)
	{
		SqlServerLogin login;
		bool flag = TryEnsureUserHasAccessToDatabase(userName, roles.Select((SqlDatabaseRole rn) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { rn })), out login);
		if (flag)
		{
			foreach (SqlDatabaseRole sqlDatabaseRole in roles)
			{
				try
				{
					_databaseManager.AddRoleMember(sqlDatabaseRole, login);
					ULS.SendTraceTag(1381455u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Successfully added {0} to {1} database role on '{2}' (hosted on '{3}')", login, sqlDatabaseRole, _dbConnectionInfo.Database, _dbConnectionInfo.Server);
				}
				catch (SqlException ex)
				{
					ULSEvent.eventProvGrantDatabaseAccessForUserFail.Send(userName, sqlDatabaseRole, _dbConnectionInfo.Database, _dbConnectionInfo.Server, ex.ToString());
					flag = false;
				}
			}
		}
		if (flag)
		{
			postAccessGranted?.Invoke();
		}
		return flag;
	}

	private bool CheckIfCurrentUserCanGrantPermissions(string userNamesString)
	{
		bool flag;
		bool flag2;
		try
		{
			flag = _serverManager.IsRoleMember(SqlServerRole.DatabaseCreator);
			flag2 = _serverManager.IsRoleMember(SqlServerRole.SecurityAdministrator);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventProvGrantDatabaseAccessFail.Send(userNamesString, _dbConnectionInfo.Database, _dbConnectionInfo.Server, ex.ToString());
			return false;
		}
		if (!flag && !flag2)
		{
			ULSEvent.eventProvGrantDatabaseAccessFail.Send(userNamesString, _dbConnectionInfo.Database, _dbConnectionInfo.Server, "Not enough permissions. The user must be member in 'securityadmin' and 'dbcreator' database roles");
			return false;
		}
		return true;
	}

	private void BuildListOfServiceIdentitiesThatNeedAccessToTheDatabase(PsiServiceApplication serviceApplication, SPContentDatabase contentDatabase)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		List<IServiceIdentityWithAccessToDatabase> list = new List<IServiceIdentityWithAccessToDatabase>();
		list.Add(PsiService.Local.QueueService);
		list.Add(PsiService.Local.EventService);
		list.Add(PsiService.Local.CalcService);
		list.Add(serviceApplication);
		if (serviceApplication.WebApplications != null)
		{
			if ((SPPersistedObject)(object)contentDatabase != (SPPersistedObject)null)
			{
				list.AddRange(from wa in serviceApplication.WebApplications
					where ((SPPersistedObject)contentDatabase.WebApplication).Id == ((SPPersistedObject)wa).Id
					select WebApplicationIdentityAdapter.GetInstance(wa));
			}
			else
			{
				list.AddRange(serviceApplication.WebApplications.Select((SPWebApplication wa) => WebApplicationIdentityAdapter.GetInstance(wa)));
			}
		}
		foreach (WorkManagementServiceIdentityAdapter serviceApplicationsIdentity in WorkManagementServiceIdentityAdapter.GetServiceApplicationsIdentities())
		{
			list.Add(serviceApplicationsIdentity);
		}
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			list.Add(TimerServiceIdentityAdapter.GetInstance());
		}
		_servicesThatNeedAccessToDatabase = list.Distinct((IServiceIdentityWithAccessToDatabase serviceIdentity) => serviceIdentity.NewUsername + string.Join("#", (IEnumerable<SqlDatabaseRole>)serviceIdentity.SqlRolesTheIdentityMustBeIn));
	}

	private bool TryGrantServiceWindowsIdentitiesPermissionsToProjectServerDatabaseInternal()
	{
		string text = string.Join(", ", _servicesThatNeedAccessToDatabase.Select((IServiceIdentityWithAccessToDatabase service) => service.NewUsername).Distinct());
		ULS.SendTraceTag(1381445u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Granting {0} access to ProjectService database '{1}' (hosted on '{2}')", text, _dbConnectionInfo.Database, _dbConnectionInfo.Server);
		bool flag = CheckIfCurrentUserCanGrantPermissions(text);
		if (flag)
		{
			foreach (IServiceIdentityWithAccessToDatabase item in _servicesThatNeedAccessToDatabase)
			{
				flag = TryGrantPermissionsToProjectServerSchema(item) && flag;
			}
		}
		return flag;
	}

	private static void SetSchemaLevelPermissions(ISqlDatabaseRoleDefinition role, PermissionOperation action, IEnumerable<DataStoreEnum> schemas, params SqlSchemaPermission[] permissions)
	{
		foreach (DataStoreEnum schema in schemas)
		{
			foreach (SqlSchemaPermission permission in permissions)
			{
				role.Update(action, permission, schema);
			}
		}
	}

	private static void SetTableLevelPermissions(ISqlDatabaseRoleDefinition role, PermissionOperation action, IEnumerable<ITableDefinition> tables, params SqlObjectPermission[] permissions)
	{
		Dictionary<string, DataStoreEnum> dictionary = new DataStoreEnum[5]
		{
			DataStoreEnum.PublishedStore,
			DataStoreEnum.WorkingStore,
			DataStoreEnum.VersionsStore,
			DataStoreEnum.ReportingStore,
			DataStoreEnum.DiagnosticStore
		}.ToDictionary((DataStoreEnum e) => e.GetSchemaName(DatabaseType.Content));
		foreach (ITableDefinition table in tables)
		{
			if (!dictionary.ContainsKey(table.Schema))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Changing object permissions for non-project schemas is not supported by the Database Permission Manager. Schema '{0}' is not a Project Database schema.", new object[1] { table.Schema });
				InvalidOperationException ex = new InvalidOperationException(text);
				ULS.SendExceptionTag(3774529u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, text);
				throw ex;
			}
			foreach (SqlObjectPermission permission in permissions)
			{
				role.Update(action, permission, table.Name, dictionary[table.Schema]);
			}
		}
	}

	private bool CheckDatabaseForCredentialInRole(string userName, SqlDatabaseRole role)
	{
		if (string.IsNullOrEmpty(userName))
		{
			throw new ArgumentNullException("userName");
		}
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		ULS.SendTraceTag(4506243u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "Checking permissions for user {0} in role {1} for database {2} on server {3}.", PIIUtility.FormatForPIIScrub(userName), role.ToInvariantString(), _dbConnectionInfo.Database, _dbConnectionInfo.Server);
		if (_serverManager.TryGetLoginByName(userName, out var login))
		{
			return _databaseManager.IsRoleMember(role, login);
		}
		return false;
	}
}
