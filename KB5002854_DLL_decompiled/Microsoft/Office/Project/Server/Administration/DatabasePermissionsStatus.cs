using System;
using Microsoft.Office.Project.Server.Data;

namespace Microsoft.Office.Project.Server.Administration;

internal sealed class DatabasePermissionsStatus
{
	private string _exceptionMessage;

	public string Database { get; private set; }

	public string Server { get; private set; }

	public SqlDatabaseRole Role { get; private set; }

	public PermissionCheckResult PermissionStatus { get; private set; }

	public string ServiceName { get; private set; }

	public string ServiceCredential { get; private set; }

	public string Description => ToString();

	public DatabasePermissionsStatus(PjSqlConnectionString connectionString, SqlDatabaseRole role, IServiceIdentityWithAccessToDatabase serviceIdentity, PermissionCheckResult status, Exception ex = null)
	{
		Database = connectionString.Database;
		Server = connectionString.Server;
		Role = role;
		PermissionStatus = status;
		ServiceName = serviceIdentity.Name;
		ServiceCredential = serviceIdentity.NewUsername;
		_exceptionMessage = ((ex == null) ? string.Empty : ex.Message);
	}

	public override string ToString()
	{
		return PermissionStatus switch
		{
			PermissionCheckResult.Success => PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_ResultPassed", ServiceCredential, ServiceName, Role.ToString(), Database, Server), 
			PermissionCheckResult.Failed => PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_ResultFailedError", ServiceCredential, ServiceName, Role.ToString(), Database, Server), 
			PermissionCheckResult.Exception => PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_ResultFailedError_WithWarning", ServiceCredential, ServiceName, Role.ToString(), Database, Server, _exceptionMessage), 
			_ => string.Empty, 
		};
	}
}
