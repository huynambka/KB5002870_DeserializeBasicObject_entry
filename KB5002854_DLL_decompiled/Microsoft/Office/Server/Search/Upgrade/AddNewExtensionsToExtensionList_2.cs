using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.205.0")]
internal class AddNewExtensionsToExtensionList_2 : SearchAdminDatabaseAction
{
	public override string Description => "AddNewExtensionsToExtensionList_2";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2470668u, string.Format(CultureInfo.InvariantCulture, "Update AddNewExtensionsToExtensionList_2 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		string[] extensions = new string[1] { "xps" };
		SearchAdminUtils.AddNewExtensionsToExtensionList(((SPDatabaseAction)this).SqlSession, base.DatabaseSequence.SearchApplication.ApplicationName, extensions);
	}
}
