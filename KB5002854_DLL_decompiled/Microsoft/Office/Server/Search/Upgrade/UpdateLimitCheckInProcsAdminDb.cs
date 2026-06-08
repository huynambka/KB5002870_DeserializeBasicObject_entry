using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.65.0")]
internal class UpdateLimitCheckInProcsAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Update lmit checks from tenant to siteCollection.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8255455u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
