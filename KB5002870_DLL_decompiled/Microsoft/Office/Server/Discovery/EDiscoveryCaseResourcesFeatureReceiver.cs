using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Navigation;

namespace Microsoft.Office.Server.Discovery;

internal class EDiscoveryCaseResourcesFeatureReceiver : SPFeatureReceiver
{
	private const string EdiscoveryHelpUrl = "https://aka.ms/ediscoverycases";

	private const string CaseDeleteEventReceiverName = "CaseDeleteEventReceiver";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		if (!((properties != null) & (properties.Feature != null)))
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		try
		{
			if (val == null)
			{
				return;
			}
			if (Utility.GetSPGlobalIsSPO() && SPComplianceUtility.IsFlightEnabledForTenant(val.Site, ExpFeatureId.ShowEdiscoveryCaseDisableWarning) && SPComplianceUtility.IsFlightEnabledForTenant(val.Site, ExpFeatureId.DisableEdiscoveryCaseCreation))
			{
				throw new SPException(Utility.GetFormatedResxResourceString(val, "$Resources:dlccore,EDiscoveryCaseDisabledError;", "https://aka.ms/ediscoverycases"));
			}
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string fullName = executingAssembly.FullName;
			SPEventReceiverDefinition val2 = val.EventReceivers.Add();
			val2.Name = "CaseDeleteEventReceiver";
			val2.Type = (SPEventReceiverType)202;
			val2.Assembly = fullName;
			val2.Class = "Microsoft.Office.Server.Discovery.CaseDeleteEventReceiver";
			val2.Synchronization = (SPEventReceiverSynchronization)1;
			val2.Update();
			SPContentTypeId val3 = default(SPContentTypeId);
			((SPContentTypeId)(ref val3))._002Ector((string)val.Site.RootWeb.AllProperties["CaseCloseContentTypeId"]);
			SPContentType ct = val.AvailableContentTypes[val3];
			ProjectPolicyItemListUtility.AddProjectPolicyItem(ProjectPolicyItemListUtility.GetProjectPolicyItemList(val.Site), val, ct);
			SPNavigationNodeCollection quickLaunch = val.Navigation.QuickLaunch;
			if (quickLaunch != null)
			{
				for (int num = ((SPBaseCollection)quickLaunch).Count - 1; num >= 0; num--)
				{
					quickLaunch[num].Delete();
				}
				quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoverySourceGroupsListTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.EDiscoverySourceGroupsList)));
				quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoverySavedSearchListTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.EDiscoverySavedSearchesList)));
				quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoverySourcesListTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.EDiscoverySourcesList)));
				quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,EDiscoveryExportsListTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.EDiscoveryExportsList)));
				quickLaunch.AddAsLast(new SPNavigationNode("$Resources:dlccore,DocumentsTitle;", EcmCommonUrls.GetUrl(val, EcmCommonUrls.Id.DocumentsLibQuickLaunch)));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		if (!(upgradeActionName == "AddActionType") || properties == null || properties.Feature == null || properties.Feature.Parent == null)
		{
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			return;
		}
		bool allowUnsafeUpdates = val.AllowUnsafeUpdates;
		val.AllowUnsafeUpdates = true;
		try
		{
			SPField val2 = val.AvailableFields[DlcFieldIds.EDiscoveryActionType];
			Case obj = new Case(val);
			obj.SourceInstanceList.Fields.Add(val2);
			obj.SourceInstanceList.Update();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1651102u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Error retrieving action type field", ex.ToString());
		}
		finally
		{
			val.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}
}
