using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.6.0")]
internal sealed class CreateServiceApplicationDashboardShortcutsList : SearchServiceApplicationAction
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(2474271u, "Create shortcuts list if it doesn't exists for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		searchApplication.CreateLinkListForApplication();
	}
}
