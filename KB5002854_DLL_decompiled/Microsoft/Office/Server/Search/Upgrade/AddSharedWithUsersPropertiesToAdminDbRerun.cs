using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.142.0")]
internal class AddSharedWithUsersPropertiesToAdminDbRerun : SearchAdminDatabaseAction
{
	private const string SharedWithUsersManagedProperty = "SharedWithUsersOWSUSER";

	private const string SharedWithUsersCrawledProperty = "ows_q_USER_SharedWithUsers";

	private readonly Guid propset = Guid.Parse("ED280121-B677-4E2A-8FBC-0D9E2325B0A2");

	public override string Description => "Rerun, add 'SharedWithUsers' properties to OOTB schema";

	public override void Upgrade()
	{
		bool flag;
		using (SqlDataReader sqlDataReader = ((SPDatabaseAction)this).SqlSession.ExecuteReader(new SqlCommand(SearchSettingsSqlScripts.UpgradeSharedWithUsersPropertySql)))
		{
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException("Failed to check for existence of property SharedWithUsersOWSUSER");
			}
			flag = !sqlDataReader.IsDBNull(0);
		}
		if (flag)
		{
			((SPAction)this).Log.DebugTag(24971081u, "Rerun, managed property '{0}' already existed in the global schema, updated MaxIndexedStringLength and PID, and marked it as OOTB.", new object[1] { "SharedWithUsersOWSUSER" });
			return;
		}
		((SPAction)this).Log.DebugTag(24971082u, "Rerun, managed property '{0}' does not exist in the global schema, installing new OOTB property.", new object[1] { "SharedWithUsersOWSUSER" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SharedWithUsersOWSUSER");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propset, "ows_q_USER_SharedWithUsers");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("SharedWithUsersOWSUSER");
	}
}
