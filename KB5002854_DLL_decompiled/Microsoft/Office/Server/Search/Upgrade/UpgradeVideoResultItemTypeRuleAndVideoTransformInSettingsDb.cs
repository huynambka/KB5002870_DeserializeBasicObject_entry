using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class UpgradeVideoResultItemTypeRuleAndVideoTransformInSettingsDb : SearchSettingsDatabaseAction
{
	public override string Description => "Updates the OOTB video result item type to include CloudVideo contentTypeId, and update video query transform to include CloudVideo as a pre-defined query";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6842064u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoItemResultTypeRule);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoQueryTransformTemplateToLatest);
	}
}
