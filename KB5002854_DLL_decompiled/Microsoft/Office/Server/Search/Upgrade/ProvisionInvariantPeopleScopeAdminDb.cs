using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.63.0")]
internal class ProvisionInvariantPeopleScopeAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Provsion invariant version of the people scope.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8198174u, string.Format(CultureInfo.InvariantCulture, "ProvisionInvariantPeopleScope in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.ProvsionInvariantPeopleScope(((SPDatabaseAction)this).SqlSession);
	}
}
