using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.185.0")]
internal class MakeDocAclMetaNoWordBreaker : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema, removing the tokenizing of the docaclmeta managed property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457669u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema, removing the tokenizing of the docaclmeta managed property in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("docaclmeta");
	}
}
