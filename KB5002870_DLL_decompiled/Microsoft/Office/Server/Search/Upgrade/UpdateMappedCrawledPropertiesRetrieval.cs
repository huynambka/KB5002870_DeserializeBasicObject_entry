using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.14.0")]
internal class UpdateMappedCrawledPropertiesRetrieval : SearchSettingsDatabaseAction
{
	public override string Description => "Update stored procedure for retrieving mapped crawled properties used by search schema admin.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(7702545u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
