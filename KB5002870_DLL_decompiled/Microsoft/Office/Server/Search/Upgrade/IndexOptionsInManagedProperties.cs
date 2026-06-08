using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.109.0")]
internal class IndexOptionsInManagedProperties : SearchAdminDatabaseAction
{
	public override string Description => "Add index option column to the table MSSManagedProperties, and set default values";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455747u, string.Format(CultureInfo.InvariantCulture, "Add index option column to the table MSSManagedProperties, and set default values on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddIndexOptionsInManagedProperties);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SetDefaultIndexOptionsInManagedProperties);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SpellingTerms");
	}
}
