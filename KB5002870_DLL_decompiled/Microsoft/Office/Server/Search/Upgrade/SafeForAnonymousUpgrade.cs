using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.217.0")]
internal class SafeForAnonymousUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade for SafeForAnonymous function";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2484323u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.AddSafeForAnonymousToMSSManagedProperties);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertiesWithSafeForAnonymous();
	}
}
