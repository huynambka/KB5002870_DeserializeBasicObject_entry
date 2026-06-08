using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[ActionBaseType(typeof(FarmAction))]
[Guid("3A9FDACB-C088-420D-9670-043C1417F6F2")]
[Phase(0)]
[TargetSchemaVersion("14.0.2.0")]
[TargetUpgradableObject(typeof(SPFarm))]
internal class FarmSequence : SPPersistedObjectSequence
{
	internal SPFarm Farm => (SPFarm)((SPSequence)this).UpgradableObject;

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		if (((SPDelegate)this).Session.MajorVersionUpgrade)
		{
			SharedResourceProvider12Collection sharedResourceProvider12Collection = new SharedResourceProvider12Collection(Farm);
			foreach (SharedResourceProvider12 item in (SPPersistedObjectCollection<SharedResourceProvider12>)(object)sharedResourceProvider12Collection)
			{
				((SPSequence)this).HierarchyManager.AddNextLevelObject((object)Farm, (object)item);
			}
		}
		SessionStateService sessionStateService = SessionStateService.TryGetService(Farm);
		if ((SPPersistedObject)(object)sessionStateService != (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.InfoTag(2467680u, "Adding the SessionStateService to the hierarchy...");
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)Farm, (object)sessionStateService);
		}
		StateService stateService = StateService.TryGetService(Farm);
		if ((SPPersistedObject)(object)stateService != (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.InfoTag(2467681u, "Adding the StateService to the hierarchy...");
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)Farm, (object)stateService);
		}
	}
}
