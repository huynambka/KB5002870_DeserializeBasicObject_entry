using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPHybridB2BPoliciesFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(6939680u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid properties.");
			return;
		}
		if (!(properties.Feature.Parent is SPSite sPSite))
		{
			ULS.SendTraceTag(6939681u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid site.");
			return;
		}
		if (sPSite.RootWeb == null)
		{
			ULS.SendTraceTag(6939682u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Invalid web.");
			return;
		}
		if (sPSite.RootWeb.WebTemplateId != 10043)
		{
			ULS.SendTraceTag(6939683u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "This feature is intended for fundamental sites only.");
			throw new InvalidOperationException("This feature can only be activated on fundamental sites.");
		}
		ULS.SendTraceTag(6939712u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Start");
		try
		{
			CreateHybridB2BPoliciesList(sPSite);
		}
		catch (Exception arg)
		{
			ULS.SendTraceTag(6939713u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, $"SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: Creating B2B policies list failed. {arg}.");
		}
		ULS.SendTraceTag(6939714u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureActivated: End");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(6939715u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Start");
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(6939716u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid properties.");
			return;
		}
		if (!(properties.Feature.Parent is SPSite sPSite))
		{
			ULS.SendTraceTag(6939717u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid site.");
			return;
		}
		if (sPSite.RootWeb == null)
		{
			ULS.SendTraceTag(6939718u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: Invalid web.");
			return;
		}
		SPList sPList = sPSite.RootWeb.Lists.TryGetList("Hybrid B2B Policies");
		if (sPList == null)
		{
			ULS.SendTraceTag(6939719u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: list does not exist.");
		}
		else
		{
			ULS.SendTraceTag(6939720u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPHybridB2BPoliciesFeatureReceiver: Deleting Hybrid B2B Policies list.");
			try
			{
				sPList.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6939721u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "Failed to delete Hybrid B2B Policies list. Please retry by running disable-spfeature \"SPHybridB2BPolicies\" -Url {0}. Exception: {1}", sPSite.RootWeb.Url, ex.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(6939722u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SPHybridB2BPoliciesFeatureReceiver.FeatureDeactivating: End");
	}

	private static void CreateHybridB2BPoliciesList(SPSite site)
	{
		SPListCollection lists = site.RootWeb.Lists;
		SPList sPList = lists.TryGetList("Hybrid B2B Policies");
		if (sPList == null)
		{
			Guid uniqueID = lists.Add("Hybrid B2B Policies", "Sharepoint list for hybrid B2B policies", SPListTemplateType.GenericList);
			sPList = lists[uniqueID];
			sPList.Hidden = true;
		}
		else
		{
			ULS.SendTraceTag(6939723u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "SPHybridB2BPoliciesFeatureReceiver: List to be created already exists. Ensuring correct list schema.");
		}
		EnsureField(sPList.Fields, B2BPoliciesListFieldDisplayNames.PolicyId, SPFieldType.Guid, required: true);
		EnsureField(sPList.Fields, B2BPoliciesListFieldDisplayNames.PolicyDetail, SPFieldType.Note, required: true);
		EnsureField(sPList.Fields, B2BPoliciesListFieldDisplayNames.PolicyDisplayName, SPFieldType.Text, required: true);
		EnsureIndexedColumn(sPList, "PolicyId");
		sPList.Update();
	}

	private static bool EnsureField(SPFieldCollection fields, string name, SPFieldType type, bool required)
	{
		bool result = false;
		SPField fieldByDisplayName = fields.GetFieldByDisplayName(name, bThrowException: false);
		if (fieldByDisplayName == null)
		{
			ULS.SendTraceTag(6939724u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "SPRecentlySharedItemsManager.EnsureField: Adding field '{0}' of type '{1}' and required '{2}'.", name, type, required.ToString(CultureInfo.InvariantCulture));
			fields.Add(name, type, required);
			result = true;
		}
		return result;
	}

	private static bool EnsureIndexedColumn(SPList list, string fieldName)
	{
		bool result = false;
		SPField sPField = list.Fields[fieldName];
		if (!sPField.Indexed)
		{
			sPField.Indexed = true;
			sPField.Update();
			result = true;
		}
		return result;
	}
}
