using System;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000844 RID: 2116
	internal class SPSiteMapDatabaseFactory : SPDatabaseFactory
	{
		// Token: 0x060056ED RID: 22253 RVA: 0x002A0089 File Offset: 0x0029E289
		public SPSiteMapDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
			: base(roles, databaseUserName, databasePassword)
		{
		}

		// Token: 0x060056EE RID: 22254 RVA: 0x002A0094 File Offset: 0x0029E294
		internal SPSiteMapDatabase Create(bool isPrebaked)
		{
			if (isPrebaked)
			{
				foreach (string text in base.DatabaseRoles)
				{
					this.m_answerFileDatabaseNameList = base.GetAnswerFileInformation(text);
					ULS.SendTraceTag(5890135U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Prebaked database, {0}", new object[] { this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName });
					this.databaseParameters.InitialCatalog = this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName;
					this.databaseParameters.DataSource = this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().ServerName;
					this.database = SPSiteMapDatabase.Create(SPDatabaseParameters.CreateParameters(this.databaseParameters.InitialCatalog, this.databaseParameters.DataSource, this.databaseParameters.UserID, SPSecureString.FromString(this.databaseParameters.Password), this.databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
					ULS.SendTraceTag(5890136U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the Prebaked database, {0}", new object[] { this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName });
					this.database.Status = SPObjectStatus.Provisioning;
					this.database.Update();
					base.RestorePrebakedDatabase(text);
					this.database.GrantOwnerAccessToDatabaseAccount();
					ULS.SendTraceTag(5890137U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the Prebaked database, {0}", new object[] { this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName });
					try
					{
						this.database.CreateContentSafeStoredProcedureRole();
						this.database.EnsureTimerServiceAccess();
						this.database.EnsureApplicationPoolAccess();
					}
					catch (SqlException ex)
					{
						if (ex.Number != 3906)
						{
							throw;
						}
						ULS.SendTraceTag(5890138U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Ensure SQL roles on objects of SiteMap database '{0}' failed.", new object[] { this.database.Name });
					}
					this.database.Status = SPObjectStatus.Online;
					this.database.Update();
				}
			}
			else
			{
				ULS.SendTraceTag(5890139U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
				this.database = SPSiteMapDatabase.Create(SPDatabaseParameters.CreateParameters(this.databaseParameters.InitialCatalog, this.databaseParameters.DataSource, this.databaseParameters.UserID, SPSecureString.FromString(this.databaseParameters.Password), this.databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
				ULS.SendTraceTag(5890140U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
				this.database.Provision();
				ULS.SendTraceTag(5890141U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
			}
			ULS.SendTraceTag(5890142U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSiteMapDatabaseFactory.Create() ");
			return this.database;
		}

		// Token: 0x040034EE RID: 13550
		private SPSiteMapDatabase database;

		// Token: 0x040034EF RID: 13551
		internal SqlConnectionStringBuilder databaseParameters;
	}
}
