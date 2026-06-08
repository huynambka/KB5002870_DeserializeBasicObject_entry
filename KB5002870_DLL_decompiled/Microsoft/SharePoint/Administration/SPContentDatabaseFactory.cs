using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Administration;

internal class SPContentDatabaseFactory : SPDatabaseFactory
{
	internal SPWebApplication app;

	internal string databaseServer;

	internal string databaseName;

	internal SPSearchServiceInstance searchServiceInstance;

	internal List<SPContentDatabase> contentDatabases = new List<SPContentDatabase>();

	public SPContentDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
		: base(roles, databaseUserName, databasePassword)
	{
	}

	internal void Create(bool isPrebaked)
	{
		if (isPrebaked)
		{
			string[] databaseRoles = base.DatabaseRoles;
			foreach (string text in databaseRoles)
			{
				RestorePrebakedDatabase(text);
				List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = getAnswerFileAndPrebakedDatabasePair(text);
				if (answerFileAndPrebakedDatabasePair.Count == 0)
				{
					throw new SPException("No AnswerFile db and prebaked db pair found for Role" + text);
				}
				foreach (AnswerFileDBAndPrebakedDBPair item in answerFileAndPrebakedDatabasePair)
				{
					ULS.SendTraceTag(5890126u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Attaching prebaked database {0} in server {1} for role {2}", item.AnswerFileDBName, item.ServerName, text);
					SPContentDatabase sPContentDatabase = app.ContentDatabases.Add(item.ServerName, item.AnswerFileDBName, m_databaseUserName, m_databasePassword, 5000, 100000, 0, provision: false, Guid.Empty, 0);
					sPContentDatabase.SearchServiceInstance = (SPServiceInstance)(object)searchServiceInstance;
					contentDatabases.Add(sPContentDatabase);
					ULS.SendTraceTag(5890127u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database : {0} successfully attached", item.AnswerFileDBName);
					if (base.TargetEnv.Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase))
					{
						UpdateGridTenantDB(item.PrebakedDBName, item.AnswerFileDBName, item.ServerName);
					}
				}
			}
		}
		else
		{
			int num = 0;
			if (app.UseLatestDatabaseSchema)
			{
				num |= 0x80;
			}
			ULS.SendTraceTag(5890128u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}, on {1}, for the web application.", databaseName, databaseServer);
			SPContentDatabase sPContentDatabase2 = app.ContentDatabases.Add(databaseServer, databaseName, m_databaseUserName, m_databasePassword, 2000, 5000, 0, provision: true, Guid.Empty, num);
			sPContentDatabase2.SearchServiceInstance = (SPServiceInstance)(object)searchServiceInstance;
			sPContentDatabase2.Update();
			contentDatabases.Add(sPContentDatabase2);
		}
		ULS.SendTraceTag(5890129u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPContentDatabaseFactory.Create()");
	}
}
