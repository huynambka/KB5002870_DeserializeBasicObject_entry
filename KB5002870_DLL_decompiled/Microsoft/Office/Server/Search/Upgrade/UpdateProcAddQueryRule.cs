using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.17.0")]
internal class UpdateProcAddQueryRule : SearchSettingsDatabaseAction
{
	public override string Description => "Update stored procedure for proc for adding a new query rule.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8008192u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
