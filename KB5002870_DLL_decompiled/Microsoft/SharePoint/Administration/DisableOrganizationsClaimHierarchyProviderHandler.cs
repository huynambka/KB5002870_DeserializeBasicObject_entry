using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class DisableOrganizationsClaimHierarchyProviderHandler : SPUnattendFarmJoinHandler
{
	public override string ExpectKey => "DisableOrganizationsClaimHierarchyProvider";

	public override string ExpectValue => "true";

	protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
	{
		using (new SPMonitoredScope("Disabling OrganizationsClaimHierarchyProvider Feature"))
		{
			ULS.SendTraceTag(4778144u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Disabling OrganizationsClaimHierarchyProvider feature.");
			SPFeature sPFeature = null;
			try
			{
				SPFeatureCollection features = SPWebService.ContentService.Features;
				if (features == null)
				{
					ULS.SendTraceTag(4778145u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No feature is found in the farm.");
					return;
				}
				foreach (SPFeature item in (IEnumerable<SPFeature>)features)
				{
					if (string.Compare(item.DisplayName, "OrganizationsClaimHierarchyProvider", StringComparison.Ordinal) == 0)
					{
						sPFeature = item;
						break;
					}
				}
				if (sPFeature == null)
				{
					ULS.SendTraceTag(4778146u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Couldn't get hierarchy provider feature by name.");
					Guid guid = Guid.Parse("9B0293A7-8942-46b0-8B78-49D29A9EDD53");
					foreach (SPFeature item2 in (IEnumerable<SPFeature>)features)
					{
						if (item2.DefinitionId == guid)
						{
							sPFeature = item2;
							break;
						}
					}
				}
				if (sPFeature == null)
				{
					ULS.SendTraceTag(4778147u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Couldn't get hierarchy provider feature by guid.");
				}
				else
				{
					SPFeature.ActivateDeactivateFeatureAtFarm(fActivate: false, fEnsure: false, sPFeature.DefinitionId, null, fForce: true);
				}
			}
			catch (InvalidOperationException ex)
			{
				string output = "Failed to disable the OrganizationsClaimHierarchyProvider feature.Exception: {0}";
				ULS.SendTraceTag(4778176u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output, ex.ToString());
			}
		}
	}
}
