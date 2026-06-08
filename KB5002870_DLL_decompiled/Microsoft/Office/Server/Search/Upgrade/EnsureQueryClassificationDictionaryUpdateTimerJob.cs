using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal sealed class EnsureQueryClassificationDictionaryUpdateTimerJob : SearchServiceApplicationAction
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(2474272u, "Registering QueryClassificationDictionaryUpdate Timer JobDefinition for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		QueryClassificationDictionaryUpdateTimerJobDefinition.EnsureJob(searchApplication);
	}
}
