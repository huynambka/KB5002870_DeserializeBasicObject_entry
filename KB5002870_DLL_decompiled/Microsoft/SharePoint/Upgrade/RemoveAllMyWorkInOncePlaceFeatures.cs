using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class RemoveAllMyWorkInOncePlaceFeatures : SPWebWssAction
{
	public override string Description => "SPWeb upgrade action to remove the All My Work In Once Place feature. Removes SPFeatures.";

	public override void Upgrade()
	{
		if (Web == null)
		{
			throw new SPUpgradeException("Web is null.");
		}
		base.Log.DebugTag(17102240u, "Starting RemoveAllMyWorkInOncePlace upgrade action. [WebId={0}]", Web.ID);
		RemoveSPFeatures();
		base.Log.DebugTag(17102241u, "Finished RemoveAllMyWorkInOncePlace Upgrade. [WebId={0}]", Web.ID);
	}

	private void RemoveSPFeatures()
	{
		try
		{
			base.Log.DebugTag(17102242u, "Start removing AWIOP web-level features. [WebId={0}]", Web.ID);
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			dictionary.Add(Guid.Parse("89D1184C-8191-4303-A430-7A24291531C9"), "MyTasksDashboardFeatureId");
			dictionary.Add(Guid.Parse("7CD95467-1777-4b6b-903E-89E253EDC1F7"), "ExchangeSyncSiteSubscription");
			int num = 0;
			int count = Web.Features.Count;
			foreach (Guid key in dictionary.Keys)
			{
				base.Log.InfoTag(17102243u, "Attempting to get feature. [FeatureId={0}][Feature={1}]", key, dictionary[key]);
				SPFeature feature = Web.Features.GetFeature(key);
				if (feature != null)
				{
					base.Log.InfoTag(17102272u, "Feature found, removing. [FeatureId={0}][Feature={1}]", key, dictionary[key]);
					Web.Features.Remove(key);
					num++;
				}
			}
			int count2 = Web.Features.Count;
			base.Log.DebugTag(17102273u, "Finished removing AWIOP web-level features. [WebId={0}][RemovedCount={1}][BeforeCount={2}][AfterCount={3}]", Web.ID, num, count, count2);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(17102274u, "Failed removing AWIOP web-level features. [Exception={0}]", ex.ToString());
		}
	}
}
