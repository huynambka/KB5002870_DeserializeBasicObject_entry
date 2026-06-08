using System;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000843 RID: 2115
	internal class SPSubscriptionSettingsDatabaseFactory : SPDatabaseFactory
	{
		// Token: 0x060056EB RID: 22251 RVA: 0x0029FE90 File Offset: 0x0029E090
		public SPSubscriptionSettingsDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
			: base(roles, databaseUserName, databasePassword)
		{
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x0029FE9C File Offset: 0x0029E09C
		internal SPSubscriptionSettingsDatabase Create(bool isPrebaked)
		{
			if (isPrebaked)
			{
				foreach (string text in base.DatabaseRoles)
				{
					this.m_answerFileDatabaseNameList = base.GetAnswerFileInformation(text);
					ULS.SendTraceTag(5890130U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the Prebaked database, {0}", new object[] { this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName });
					SPDatabaseParameters spdatabaseParameters = SPDatabaseParameters.CreateParameters(this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().DBName, this.m_answerFileDatabaseNameList.FirstOrDefault<SPDatabaseFactory.DBProperty>().ServerName, this.databaseParameters.Username, this.databaseParameters.Password, this.databaseParameters.FailoverPartner, this.databaseOptions);
					this.database = SPSubscriptionSettingsDatabase.Create(spdatabaseParameters, spdatabaseParameters.FailoverPartner);
					this.database.Update();
					ULS.SendTraceTag(5890131U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the Prebaked database, {0}", new object[] { spdatabaseParameters.Database });
					this.database.Status = SPObjectStatus.Provisioning;
					base.RestorePrebakedDatabase(text);
					this.database.EnsureTimerServiceAccess();
					this.database.EnsureApplicationPoolRole();
					this.database.Status = SPObjectStatus.Online;
					this.database.Update();
				}
			}
			else
			{
				ULS.SendTraceTag(5890132U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", new object[] { this.databaseParameters.Database });
				this.database = SPSubscriptionSettingsDatabase.Create(this.databaseParameters, this.databaseParameters.FailoverPartner);
				this.database.Update();
				ULS.SendTraceTag(5890133U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", new object[] { this.databaseParameters.Database });
			}
			ULS.SendTraceTag(5890134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPSubscriptionSettingsDatabaseFactory.Create()");
			return this.database;
		}

		// Token: 0x040034EB RID: 13547
		private SPSubscriptionSettingsDatabase database;

		// Token: 0x040034EC RID: 13548
		internal SPDatabaseParameters databaseParameters;

		// Token: 0x040034ED RID: 13549
		internal SPDatabaseParameterOptions databaseOptions;
	}
}
