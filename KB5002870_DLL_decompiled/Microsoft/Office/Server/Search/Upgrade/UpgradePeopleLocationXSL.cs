using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.112.0")]
internal class UpgradePeopleLocationXSL : SearchAdminDatabaseAction
{
	public override string Description => "Updates the full and top answer people location XSL used in 14.5 mode.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455750u, string.Format(CultureInfo.InvariantCulture, "Updates the people location xsl in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdatePeopleLocationXSL);
	}
}
