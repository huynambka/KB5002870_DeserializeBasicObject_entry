using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class UpdateQueryBoxClientTypes : SearchAdminDatabaseAction
{
	public override string Description => "Update ids of OOB client types QueryBoxSkyDrive and QueryBoxSearchLandingPage";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4321413u, string.Format(CultureInfo.InvariantCulture, "Update ids of OOB client types QueryBoxSkyDrive and QueryBoxSearchLandingPage on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateQueryBoxClientTypes());
	}
}
