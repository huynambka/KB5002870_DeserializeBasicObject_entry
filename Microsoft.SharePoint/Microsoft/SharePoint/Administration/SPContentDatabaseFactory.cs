using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000842 RID: 2114
	internal class SPContentDatabaseFactory : SPDatabaseFactory
	{
		// Token: 0x060056E9 RID: 22249 RVA: 0x0029FC2D File Offset: 0x0029DE2D
		public SPContentDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
			: base(roles, databaseUserName, databasePassword)
		{
		}

		// Token: 0x060056EA RID: 22250 RVA: 0x0029FC44 File Offset: 0x0029DE44
		internal void Create(bool isPrebaked)
		{
			if (isPrebaked)
			{
				foreach (string text in base.DatabaseRoles)
				{
					base.RestorePrebakedDatabase(text);
					List<AnswerFileDBAndPrebakedDBPair> answerFileAndPrebakedDatabasePair = base.getAnswerFileAndPrebakedDatabasePair(text);
					if (answerFileAndPrebakedDatabasePair.Count == 0)
					{
						throw new SPException("No AnswerFile db and prebaked db pair found for Role" + text);
					}
					foreach (AnswerFileDBAndPrebakedDBPair answerFileDBAndPrebakedDBPair in answerFileAndPrebakedDatabasePair)
					{
						ULS.SendTraceTag(5890126U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Attaching prebaked database {0} in server {1} for role {2}", new object[] { answerFileDBAndPrebakedDBPair.AnswerFileDBName, answerFileDBAndPrebakedDBPair.ServerName, text });
						SPContentDatabase spcontentDatabase = this.app.ContentDatabases.Add(answerFileDBAndPrebakedDBPair.ServerName, answerFileDBAndPrebakedDBPair.AnswerFileDBName, this.m_databaseUserName, this.m_databasePassword, 5000, 100000, 0, false, Guid.Empty, 0);
						spcontentDatabase.SearchServiceInstance = this.searchServiceInstance;
						this.contentDatabases.Add(spcontentDatabase);
						ULS.SendTraceTag(5890127U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Database : {0} successfully attached", new object[] { answerFileDBAndPrebakedDBPair.AnswerFileDBName });
						if (base.TargetEnv.Equals("DEVBOX", StringComparison.InvariantCultureIgnoreCase))
						{
							base.UpdateGridTenantDB(answerFileDBAndPrebakedDBPair.PrebakedDBName, answerFileDBAndPrebakedDBPair.AnswerFileDBName, answerFileDBAndPrebakedDBPair.ServerName);
						}
					}
				}
			}
			else
			{
				int num = 0;
				if (this.app.UseLatestDatabaseSchema)
				{
					num |= 128;
				}
				ULS.SendTraceTag(5890128U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}, on {1}, for the web application.", new object[] { this.databaseName, this.databaseServer });
				SPContentDatabase spcontentDatabase2 = this.app.ContentDatabases.Add(this.databaseServer, this.databaseName, this.m_databaseUserName, this.m_databasePassword, 2000, 5000, 0, true, Guid.Empty, num);
				spcontentDatabase2.SearchServiceInstance = this.searchServiceInstance;
				spcontentDatabase2.Update();
				this.contentDatabases.Add(spcontentDatabase2);
			}
			ULS.SendTraceTag(5890129U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPContentDatabaseFactory.Create()");
		}

		// Token: 0x040034E6 RID: 13542
		internal SPWebApplication app;

		// Token: 0x040034E7 RID: 13543
		internal string databaseServer;

		// Token: 0x040034E8 RID: 13544
		internal string databaseName;

		// Token: 0x040034E9 RID: 13545
		internal SPSearchServiceInstance searchServiceInstance;

		// Token: 0x040034EA RID: 13546
		internal List<SPContentDatabase> contentDatabases = new List<SPContentDatabase>();
	}
}
