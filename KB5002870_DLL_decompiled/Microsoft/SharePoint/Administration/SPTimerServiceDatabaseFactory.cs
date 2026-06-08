using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPTimerServiceDatabaseFactory : SPDatabaseFactory
{
	private SPTimerServiceDatabase database;

	internal SqlConnectionStringBuilder databaseParameters;

	public SPTimerServiceDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		: base(roles, databaseUserName, databasePassword)
	{
	}

	internal SPTimerServiceDatabase Create()
	{
		ULS.SendTraceTag(25002850u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", databaseParameters.InitialCatalog);
		database = SPTimerServiceDatabase.Create(SPDatabaseParameters.CreateParameters(databaseParameters.InitialCatalog, databaseParameters.DataSource, databaseParameters.UserID, SPSecureString.FromString(databaseParameters.Password), databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
		ULS.SendTraceTag(25002851u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", databaseParameters.InitialCatalog);
		database.Provision();
		ULS.SendTraceTag(25002880u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the database, {0}", databaseParameters.InitialCatalog);
		ULS.SendTraceTag(25002881u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPTimerServiceDatabaseFactory.Create() ");
		return database;
	}
}
