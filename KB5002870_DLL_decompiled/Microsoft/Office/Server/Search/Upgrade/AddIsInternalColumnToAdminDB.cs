using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.109.0")]
internal class AddIsInternalColumnToAdminDB : SearchAdminDatabaseAction
{
	public override string Description => "Add new IsInternal column";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20235522u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.AddIsInternalColumn);
	}
}
