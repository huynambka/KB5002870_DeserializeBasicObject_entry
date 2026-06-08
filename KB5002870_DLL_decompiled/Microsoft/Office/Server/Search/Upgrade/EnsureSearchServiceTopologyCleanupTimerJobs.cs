using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal sealed class EnsureSearchServiceTopologyCleanupTimerJobs : EnsureSearchDatabaseActionBase
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(21501762u, "Registering Topology Cleanup Job Definition for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		TopologyCleanupJobDefinition.EnsureJob(searchApplication);
	}
}
