using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8A RID: 2954
	internal class DisableOrganizationsClaimHierarchyProviderHandler : SPUnattendFarmJoinHandler
	{
		// Token: 0x1700247A RID: 9338
		// (get) Token: 0x06007D5E RID: 32094 RVA: 0x003957A0 File Offset: 0x003939A0
		public override string ExpectKey
		{
			get
			{
				return "DisableOrganizationsClaimHierarchyProvider";
			}
		}

		// Token: 0x1700247B RID: 9339
		// (get) Token: 0x06007D5F RID: 32095 RVA: 0x003957A7 File Offset: 0x003939A7
		public override string ExpectValue
		{
			get
			{
				return "true";
			}
		}

		// Token: 0x06007D60 RID: 32096 RVA: 0x003957B0 File Offset: 0x003939B0
		protected override void SPFarm_Joined(object sender, SPFarmJoinEventArgs e)
		{
			using (new SPMonitoredScope("Disabling OrganizationsClaimHierarchyProvider Feature"))
			{
				ULS.SendTraceTag(4778144U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Disabling OrganizationsClaimHierarchyProvider feature.");
				SPFeature spfeature = null;
				try
				{
					SPFeatureCollection features = SPWebService.ContentService.Features;
					if (features == null)
					{
						ULS.SendTraceTag(4778145U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "No feature is found in the farm.");
					}
					else
					{
						foreach (SPFeature spfeature2 in ((IEnumerable<SPFeature>)features))
						{
							if (string.Compare(spfeature2.DisplayName, "OrganizationsClaimHierarchyProvider", StringComparison.Ordinal) == 0)
							{
								spfeature = spfeature2;
								break;
							}
						}
						if (spfeature == null)
						{
							ULS.SendTraceTag(4778146U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Couldn't get hierarchy provider feature by name.");
							Guid guid = Guid.Parse("9B0293A7-8942-46b0-8B78-49D29A9EDD53");
							foreach (SPFeature spfeature3 in ((IEnumerable<SPFeature>)features))
							{
								if (spfeature3.DefinitionId == guid)
								{
									spfeature = spfeature3;
									break;
								}
							}
						}
						if (spfeature == null)
						{
							ULS.SendTraceTag(4778147U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Couldn't get hierarchy provider feature by guid.");
						}
						else
						{
							SPFeature.ActivateDeactivateFeatureAtFarm(false, false, spfeature.DefinitionId, null, true);
						}
					}
				}
				catch (InvalidOperationException ex)
				{
					string text = "Failed to disable the OrganizationsClaimHierarchyProvider feature.Exception: {0}";
					ULS.SendTraceTag(4778176U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text, new object[] { ex.ToString() });
				}
			}
		}
	}
}
