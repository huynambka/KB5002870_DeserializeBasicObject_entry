using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal sealed class EnsureCustomDictionaryDeploymentTimerJob : SearchServiceApplicationAction
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(2474273u, "Registering Custom Dictionary Update Timer JobDefinition for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		CustomDictionaryDeploymentJobDefinition.EnsureJob(searchApplication);
	}
}
