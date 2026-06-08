using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPAppLanguagePrerequisite : SPAppPrerequisite
{
	private ReadOnlyCollection<int> supportedLocales;

	internal SPAppLanguagePrerequisite(Version capabilityVersion, ReadOnlyCollection<int> supportedCultures)
		: base("SupportedLocales", capabilityVersion, AppPrerequisiteType.Language, shouldLog: false)
	{
		if (supportedCultures == null || supportedCultures.Count == 0)
		{
			throw new ArgumentException("supportedCultures should contain more than 0 items", "supportedCultures");
		}
		supportedLocales = supportedCultures;
	}

	internal override List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
	{
		if (prerequisitesCheckingContext == null)
		{
			throw new ArgumentNullException("prerequisitesCheckingContext");
		}
		return RunLanguagePreRequisiteChecks(prerequisitesCheckingContext);
	}

	private List<SPCapability> RunLanguagePreRequisiteChecks(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
	{
		if (prerequisitesCheckingContext == null)
		{
			throw new ArgumentNullException("prerequisitesCheckingContext");
		}
		List<SPCapability> list = new List<SPCapability>();
		using (new SPMonitoredScope("RunLanguagePreRequisiteChecks"))
		{
			string name = SPResource.GetString(CultureInfo.CurrentUICulture, "LocaleCapabilityName");
			SPCapabilityStatus sPCapabilityStatus = SPCapabilityStatus.Unavailable;
			foreach (int supportedLocale in supportedLocales)
			{
				if (SPLanguageSettings.TryDetermineLanguage(prerequisitesCheckingContext.InstalledLanguages.ToArray(), new uint[1] { (uint)supportedLocale }, LanguageDecisionOptions.NoFuzzyMatching, out var _))
				{
					sPCapabilityStatus = SPCapabilityStatus.Enabled;
					break;
				}
			}
			if (sPCapabilityStatus.Equals(SPCapabilityStatus.Unavailable))
			{
				list.Add(new SPCapability("SupportedLocales", name, null, sPCapabilityStatus, SPCapabilityType.Language));
			}
		}
		return list;
	}
}
