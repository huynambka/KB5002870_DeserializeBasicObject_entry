using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.94.0")]
internal class AddCustomClassificationStoredProceduresAdminDb : SearchAdminDatabaseAction
{
	public override string Description => "Add stored procedures used by custom classification.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18388569u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
