using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.75.0")]
internal class UpdateLimitCheckInProcsAdminDbNoNullCheck : SearchAdminDatabaseAction
{
	public override string Description => "Update limit checks from tenant to siteCollection, no null check.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8795801u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
