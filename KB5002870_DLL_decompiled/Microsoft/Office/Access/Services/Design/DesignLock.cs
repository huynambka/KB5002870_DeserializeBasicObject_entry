using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal class DesignLock : MandatoryUsingObject
{
	private readonly IDatabaseConfiguration m_configuration;

	public DesignLock(IDatabaseConfiguration configuration)
	{
		if (configuration == null)
		{
			throw new ArgumentNullException("configuration", "database configuration cannot be null");
		}
		m_configuration = configuration;
		Lock();
	}

	public override void Dispose()
	{
		Unlock();
		base.Dispose();
	}

	protected virtual void SetLockCommandTextAndType(SecureSqlCommand command)
	{
		command.CommandType = CommandType.StoredProcedure;
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ApplicationDesignLockSet");
	}

	private void Lock()
	{
		ULS.SendTraceTag(2470916u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DesignLock.Lock: Attempting to lock. Application '{0}'.", ContextScope.Current.Application.ID);
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnection();
		using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
		SetLockCommandTextAndType(secureSqlCommand);
		secureSqlCommand.ExecuteNonQueryLogged();
	}

	private void Unlock()
	{
		ULS.SendTraceTag(2470917u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DesignLock.Unlock: Attempting to release lock. Application: '{0}'.", ContextScope.Current.Application.ID);
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = OpenConnection();
		using SecureSqlCommand secureSqlCommand = elevatedSqlConnectionScope.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ApplicationDesignLockClear");
		SqlParameter sqlParameter = secureSqlCommand.Parameters.Add("@status", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		int num = -2;
		for (int i = 0; i < 3; i++)
		{
			if (num != -2)
			{
				break;
			}
			num = secureSqlCommand.TryExecuteNonQueryLogged();
		}
		if ((int)sqlParameter.Value != 1)
		{
			ULS.SendTraceTag(2470918u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "DesignLock.Unlock: Attempting to release lock when no lock exists. Application '{0}'.", ContextScope.Current.Application.ID);
		}
	}

	private ElevatedSqlConnectionScope OpenConnection()
	{
		return DataHost.OpenConnectionForDatabaseManagement(m_configuration, m_configuration.DatabaseName);
	}
}
