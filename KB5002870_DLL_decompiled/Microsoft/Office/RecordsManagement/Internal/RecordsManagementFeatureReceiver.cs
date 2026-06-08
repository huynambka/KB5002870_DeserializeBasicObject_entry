using System;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RecordsManagementFeatureReceiver : SPFeatureReceiver
{
	private static void RemoveExistingPolicyFeatures(PolicyConfigService service)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		if (featureList == null || featureList.Count <= 0)
		{
			return;
		}
		for (int num = featureList.Count - 1; num >= 0; num--)
		{
			PolicyFeature policyFeature = featureList[num];
			PolicyResourceCollection resourceList = policyFeature.ResourceList;
			for (int num2 = resourceList.Count - 1; num2 >= 0; num2--)
			{
				PolicyResource policyResource = resourceList[num2];
				service.m_resourcesList.Remove(policyResource.Id);
			}
			service.m_featuresList.Remove(policyFeature.Id);
		}
	}

	private static void ProvisionOOTBPolicyFeatures(PolicyConfigService service)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		PolicyFeatureCollection.Add(service, fDeferredUpdate: true, Expiration.GetManifest());
		PolicyFeatureCollection.Add(service, fDeferredUpdate: true, "<p:PolicyFeature id='" + PolicyAudit.PolicyId + "' xmlns:p='urn:schemas-microsoft-com:office:server:policy' group='Policy'><p:LocalizationResources>dlccore</p:LocalizationResources><p:Name>$Resources:PolicyFeature_Auditing_Name</p:Name><p:Description>$Resources:PolicyFeature_Auditing_Description</p:Description><p:Publisher>$Resources:PolicyFeature_Any_Publisher</p:Publisher><p:ConfigPage>auditsettings.ascx</p:ConfigPage><p:ConfigPageInstructions>$Resources:PolicyFeature_Auditing_Instructions</p:ConfigPageInstructions><p:ClassName>" + PolicyAudit.PolicyId + "</p:ClassName></p:PolicyFeature>");
		PolicyFeatureCollection.Add(service, fDeferredUpdate: true, "<p:PolicyFeature id='" + Barcode.PolicyId + "' xmlns:p='urn:schemas-microsoft-com:office:server:policy' group='Policy'><p:LocalizationResources>dlccore</p:LocalizationResources><p:Name>$Resources:PolicyFeature_Barcodes_Name</p:Name><p:Description>$Resources:PolicyFeature_Barcodes_Description</p:Description><p:Publisher>$Resources:PolicyFeature_Any_Publisher</p:Publisher><p:ConfigPage>barcodesettings.ascx</p:ConfigPage><p:ConfigPageInstructions>$Resources:PolicyFeature_Barcodes_Instructions</p:ConfigPageInstructions><p:GlobalConfigPage>barcodeglobalsettings.ascx</p:GlobalConfigPage><p:GlobalCustomData><" + Barcode.XmlRootNode + "><" + Barcode.XmlGeneratorNode + " id='" + Barcode.DefaultGeneratorPolicyId + "' /></" + Barcode.XmlRootNode + "></p:GlobalCustomData><p:ClassName>Microsoft.Office.RecordsManagement.PolicyFeatures.Barcode</p:ClassName><p:ResourceTypes><p:ResourceType id='" + Barcode.GeneratorPolicyTypeId + "' required='true'><p:Name>Barcode Generator</p:Name></p:ResourceType></p:ResourceTypes></p:PolicyFeature>");
		PolicyFeatureCollection.Add(service, fDeferredUpdate: true, "<p:PolicyFeature id='" + PolicyLabel.PolicyId + "' xmlns:p='urn:schemas-microsoft-com:office:server:policy' group='Policy'><p:LocalizationResources>dlccore</p:LocalizationResources><p:Name>$Resources:PolicyFeature_Labels_Name</p:Name><p:Description>$Resources:PolicyFeature_Labels_Description</p:Description><p:Publisher>$Resources:PolicyFeature_Any_Publisher</p:Publisher><p:ConfigPage>labelsettings.ascx</p:ConfigPage><p:ConfigPageInstructions>$Resources:PolicyFeature_Labels_Instructions</p:ConfigPageInstructions><p:ClassName>" + PolicyLabel.PolicyId + "</p:ClassName></p:PolicyFeature>");
	}

	private static void ProvisionOOTBPolicyResources(PolicyConfigService service)
	{
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		PolicyResourceCollection.Add(service, fDeferredUpdate: true, "<p:PolicyResource id='" + Barcode.DefaultGeneratorPolicyId + "' featureId='" + Barcode.PolicyId + "' type='" + Barcode.GeneratorPolicyTypeId + "'  xmlns:p='urn:schemas-microsoft-com:office:server:policy'><p:LocalizationResources>dlccore</p:LocalizationResources><p:Name>$Resources:PolicyResource_Barcodes39_Name</p:Name><p:Description>$Resources:PolicyResource_Barcodes39_Description</p:Description><p:Publisher>$Resources:PolicyFeature_Any_Publisher</p:Publisher><p:GlobalConfigPage>bargensettings.ascx</p:GlobalConfigPage><p:AssemblyName>Microsoft.Office.Policy.Barcode.Generator, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c</p:AssemblyName><p:ClassName>Microsoft.Office.RecordsManagement.PolicyFeatures.BarcodeGenerator</p:ClassName></p:PolicyResource>");
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(2020569456u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Beginning provisioning of policy.");
		try
		{
			PolicyConfigService policyConfigService = PolicyConfigService.EnsurePolicyConfigServiceProvisioned();
			RemoveExistingPolicyFeatures(policyConfigService);
			ProvisionOOTBPolicyFeatures(policyConfigService);
			ProvisionOOTBPolicyResources(policyConfigService);
			((SPPersistedObject)policyConfigService).Update();
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolCfgErr_s.Send(ex.ToString());
		}
		ULS.SendTraceTag(2020569458u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Ending provisioning of policy.");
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

	internal static void UpgradePolicyFeatures(PolicyConfigService service)
	{
		if (!((SPPersistedObject)(object)service != (SPPersistedObject)null))
		{
			return;
		}
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		if (featureList != null && featureList.Count > 0)
		{
			PolicyFeature policyFeature = featureList[Expiration.PolicyId];
			if (policyFeature != null)
			{
				policyFeature.GlobalConfigPage = null;
				policyFeature.GlobalCustomData = null;
				policyFeature.Update();
			}
		}
	}
}
