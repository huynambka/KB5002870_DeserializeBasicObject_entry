using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPSubscriptionSettingsDatabaseFactory : SPDatabaseFactory
{
	private SPSubscriptionSettingsDatabase database;

	internal SPDatabaseParameters databaseParameters;

	internal SPDatabaseParameterOptions databaseOptions;

	public SPSubscriptionSettingsDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		: base(roles, databaseUserName, databasePassword)
	{
	}

	internal SPSubscriptionSettingsDatabase Create(bool isPrebaked)
	{
		if (isPrebaked)
		{
			string[] databaseRoles = base.DatabaseRoles;
			foreach (string role in databaseRoles)
			{
				m_answerFileDatabaseNameList = GetAnswerFileInformation(role);
				ULS.SendTraceTag(5890130u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Prebaked database, {0}", m_answerFileDatabaseNameList.FirstOrDefault().DBName);
				SPDatabaseParameters sPDatabaseParameters = SPDatabaseParameters.CreateParameters(m_answerFileDatabaseNameList.FirstOrDefault().DBName, m_answerFileDatabaseNameList.FirstOrDefault().ServerName, databaseParameters.Username, databaseParameters.Password, databaseParameters.FailoverPartner, databaseOptions);
				database = SPSubscriptionSettingsDatabase.Create(sPDatabaseParameters, sPDatabaseParameters.FailoverPartner);
				database.Update();
				ULS.SendTraceTag(5890131u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the Prebaked database, {0}", sPDatabaseParameters.Database);
				database.Status = SPObjectStatus.Provisioning;
				RestorePrebakedDatabase(role);
				database.EnsureTimerServiceAccess();
				database.EnsureApplicationPoolRole();
				database.Status = SPObjectStatus.Online;
				database.Update();
			}
		}
		else
		{
			ULS.SendTraceTag(5890132u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", databaseParameters.Database);
			database = SPSubscriptionSettingsDatabase.Create(databaseParameters, databaseParameters.FailoverPartner);
			database.Update();
			ULS.SendTraceTag(5890133u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", databaseParameters.Database);
		}
		ULS.SendTraceTag(5890134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSubscriptionSettingsDatabaseFactory.Create()");
		return database;
	}
}
