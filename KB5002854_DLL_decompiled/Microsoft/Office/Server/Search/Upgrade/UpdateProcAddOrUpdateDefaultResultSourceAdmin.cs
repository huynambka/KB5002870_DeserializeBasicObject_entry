using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.149.0")]
internal class UpdateProcAddOrUpdateDefaultResultSourceAdmin : SearchAdminDatabaseAction
{
	public override string Description => "Update stored procedure for proc_MSS_AddOrUpdateDefaultResultSource .";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(25759837u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
	}
}
