using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.95.0")]
internal class AddCustomClaimMappingFeatureControlsForHybrid : SearchSettingsDatabaseAction
{
	public override string Description => "Add feature enable flags and custom claim mapping rules for hybrid ACL mapping.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(33679444u, string.Format(CultureInfo.InvariantCulture, "Add feature enable flags and custom claim mapping rules for hybrid ACL mapping in search settings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddHybridClaimMappingRulesAndFeatures);
	}
}
