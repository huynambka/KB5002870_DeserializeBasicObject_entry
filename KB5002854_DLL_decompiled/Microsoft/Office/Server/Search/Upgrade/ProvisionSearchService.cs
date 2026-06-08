using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("13.0.1.0")]
internal class ProvisionSearchService : ServerAction
{
	public override string Description => "Provision Microsoft Search Server.";

	public override void Upgrade()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((SPAction)this).Log.DebugTag(2474304u, "Started ProvisionSearchService.Upgrade");
			SearchServiceInstance searchServiceInstance = base.SearchServiceInstance;
			if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
			{
				((SPAction)this).Log.DebugTag(2474305u, "No SearchServiceInstance on this server. ProvisionSearchService action is skipped.");
				return;
			}
			((SPAction)this).Log.DebugTag(2474306u, string.Format(CultureInfo.InvariantCulture, "searchServiceInstance.Status='{0}'", new object[1] { ((SPPersistedObject)searchServiceInstance).Status }));
			if ((int)((SPPersistedObject)searchServiceInstance).Status != 0)
			{
				((SPAction)this).Log.DebugTag(2474307u, "SearchServiceInstance is not Online. ProvisionSearchService action is skipped.");
				return;
			}
			((SPAction)this).Log.DebugTag(2474308u, "(Re)Provisioning Microsoft Search Server.");
			((SPPersistedObject)searchServiceInstance).Provision();
			((SPAction)this).Log.DebugTag(2474309u, "Successfully provisioned Microsoft Search Server.");
		}
		finally
		{
			((SPAction)this).Log.DebugTag(2474310u, "Finished ProvisionSearchService.Upgrade");
		}
	}
}
