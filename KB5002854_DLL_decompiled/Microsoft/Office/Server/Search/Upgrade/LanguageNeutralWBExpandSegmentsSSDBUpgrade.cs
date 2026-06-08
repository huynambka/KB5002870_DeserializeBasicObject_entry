using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.60.0")]
internal class LanguageNeutralWBExpandSegmentsSSDBUpgrade : SearchSettingsDatabaseAction
{
	public override string Description => "Upgrade for LanguageNeutralWordBreaker and ExpandSegments";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(19960351u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.AddLanguageNeutralWordBreakerToMSSManagedProperties);
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.AddExpandSegmentsToMSSManagedProperties);
	}
}
