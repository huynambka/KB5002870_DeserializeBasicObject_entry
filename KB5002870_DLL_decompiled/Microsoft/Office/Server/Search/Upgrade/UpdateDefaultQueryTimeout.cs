using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.6.0")]
internal sealed class UpdateDefaultQueryTimeout : SearchServiceApplicationAction
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(2474275u, "Updating default query timeout to 15000 ms for search service application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		searchApplication.DefaultQueryTimeout = 15000;
		((SPPersistedObject)searchApplication).Update();
	}
}
