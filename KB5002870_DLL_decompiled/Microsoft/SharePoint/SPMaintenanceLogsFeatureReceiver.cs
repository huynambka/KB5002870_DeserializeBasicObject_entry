using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPMaintenanceLogsFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		base.FeatureActivated(properties);
		ULS.SendTraceTag(1454548u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: begin");
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		using SPSite sPSite = new SPSite(sPWeb.Site.ID, SPUserToken.SystemAccount);
		using (SPWeb sPWeb2 = sPSite.OpenWeb())
		{
			Guid definitionId = properties.Feature.DefinitionId;
			SPList sPList = null;
			foreach (SPList list in sPWeb2.Lists)
			{
				if (list.TemplateFeatureId == definitionId)
				{
					sPList = list;
					break;
				}
			}
			sPList.BreakRoleInheritance(copyRoleAssignments: false, clearSubscopes: true);
		}
		ULS.SendTraceTag(1454549u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		base.FeatureDeactivating(properties);
		ULS.SendTraceTag(2146382u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureDeactivating: begin");
		if (!(properties.Feature.Parent is SPWeb sPWeb))
		{
			throw new SPException(SPResource.GetString("FeatureIsNotWebScope"));
		}
		using SPSite sPSite = new SPSite(sPWeb.Site.ID, SPUserToken.SystemAccount);
		using (SPWeb sPWeb2 = sPSite.OpenWeb())
		{
			Guid definitionId = properties.Feature.DefinitionId;
			SPList sPList = null;
			foreach (SPList list in sPWeb2.Lists)
			{
				if (list.TemplateFeatureId == definitionId)
				{
					sPList = list;
					break;
				}
			}
			if (sPList != null)
			{
				sPList.AllowDeletion = true;
				sPList.Update();
				sPList.Delete();
			}
		}
		ULS.SendTraceTag(2146383u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPMaintenanceLogReceiver.FeatureActivated: end");
	}
}
