using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.189.0")]
internal class ManagedPropertiesNotQueryable : SearchAdminDatabaseAction
{
	public override string Description => "Remove Queryable from the managed property 'ManagedProperties'.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457673u, string.Format(CultureInfo.InvariantCulture, "Remove Queryable from the managed property 'ManagedProperties' in database {0}.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ManagedProperties");
	}
}
