using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.202.0")]
internal class UpgradeVideoResultItemTypeRule : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB video result item type with the proper managed property name to be used for stand-alone video files";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457686u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoItemResultTypeRule);
	}
}
