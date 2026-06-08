using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal sealed class EnsureQueryClassificationDictionaryJobDefinition : EnsureSearchDatabaseActionBase
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(25437968u, "Registering QueryClassificationDictionaryJobDefinition for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		QueryClassificationDictionaryJobDefinition.EnsureJob(searchApplication);
	}
}
