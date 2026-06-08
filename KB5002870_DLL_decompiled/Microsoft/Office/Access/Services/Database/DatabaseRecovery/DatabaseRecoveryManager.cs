using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

public class DatabaseRecoveryManager
{
	private string subscriptionID;

	private string managementEndpoint;

	private X509Certificate2 managementCertificate;

	private bool IsRecoveryComplete;

	private int countOfDatabasesOnPrimaryServer;

	private int countOfDatabasesOnRecoveryServer;

	internal DatabaseRecoveryManager(string subscriptionID, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		this.subscriptionID = subscriptionID;
		this.managementEndpoint = managementEndpoint;
		this.managementCertificate = managementCertificate;
		countOfDatabasesOnPrimaryServer = 0;
		countOfDatabasesOnRecoveryServer = 0;
	}

	public List<RecoverableDatabase> ListDatabasesNotPresentInRecovery(string primaryServerName, string recoveryServerName)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseRecovery, DatabaseRecoveryOperationType.ServerRecoverableDatabaseInformation);
		GetRecoverableDatabases getRecoverableDatabases = new GetRecoverableDatabases(subscriptionID, managementEndpoint, managementCertificate);
		GetListOfAllDatabases getListOfAllDatabases = new GetListOfAllDatabases(subscriptionID, managementEndpoint, managementCertificate);
		ULS.SendTraceTag(7630853u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesNotPresentInRecovery: The subscription ID is {0}", subscriptionID);
		ULS.SendTraceTag(7630854u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesNotPresentInRecovery: The primary and recovery server names are: {0} and {1} ", primaryServerName, recoveryServerName);
		List<RecoverableDatabase> list = getRecoverableDatabases.ListRecoverableDatabase(primaryServerName);
		List<DatabaseDetails> list2 = getListOfAllDatabases.ListAllDatabases(recoveryServerName);
		countOfDatabasesOnPrimaryServer = list.Count;
		monitoredScopeToLogResponseData.AppendNote("server", primaryServerName);
		monitoredScopeToLogResponseData.AppendNote("DatabaseCount", countOfDatabasesOnPrimaryServer);
		List<RecoverableDatabase> list3 = new List<RecoverableDatabase>();
		if (list != null || list.Count != 0)
		{
			if (list2 != null || list2.Count != 0)
			{
				foreach (RecoverableDatabase item in list)
				{
					bool flag = false;
					foreach (DatabaseDetails item2 in list2)
					{
						if (item.Name == item2.Name)
						{
							flag = true;
							countOfDatabasesOnRecoveryServer++;
							ULS.SendTraceTag(7630855u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesNotPresentInRecovery: The database {0} is present on both primary server {1} and recovery server {2}", item.Name, primaryServerName, recoveryServerName);
							break;
						}
					}
					if (!flag)
					{
						list3.Add(item);
					}
				}
			}
			else
			{
				list3 = list;
				ULS.SendTraceTag(7630856u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesNotPresentInRecovery: There are no databases on recovery server {0}", recoveryServerName);
			}
		}
		else
		{
			ULS.SendTraceTag(7630857u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovery.ListDatabasesNotPresentInRecovery: There are no databases on primary server {0}", primaryServerName);
		}
		monitoredScopeToLogResponseData.AppendNote("databaseNotOnRecovery", list3.Count);
		return list3;
	}

	public List<RecoverableDatabase> ListDatabasesWithoutRecoveryRequest(string targetServerName, List<RecoverableDatabase> databasesNotOnRecovery)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseRecovery, DatabaseRecoveryOperationType.DatabaseOperationInformation);
		string text = "Database Recovery";
		List<RecoverableDatabase> list = new List<RecoverableDatabase>();
		GetDatabaseOperations getDatabaseOperations = new GetDatabaseOperations(subscriptionID, managementEndpoint, managementCertificate);
		List<DatabaseOperation> list2 = getDatabaseOperations.ListByServer(targetServerName);
		ULS.SendTraceTag(7630858u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesWithoutRecoveryRequest: The subscription ID is {0}", subscriptionID);
		ULS.SendTraceTag(7630859u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesWithoutRecoveryRequest: The recovery server names is: {0} ", targetServerName);
		if (list2 != null)
		{
			foreach (RecoverableDatabase item in databasesNotOnRecovery)
			{
				bool flag = false;
				foreach (DatabaseOperation item2 in list2)
				{
					if (item.Name == item2.DatabaseName)
					{
						if (item2.Name == text && item2.StatusDescription == "IN_PROGRESS")
						{
							ULS.SendTraceTag(7630860u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesWithoutRecoveryRequest: We already have a Disaster Recovery request for the database: {0}", item2.DatabaseName);
							monitoredScopeToLogResponseData.AppendNote("DatabaseWithRecoveryRequestInQueue", item.Name);
							flag = true;
							break;
						}
						if (item2.Name == text && item2.StatusDescription == "Failed")
						{
							ULS.SendTraceTag(7630861u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesWithoutRecoveryRequest: There was an error in creating a previous database request on this database {0}, error description is {1}", item2.DatabaseName, item2.Error);
						}
					}
				}
				if (!flag)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(7630862u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.ListDatabasesWithoutRecoveryRequest: There are no database operations found for the recovery server", targetServerName);
			list = databasesNotOnRecovery;
		}
		monitoredScopeToLogResponseData.AppendNote("DatabaseCountWithNoRecoveryRequest", list.Count);
		return list;
	}

	private void CreateRecoveryRequests(List<RecoverableDatabase> ListOfRecoverableDatabases, string recoveryServerName)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseRecovery, DatabaseRecoveryOperationType.DatabaseRecoveryRequest);
		CreateDatabaseRecoveryRequest createDatabaseRecoveryRequest = new CreateDatabaseRecoveryRequest(subscriptionID, managementEndpoint, managementCertificate);
		foreach (RecoverableDatabase ListOfRecoverableDatabase in ListOfRecoverableDatabases)
		{
			XDocument xDocument = new XDocument();
			ULS.SendTraceTag(7630863u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.CreateRecoveryRequest: A new recovery request is being created for database {0} from primary server {1} to recovery server {2}", ListOfRecoverableDatabase.Name, ListOfRecoverableDatabase.ServerName, recoveryServerName);
			monitoredScopeToLogResponseData.AppendNote("DatabaseName", ListOfRecoverableDatabase.Name);
			monitoredScopeToLogResponseData.AppendNote("PrimaryServerName", ListOfRecoverableDatabase.ServerName);
			monitoredScopeToLogResponseData.AppendNote("TargetServerName", recoveryServerName);
			xDocument = createDatabaseRecoveryRequest.CreateRecoveryRequest(ListOfRecoverableDatabase.ServerName, ListOfRecoverableDatabase.Name, recoveryServerName, ListOfRecoverableDatabase.Name);
			ULS.SendTraceTag(7630864u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.CreateRecoveryRequest: A response for the database recovery request for db {0} is {1} ", ListOfRecoverableDatabase.Name, xDocument);
		}
	}

	public bool RecoverAllDatabasesForServer(string primaryServerName, string recoveryServerName)
	{
		List<RecoverableDatabase> databasesNotOnRecovery = ListDatabasesNotPresentInRecovery(primaryServerName, recoveryServerName);
		if (countOfDatabasesOnPrimaryServer == countOfDatabasesOnRecoveryServer)
		{
			IsRecoveryComplete = true;
			ULS.SendTraceTag(7630865u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovery.RecoverAllDatabasesForServer: Recovery process has been completed for primary server {0} and recovery server {1}", primaryServerName, recoveryServerName);
		}
		if (!IsRecoveryComplete)
		{
			List<RecoverableDatabase> list = ListDatabasesWithoutRecoveryRequest(recoveryServerName, databasesNotOnRecovery);
			if (list != null || list.Count != 0)
			{
				CreateRecoveryRequests(list, recoveryServerName);
			}
		}
		return IsRecoveryComplete;
	}
}
