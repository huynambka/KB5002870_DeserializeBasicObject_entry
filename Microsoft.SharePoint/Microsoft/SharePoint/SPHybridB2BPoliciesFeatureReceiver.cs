using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020012AA RID: 4778
	internal sealed class SPHybridB2BPoliciesFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x0600BD1B RID: 48411 RVA: 0x004C923C File Offset: 0x004C743C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			if (properties == null || properties.Feature == null)
			{
				ULS.SendTraceTag(6939680U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid properties.");
				return;
			}
			SPSite spsite = properties.Feature.Parent as SPSite;
			if (spsite == null)
			{
				ULS.SendTraceTag(6939681U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid site.");
				return;
			}
			if (spsite.RootWeb == null)
			{
				ULS.SendTraceTag(6939682U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid web.");
				return;
			}
			if (spsite.RootWeb.WebTemplateId != 10043)
			{
				ULS.SendTraceTag(6939683U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "This feature is intended for fundamental sites only.");
				throw new InvalidOperationException("This feature can only be activated on fundamental sites.");
			}
			ULS.SendTraceTag(6939712U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Start");
			try
			{
				SPHybridB2BPoliciesFeatureReceiver.CreateHybridB2BPoliciesList(spsite);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6939713U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, string.Format("SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Creating B2B policies list failed. {0}.", ex));
			}
			ULS.SendTraceTag(6939714U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: End");
		}

		// Token: 0x0600BD1C RID: 48412 RVA: 0x004C934C File Offset: 0x004C754C
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			ULS.SendTraceTag(6939715U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Start");
			if (properties == null || properties.Feature == null)
			{
				ULS.SendTraceTag(6939716U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid properties.");
				return;
			}
			SPSite spsite = properties.Feature.Parent as SPSite;
			if (spsite == null)
			{
				ULS.SendTraceTag(6939717U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid site.");
				return;
			}
			if (spsite.RootWeb == null)
			{
				ULS.SendTraceTag(6939718U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid web.");
				return;
			}
			SPList splist = spsite.RootWeb.Lists.TryGetList("Hybrid B2B Policies");
			if (splist == null)
			{
				ULS.SendTraceTag(6939719U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: list does not exist.");
			}
			else
			{
				ULS.SendTraceTag(6939720U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPHybridB2BPoliciesFeatureReceiver: Deleting Hybrid B2B Policies list.");
				try
				{
					splist.Delete();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6939721U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Failed to delete Hybrid B2B Policies list. Please retry by running disable-spfeature \"SPHybridB2BPolicies\" -Url {0}. Exception: {1}", new object[]
					{
						spsite.RootWeb.Url,
						ex.ToString()
					});
					throw;
				}
			}
			ULS.SendTraceTag(6939722U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: End");
		}

		// Token: 0x0600BD1D RID: 48413 RVA: 0x004C9488 File Offset: 0x004C7688
		private static void CreateHybridB2BPoliciesList(SPSite site)
		{
			SPListCollection lists = site.RootWeb.Lists;
			SPList splist = lists.TryGetList("Hybrid B2B Policies");
			if (splist == null)
			{
				Guid guid = lists.Add("Hybrid B2B Policies", "Sharepoint list for hybrid B2B policies", SPListTemplateType.GenericList);
				splist = lists[guid];
				splist.Hidden = true;
			}
			else
			{
				ULS.SendTraceTag(6939723U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPHybridB2BPoliciesFeatureReceiver: List to be created already exists. Ensuring correct list schema.");
			}
			SPHybridB2BPoliciesFeatureReceiver.EnsureField(splist.Fields, B2BPoliciesListFieldDisplayNames.PolicyId, SPFieldType.Guid, true);
			SPHybridB2BPoliciesFeatureReceiver.EnsureField(splist.Fields, B2BPoliciesListFieldDisplayNames.PolicyDetail, SPFieldType.Note, true);
			SPHybridB2BPoliciesFeatureReceiver.EnsureField(splist.Fields, B2BPoliciesListFieldDisplayNames.PolicyDisplayName, SPFieldType.Text, true);
			SPHybridB2BPoliciesFeatureReceiver.EnsureIndexedColumn(splist, "PolicyId");
			splist.Update();
		}

		// Token: 0x0600BD1E RID: 48414 RVA: 0x004C9538 File Offset: 0x004C7738
		private static bool EnsureField(SPFieldCollection fields, string name, SPFieldType type, bool required)
		{
			bool flag = false;
			if (fields.GetFieldByDisplayName(name, false) == null)
			{
				ULS.SendTraceTag(6939724U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.EnsureField: Adding field '{0}' of type '{1}' and required '{2}'.", new object[]
				{
					name,
					type,
					required.ToString(CultureInfo.InvariantCulture)
				});
				fields.Add(name, type, required);
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600BD1F RID: 48415 RVA: 0x004C959C File Offset: 0x004C779C
		private static bool EnsureIndexedColumn(SPList list, string fieldName)
		{
			bool flag = false;
			SPField spfield = list.Fields[fieldName];
			if (!spfield.Indexed)
			{
				spfield.Indexed = true;
				spfield.Update();
				flag = true;
			}
			return flag;
		}
	}
}
