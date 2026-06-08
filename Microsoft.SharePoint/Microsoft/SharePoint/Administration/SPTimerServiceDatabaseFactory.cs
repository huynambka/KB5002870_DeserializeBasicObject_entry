using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000847 RID: 2119
	internal class SPTimerServiceDatabaseFactory : SPDatabaseFactory
	{
		// Token: 0x060056F2 RID: 22258 RVA: 0x002A04E0 File Offset: 0x0029E6E0
		public SPTimerServiceDatabaseFactory(string[] roles, string databaseUserName, string databasePassword)
			: base(roles, databaseUserName, databasePassword)
		{
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x002A04EC File Offset: 0x0029E6EC
		internal SPTimerServiceDatabase Create()
		{
			ULS.SendTraceTag(25002850U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
			this.database = SPTimerServiceDatabase.Create(SPDatabaseParameters.CreateParameters(this.databaseParameters.InitialCatalog, this.databaseParameters.DataSource, this.databaseParameters.UserID, SPSecureString.FromString(this.databaseParameters.Password), this.databaseParameters.FailoverPartner, SPDatabaseParameterOptions.None));
			ULS.SendTraceTag(25002851U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Created the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
			this.database.Provision();
			ULS.SendTraceTag(25002880U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioned the database, {0}", new object[] { this.databaseParameters.InitialCatalog });
			ULS.SendTraceTag(25002881U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting SPTimerServiceDatabaseFactory.Create() ");
			return this.database;
		}

		// Token: 0x040034F3 RID: 13555
		private SPTimerServiceDatabase database;

		// Token: 0x040034F4 RID: 13556
		internal SqlConnectionStringBuilder databaseParameters;
	}
}
