using System;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Access.Services.Database;

internal class DacOperationConnection : IDisposable
{
	private const string DacUser = "DacDBO";

	private NetworkCredential m_credential;

	private string m_connectionString;

	private IDatabaseConfiguration m_databaseConfiguration;

	public string ConnectionString => m_connectionString;

	public static DacOperationConnection Create(IDatabaseConfiguration databaseConfiguration)
	{
		NetworkCredential credential;
		string connectionStringForDac = DataHost.GetConnectionStringForDac(databaseConfiguration, out credential);
		DacOperationConnection dacOperationConnection = new DacOperationConnection(databaseConfiguration, credential, connectionStringForDac);
		dacOperationConnection.BeginOperation();
		return dacOperationConnection;
	}

	public void Dispose()
	{
		EndOperation();
	}

	private DacOperationConnection(IDatabaseConfiguration databaseConfiguration, NetworkCredential credential, string connectionString)
	{
		m_databaseConfiguration = databaseConfiguration;
		m_credential = credential;
		m_connectionString = connectionString;
	}

	private void BeginOperation()
	{
		try
		{
			using IServer server = ServerFactory.Create(m_databaseConfiguration);
			using IDatabase database = server.Databases.Get(m_databaseConfiguration);
			if (!SPKillSwitch.IsActivated(new Guid("A2209598-2E81-4812-A1B0-553FCB62BD50"), "2/22/2018", "Access_PackageAppTimerJob_KeepDatabaseAsReadOnly"))
			{
				server.Logins.Recreate(m_credential);
				bool flag = database.IsReadOnly();
				if (flag)
				{
					ULS.SendTraceTag(36292622u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacOperationConnection.BeginOperation: Set database as read-write temporarily to create temporary DAC operation objects. Login: {0}.", m_credential.UserName);
					database.SetReadWrite(DatabaseReadWriteState.ReadWrite);
				}
				try
				{
					database.Users.Recreate("DacDBO", m_credential.UserName);
					database.Users.GrantPermission("DacDBO", "db_owner");
					return;
				}
				finally
				{
					if (flag)
					{
						ULS.SendTraceTag(36292623u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacOperationConnection.BeginOperation: Reset database as read-only.");
						database.SetReadWrite(DatabaseReadWriteState.Read);
					}
				}
			}
			server.Logins.Recreate(m_credential);
			database.Users.Recreate("DacDBO", m_credential.UserName);
			database.Users.GrantPermission("DacDBO", "db_owner");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2102738u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "DacOperationConnection.BeginOperation: Failed to create temporary DAC operation objects. Login: {0}. Exception: {{{1}}}", m_credential.UserName, ex);
			EndOperation();
			throw;
		}
	}

	private void EndOperation()
	{
		try
		{
			using IServer server = ServerFactory.Create(m_databaseConfiguration);
			using IDatabase database = server.Databases.Get(m_databaseConfiguration);
			if (!SPKillSwitch.IsActivated(new Guid("A2209598-2E81-4812-A1B0-553FCB62BD50"), "2/22/2018", "Access_PackageAppTimerJob_KeepDatabaseAsReadOnly"))
			{
				if (!database.IsReadOnly())
				{
					database.Users.Delete("DacDBO");
				}
				else
				{
					ULS.SendTraceTag(36292624u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Monitorable, "DacOperationConnection.EndOperation: Skip deleting user from database which is read-only.");
				}
				server.Logins.Delete(m_credential.UserName);
			}
			else
			{
				database.Users.Delete("DacDBO");
				server.Logins.Delete(m_credential.UserName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2102746u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "DacOperationConnection.EndOperation: Failed to clean-up DAC operation database objects. Exception: {{{0}}}", ex);
			throw;
		}
	}
}
