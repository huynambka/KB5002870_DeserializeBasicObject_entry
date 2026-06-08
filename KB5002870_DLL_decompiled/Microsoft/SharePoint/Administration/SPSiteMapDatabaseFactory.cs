using System.Data.SqlClient;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPSiteMapDatabaseFactory : SPDatabaseFactory
{
	private SPSiteMapDatabase database;

	internal SqlConnectionStringBuilder databaseParameters;

	public SPSiteMapDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		: base(roles, databaseUserName, databasePassword)
	{
	}

	internal SPSiteMapDatabase Create(bool isPrebaked)
	{
		if (isPrebaked)
		{
			string[] databaseRoles = base.DatabaseRoles;
			foreach (string role in databaseRoles)
			{
				m_answerFileDatabaseNameList = GetAnswerFileInformation(role);
				ULS.SendTraceTag(5890135u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Prebaked database, {0}", m_answerFileDatabaseNameList.FirstOrDefault().DBName);
				databaseParameters.InitialCatalog = m_answerFileDatabaseNameList.FirstOrDefault().DBName;
				databaseParameters.DataSource = m_answerFileDatabaseNameList.FirstOrDefault().ServerName;
				database = SPSiteMapDatabase.Create(SPDatabaseParameters.CreateParameters(databaseParameters.InitialCatalog, databaseParameters.DataSource, databaseParameters.UserID, SPSecureString.FromString(databaseParameters.Password), databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
				ULS.SendTraceTag(5890136u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the Prebaked database, {0}", m_answerFileDatabaseNameList.FirstOrDefault().DBName);
				database.Status = SPObjectStatus.Provisioning;
				database.Update();
				RestorePrebakedDatabase(role);
				database.GrantOwnerAccessToDatabaseAccount();
				ULS.SendTraceTag(5890137u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the Prebaked database, {0}", m_answerFileDatabaseNameList.FirstOrDefault().DBName);
				try
				{
					database.CreateContentSafeStoredProcedureRole();
					database.EnsureTimerServiceAccess();
					database.EnsureApplicationPoolAccess();
				}
				catch (SqlException ex)
				{
					if (ex.Number != 3906)
					{
						throw;
					}
					ULS.SendTraceTag(5890138u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SiteMap database '{0}' failed.", database.Name);
				}
				database.Status = SPObjectStatus.Online;
				database.Update();
			}
		}
		else
		{
			ULS.SendTraceTag(5890139u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", databaseParameters.InitialCatalog);
			database = SPSiteMapDatabase.Create(SPDatabaseParameters.CreateParameters(databaseParameters.InitialCatalog, databaseParameters.DataSource, databaseParameters.UserID, SPSecureString.FromString(databaseParameters.Password), databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
			ULS.SendTraceTag(5890140u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", databaseParameters.InitialCatalog);
			database.Provision();
			ULS.SendTraceTag(5890141u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the database, {0}", databaseParameters.InitialCatalog);
		}
		ULS.SendTraceTag(5890142u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSiteMapDatabaseFactory.Create() ");
		return database;
	}
}
