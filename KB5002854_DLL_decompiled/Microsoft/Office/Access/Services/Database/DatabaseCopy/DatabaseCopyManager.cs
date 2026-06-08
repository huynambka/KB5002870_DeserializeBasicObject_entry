using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Office.Access.Services.Database.DatabaseRecovery;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal class DatabaseCopyManager : IDatabaseCopyManager
{
	private const int MaxWaitTimeInMinutes = 5;

	private string subscriptionId;

	private string managementEndpoint;

	private X509Certificate2 managementCertificate;

	public DatabaseCopyManager(string subscriptionId, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		this.subscriptionId = subscriptionId;
		this.managementEndpoint = managementEndpoint;
		this.managementCertificate = managementCertificate;
	}

	public void Copy(IDatabaseCopyContext databaseCopyContext)
	{
		try
		{
			if (!StartDatabaseCopy(databaseCopyContext))
			{
				ULS.SendTraceTag(7952019u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.Copy: Database copy start is failed: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
				throw new DatabaseProviderException(DatabaseProviderError.UndefinedError);
			}
			WaitForCopyCompleted(databaseCopyContext);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7952020u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}

	internal bool StartDatabaseCopy(IDatabaseCopyContext databaseCopyContext)
	{
		DatabaseCopy databaseCopy = new DatabaseCopy(subscriptionId, managementEndpoint, managementCertificate);
		ULS.SendTraceTag(7952021u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.StartDatabaseCopy: Starting copy for source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
		if (!databaseCopy.Start(databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName, out var operationGuid))
		{
			ULS.SendTraceTag(7952022u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.StartDatabaseCopy: Failed to start copy for source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
			return false;
		}
		databaseCopyContext.OperationGuid = operationGuid;
		return operationGuid != null;
	}

	public void WaitForCopyCompleted(IDatabaseCopyContext databaseCopyContext)
	{
		ULS.SendTraceTag(7952023u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompleted: Will wait until copy of database is completed: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
		if (!WaitForCopyCompletedInternal(databaseCopyContext.SourceServerName, databaseCopyContext.OperationGuid) || !WaitForCopyCompletedInternal(databaseCopyContext.TargetServerName, databaseCopyContext.OperationGuid))
		{
			ULS.SendTraceTag(7952024u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompleted: Database copy never reached completed state: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
			throw new DatabaseProviderException(DatabaseProviderError.UndefinedError);
		}
		ULS.SendTraceTag(7952025u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompleted: Database copy is completed: source server: {0}, target server: {1}, database: {2}.", databaseCopyContext.SourceServerName, databaseCopyContext.TargetServerName, databaseCopyContext.DatabaseName);
	}

	private void GetDatabaseCopyStatusOnServer(string serverName, string operationGuid, out DatabaseOperation copyStatus)
	{
		GetDatabaseOperations getDatabaseOperations = new GetDatabaseOperations(subscriptionId, managementEndpoint, managementCertificate);
		copyStatus = getDatabaseOperations.GetDatabaseOperationStatus(serverName, operationGuid);
	}

	private bool WaitForCopyCompletedInternal(string serverName, string operationGuid)
	{
		bool flag = false;
		int num = 0;
		int num2 = 30000;
		int num3 = 300000;
		while (!flag && num <= num3)
		{
			GetDatabaseCopyStatusOnServer(serverName, operationGuid, out var copyStatus);
			if (string.IsNullOrEmpty(copyStatus.State) && num >= num2)
			{
				ULS.SendTraceTag(7952026u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompletedInternal: No database copy status records returned for server name:'{0}'; OperationGuid:'{1}'; WaitTime:'{2}'ms.", serverName, operationGuid, num);
				throw new DatabaseProviderException(DatabaseProviderError.UndefinedError);
			}
			if (copyStatus.ErrorCode != 0)
			{
				ULS.SendTraceTag(7952027u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompletedInternal: Database copy failed for server name:'{0}'; database name:'{1}'; ErrorCode:'{2}'; Error:'{3}'.", serverName, copyStatus.DatabaseName, copyStatus.ErrorCode, copyStatus.Error);
				flag = false;
				break;
			}
			if (copyStatus.PercentComplete == 100)
			{
				flag = true;
				ULS.SendTraceTag(7952028u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopyManager.WaitForCopyCompletedInternal: Database copy completed for server name:'{0}'; database name:'{1}'; OperationGuid:'{2}'.", serverName, copyStatus.DatabaseName, operationGuid);
			}
			else
			{
				Thread.Sleep(5000);
				num += 5000;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(7952029u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopyManager.WaitForCopyCompletedInternal: server name:'{0}'; OperationGuid:'{1}'; copyInCompletedState:'{2}'.", serverName, operationGuid, flag);
		}
		return flag;
	}
}
