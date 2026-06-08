using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint;

internal sealed class WacDeprecatedFeatureReceiver : SPFeatureReceiver
{
	private const string OfficeServerWebCompanionsSiteFeatureId = "0c504a5c-bcea-4376-b05e-cbca5ced7b4f";

	private const string WordServerViewingSiteFeatureId = "1663ee19-e6ab-4d47-be1b-adeb27cfd9d2";

	private const string OnenoteServerViewingSiteFeatureId = "3d433d02-cf49-4975-81b4-aede31e16edf";

	private const string ExcelServerEditFeatureId = "b3da33d0-5e51-4694-99ce-705a3ac80dc5";

	private SPLog m_log;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		if (properties.Feature.Parent is SPSite sPSite)
		{
			if (upgradeActionName.Equals("V2VUpgrade"))
			{
				Log.InfoTag(2459532u, string.Concat("Begin DoV2VUpgrade() for feature [FeatureId=", properties.Feature.DefinitionId, ", SPSite Url=", sPSite.ServerRelativeUrl, "]"));
				DoV2VUpgrade(sPSite);
				Log.InfoTag(2459533u, "End DoV2VUpgrade()");
			}
			else
			{
				Log.WarningTag(2459534u, "Try upgrading wcserver features but action is not V2VUpgrade.");
			}
		}
		else
		{
			Log.WarningTag(2459535u, "SPSite is null so not upgrading wcserver features.");
		}
	}

	private void DoV2VUpgrade(SPSite site)
	{
		if (site == null)
		{
			Log.ErrorTag(2459536u, "Wcserver feature upgrading: site should not be null.");
			return;
		}
		SPFeature feature = site.Features.GetFeature(new Guid("0c504a5c-bcea-4376-b05e-cbca5ced7b4f"));
		if (feature != null)
		{
			SPFeature feature2 = site.Features.GetFeature(new Guid("1663ee19-e6ab-4d47-be1b-adeb27cfd9d2"));
			if (feature2 != null)
			{
				Log.DebugTag(2459537u, "Deactivate help collection WDWAEndUser.");
				site.DeactivateHelpCollection("WDWAEndUser");
				Log.DebugTag(2459538u, "Deactivate and remove feature WordServerViewing {0}.", "1663ee19-e6ab-4d47-be1b-adeb27cfd9d2");
				feature2.Deactivate(site, null, fForce: true);
			}
			SPFeature feature3 = site.Features.GetFeature(new Guid("3d433d02-cf49-4975-81b4-aede31e16edf"));
			if (feature3 != null)
			{
				Log.DebugTag(2459539u, "Deactivate help collection ONWAEndUser.");
				site.DeactivateHelpCollection("ONWAEndUser");
				Log.DebugTag(2459540u, "Deactivate and remove feature OnenoteServerViewing {0}.", "3d433d02-cf49-4975-81b4-aede31e16edf");
				feature3.Deactivate(site, null, fForce: true);
			}
			SPFeature feature4 = site.Features.GetFeature(new Guid("b3da33d0-5e51-4694-99ce-705a3ac80dc5"));
			if (feature4 != null)
			{
				Log.DebugTag(2459541u, "Deactivate help collection XLWAEndUser.");
				site.DeactivateHelpCollection("XLWAEndUser");
				Log.DebugTag(2459542u, "Deactivate and remove feature ExcelServerEdit {0}.", "b3da33d0-5e51-4694-99ce-705a3ac80dc5");
				feature4.Deactivate(site, null, fForce: true);
			}
			Log.DebugTag(2459543u, "Deactivate help collection PPWAEndUser.");
			site.DeactivateHelpCollection("PPWAEndUser");
			Log.DebugTag(2459544u, "Deactivate and remove feature OfficeServerWebCompanions {0}.", "0c504a5c-bcea-4376-b05e-cbca5ced7b4f");
			feature.Deactivate(site, null, fForce: true);
		}
		else
		{
			Log.DebugTag(2459545u, "OfficeServerWebCompanions feature does not exist. Wcserver features must have been removed.");
		}
	}
}
