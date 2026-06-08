using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.18.0")]
internal class ProvisionInvariantPeopleScope : SearchSettingsDatabaseAction
{
	public override string Description => "Provsion invariant version of the people scope.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8198175u, string.Format(CultureInfo.InvariantCulture, "ProvisionInvariantPeopleScope in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.ProvsionInvariantPeopleScope(((SPDatabaseAction)this).SqlSession);
	}
}
