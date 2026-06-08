using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.146.0")]
internal class AddSharedDocumentLink : SearchAdminDatabaseAction
{
	private const string DocumentLinkManagedProperty = "DocumentLink";

	private const string DocumentLinkCrawledProperty = "ows_DocumentLink";

	private readonly string[] property = new string[2] { "DocumentLink", "ows_DocumentLink" };

	private readonly Guid propset = Guid.Parse("00130329-0000-0130-C000-000000131346");

	public override string Description => "Rerun, add 'DocumentLink' properties to OOTB schema";

	public override void Upgrade()
	{
		bool flag;
		using (SqlDataReader sqlDataReader = ((SPDatabaseAction)this).SqlSession.ExecuteReader(new SqlCommand(SearchAdminSqlScripts.UpgradeDocumentLinkSql)))
		{
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException("Failed to check for existence of property DocumentLink");
			}
			flag = !sqlDataReader.IsDBNull(0);
		}
		if (flag)
		{
			((SPAction)this).Log.DebugTag(25182918u, "Managed property '{0}' already existed in the global schema, updated MaxIndexedStringLength and PID, and marked it as OOTB.", new object[1] { "DocumentLink" });
			return;
		}
		((SPAction)this).Log.DebugTag(25182919u, "Managed property '{0}' does not exist in the global schema, installing new OOTB property.", new object[1] { "DocumentLink" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocumentLink");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propset, "ows_DocumentLink");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DocumentLink");
	}
}
