using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.OM.FeatureReceivers;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class MUIWebFeatureReceiver : SPFeatureReceiver
{
	private const string MySiteHostMUIFLightOverrideKey = "MySiteHostMUI-FlightOverride";

	private const string MySiteHostWebTemplate = "SPSMSITEHOST";

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(5260673u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver null properties or Feature. Activation skipped");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(5260674u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver null web object. Activation skipped");
			return;
		}
		try
		{
			if (string.Equals(val.WebTemplate, "SPSMSITEHOST") && !ShouldTurnOnMUIForMySiteHost(val))
			{
				return;
			}
			SPLanguageCollection installedLanguages = val.RegionalSettings.InstalledLanguages;
			CultureInfo[] array = new CultureInfo[((SPBaseCollection)installedLanguages).Count];
			for (int i = 0; i < ((SPBaseCollection)installedLanguages).Count; i = checked(i + 1))
			{
				SPLanguage val2 = installedLanguages[i];
				array[i] = new CultureInfo(val2.LCID);
			}
			bool flag = !val.IsMultilingual;
			val.IsMultilingual = true;
			HashSet<CultureInfo> hashSet = new HashSet<CultureInfo>(val.SupportedUICultures);
			CultureInfo[] array2 = array;
			foreach (CultureInfo cultureInfo in array2)
			{
				if (!hashSet.Contains(cultureInfo))
				{
					val.AddSupportedUICulture(cultureInfo);
					flag = true;
				}
			}
			if (flag)
			{
				val.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5260675u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver Exception happened during feature activation: " + ex.ToString());
		}
	}

	private static bool ShouldTurnOnMUIForMySiteHost(SPWeb web)
	{
		bool result = false;
		if (web.Site.RootWeb != null && ((StringDictionary)(object)web.Site.RootWeb.Properties).ContainsKey("MySiteHostMUI-FlightOverride") && bool.TryParse(((StringDictionary)(object)web.Site.RootWeb.Properties)["MySiteHostMUI-FlightOverride"], out result) && result)
		{
			ULS.SendTraceTag(5260676u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver Override flight in RootWeb is true. Skip checking flight!");
		}
		bool flag = result || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MySiteWithMUI);
		if (flag)
		{
			ULS.SendTraceTag(5260677u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver activated for web at '{0}'. Override flight or MySiteWithMUI flight is on: MUI process running", web.Url);
		}
		else
		{
			ULS.SendTraceTag(5260678u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver activated for web at '{0}'. MySiteWithMUI flight is off: MUI process skipped", web.Url);
		}
		return flag;
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null || properties.Feature == null)
		{
			ULS.SendTraceTag(5260679u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver null properties or null Feature. Deactivation skipped");
			return;
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			ULS.SendTraceTag(5260680u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver null web object. Deactivation skipped");
			return;
		}
		try
		{
			if (val.IsMultilingual)
			{
				val.IsMultilingual = false;
				val.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5260681u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "MUIWebFeatureReceiver Exception happened during feature deactivation: " + ex.ToString());
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
	}
}
