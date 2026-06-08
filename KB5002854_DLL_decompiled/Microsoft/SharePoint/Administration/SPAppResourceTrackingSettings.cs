using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal class SPAppResourceTrackingSettings : SPResourceTrackingSettingsWithCache
{
	private const int DefaultWindowSizeSeconds = 30;

	private const int DefaultWindowCount = 10;

	private const int DefaultExecutionTimeMilliSeconds = 150000;

	internal override SPResourceTallyType ResourceTallyType => SPResourceTallyType.Application;

	internal SPAppResourceTrackingSettings(SPFarm farm)
		: base(farm)
	{
	}

	public SPAppResourceTrackingSettings()
	{
	}

	internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
		if (contextWebApplication != null)
		{
			return contextWebApplication.AppResourceTrackingSettings;
		}
		return null;
	}

	internal static SPAppResourceTrackingSettings CreateDefaultSettings(SPFarm farm)
	{
		SPAppResourceTrackingSettings sPAppResourceTrackingSettings = new SPAppResourceTrackingSettings(farm);
		Dictionary<SPResourceKind, SPResourceTrackingRuleValue> dictionary = new Dictionary<SPResourceKind, SPResourceTrackingRuleValue>();
		SPResourceTrackingRuleValue value = new SPResourceTrackingRuleValue(150000, 150000);
		dictionary.Add(SPResourceKind.ClientServiceRequestDuration, value);
		sPAppResourceTrackingSettings.Init(TimeSpan.FromSeconds(30.0), 10, dictionary);
		return sPAppResourceTrackingSettings;
	}
}
