using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

public class SPFormsSettings
{
	internal interface IFormsSettings
	{
		bool HasPowerAppsFormSet(SPList list);

		bool HasPowerAppsFormActivated(SPList list);

		void ActivateApp(SPList list, string contentTypeId);

		void DeactivateApp(SPList list, string contentTypeId);

		string GetPowerAppsFormDesignUrl(SPList list);

		bool CanCustomizeForms(SPList list);

		void ClearApp(SPList list, bool deleteAppInRP);

		string GetPowerAppsFormDebugData(SPList list);

		bool CanActivatePowerApp(SPList list);

		IPowerAppsFormInfo GetPowerAppsFormData(SPList list, bool noThrow);
	}

	internal static readonly Guid PowerAppsDependsOnOidcKillSwitch = new Guid("bd274ed6-5ac3-4f8f-a74b-2e3232627da7");

	private static IFormsSettings FormsSettings => CompMgrRoot.CreateInstance("Microsoft.SharePoint.Connector.FormsCustomization") as IFormsSettings;

	public static bool HasPowerAppsFormSet(SPList list)
	{
		ULS.SendTraceTag(23475722u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormSet - Calling FormsCustomization module.");
		bool result = FormsSettings.HasPowerAppsFormSet(list);
		ULS.SendTraceTag(23475723u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormSet - Returning from FormsCustomization module.");
		return result;
	}

	public static bool HasPowerAppsFormActivated(SPList list)
	{
		bool result = false;
		if (SPKillSwitch.IsActivated(PowerAppsDependsOnOidcKillSwitch, "08/31/2017", "Check if OIDC is enabled") ? (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps)) : (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenUseOpenIdConnectProtocol)))
		{
			if (list != null)
			{
				ULS.SendTraceTag(23475725u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - Calling FormsCustomization module.");
				result = FormsSettings.HasPowerAppsFormActivated(list);
				ULS.SendTraceTag(23475726u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - Returning from FormsCustomization module.");
			}
			else
			{
				ULS.SendTraceTag(23475727u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - List is null.");
			}
		}
		else
		{
			ULS.SendTraceTag(23978841u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:HasPowerAppsFormActivated - PowerApps flight not enabled.");
		}
		return result;
	}

	public static void ActivateApp(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ActivatePowerApps", TaggingUtilities.ReserveTag(23475728u), TaggingUtilities.ReserveTag(23475729u), TaggingUtilities.ReserveTag(23475730u));
		ULS.SendTraceTag(23475731u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ActivateApp - Calling FormsCustomization module.");
		FormsSettings.ActivateApp(list, null);
		sPReliabilityMonitor.Success();
		ULS.SendTraceTag(23475732u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ActivateApp - Returning from FormsCustomization module.");
	}

	public static void DeactivateApp(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeactivatePowerApps", TaggingUtilities.ReserveTag(23475735u), TaggingUtilities.ReserveTag(23475736u), TaggingUtilities.ReserveTag(23475737u));
		ULS.SendTraceTag(23475738u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:DeactivateApp - Calling FormsCustomization module.");
		FormsSettings.DeactivateApp(list, null);
		sPReliabilityMonitor.Success();
		ULS.SendTraceTag(23475739u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:DeactivateApp - Returning from FormsCustomization module.");
	}

	public static string GetPowerAppsFormDesignUrl(SPList list)
	{
		ULS.SendTraceTag(23475742u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormDesignUrl - Calling FormsCustomization module.");
		string powerAppsFormDesignUrl = FormsSettings.GetPowerAppsFormDesignUrl(list);
		ULS.SendTraceTag(23475743u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormDesignUrl - Returning from FormsCustomization module.");
		return powerAppsFormDesignUrl;
	}

	public static bool CanCustomizeForms(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CanCustomizePowerAppsForms", TaggingUtilities.ReserveTag(23475745u), TaggingUtilities.ReserveTag(23475746u), TaggingUtilities.ReserveTag(23475747u));
		ULS.SendTraceTag(23475776u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanCustomizeForms - Calling FormsCustomization module.");
		bool result = FormsSettings.CanCustomizeForms(list);
		sPReliabilityMonitor.Success();
		ULS.SendTraceTag(23475777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanCustomizeForms - Returning from FormsCustomization module.");
		return result;
	}

	public static void ClearApp(SPList list)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CanCustomizePowerAppsForms", TaggingUtilities.ReserveTag(23475780u), TaggingUtilities.ReserveTag(23475781u), TaggingUtilities.ReserveTag(23475782u));
		ULS.SendTraceTag(23475783u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ClearApp - Calling FormsCustomization module.");
		FormsSettings.ClearApp(list, deleteAppInRP: true);
		sPReliabilityMonitor.Success();
		ULS.SendTraceTag(23475784u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:ClearApp - Returning from FormsCustomization module.");
	}

	public static string GetPowerAppsFormData(SPList list)
	{
		string empty = string.Empty;
		ULS.SendTraceTag(23475787u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormData - Calling FormsCustomization module.");
		empty = FormsSettings.GetPowerAppsFormDebugData(list);
		ULS.SendTraceTag(23475788u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsFormData - Returning from FormsCustomization module.");
		return empty;
	}

	public static string GetPowerAppsId(SPList list)
	{
		string result = string.Empty;
		ULS.SendTraceTag(34436643u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsId - Calling FormsCustomization module.");
		IPowerAppsFormInfo powerAppsFormData = FormsSettings.GetPowerAppsFormData(list, noThrow: true);
		if (powerAppsFormData != null)
		{
			result = powerAppsFormData.AppId;
		}
		ULS.SendTraceTag(34436672u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:GetPowerAppsId - Returning from FormsCustomization module.");
		return result;
	}

	public static bool CanActivatePowerApp(SPList list)
	{
		bool flag = false;
		ULS.SendTraceTag(24516488u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanActivatePowerApp - Calling FormsCustomization module.");
		flag = FormsSettings.CanActivatePowerApp(list);
		ULS.SendTraceTag(24516489u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFormSettings:CanActivatePowerApp - Returning from FormsCustomization module.");
		return flag;
	}
}
