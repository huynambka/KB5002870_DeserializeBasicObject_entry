using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.12.0")]
internal class UpdateSchemaStoredProcedures : SearchSettingsDatabaseAction
{
	public override string Description => "Update stored procedures used by search schema admin.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6931158u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
