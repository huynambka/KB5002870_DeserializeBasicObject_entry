using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

internal sealed class ClientResources
{
	private SortedSet<string> sortedCultures;

	private object lockObject = new object();

	private ScenarioV2[] _filteredScenariosV2;

	public IEnumerable<ScriptResource> Scripts { get; set; }

	public IDictionary<string, string[]> Bundles { get; set; }

	public object Shim { get; set; }

	public IDictionary<string, string[]> Scenarios { get; set; }

	public ScenarioV2[] ScenariosV2 { get; set; }

	public Dictionary<string, string> ModuleNameMapping { get; set; }

	public string[] Cultures { get; set; }

	public string BootScript { get; set; }

	public ScenarioV2[] GetFilteredScenariosV2()
	{
		if (SPKillSwitch.IsActivated(ModuleLink.KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)"))
		{
			ULS.SendTraceTag(19505238u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: killswitch is activated, return the original raw this.ScenariosV2 without running through flight filtering");
			return ScenariosV2;
		}
		if (_filteredScenariosV2 != null)
		{
			return _filteredScenariosV2;
		}
		if (ScenariosV2 == null || ScenariosV2.Length == 0)
		{
			ULS.SendTraceTag(19505239u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: resources.ScenariosV2 is either missing from the manifest or empty");
			_filteredScenariosV2 = new ScenarioV2[0];
			return _filteredScenariosV2;
		}
		ULS.SendTraceTag(19505240u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: using resources.ScenariosV2");
		List<ScenarioV2> list = new List<ScenarioV2>();
		ScenarioV2[] scenariosV = ScenariosV2;
		foreach (ScenarioV2 sV2 in scenariosV)
		{
			if (!SPKillSwitch.IsActivated(new Guid("F90088A6-302F-4325-9E42-C8AFB3A9A910"), "7/22/2016", "Special case: if redering custom list, always use React flavor of the SPList scenario"))
			{
				ULS.SendTraceTag(19695703u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: killswitch is activated. If redering custom list, always use React flavor of the SPList scenario");
				if (SPContext.Current != null && SPContext.Current.ListTemplate == SPListTemplateType.GenericList && sV2.Name.Equals("SPList", StringComparison.OrdinalIgnoreCase) && ((sV2.IncludedFlights != null && sV2.IncludedFlights.Count() > 0) || (sV2.ExcludedFlights != null && sV2.ExcludedFlights.Count() > 0)))
				{
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseReactDetailsList))
					{
						if (sV2.IncludedFlights != null && sV2.IncludedFlights.Contains("UseReactDetailsLibrary"))
						{
							list.Add(sV2);
						}
					}
					else if (sV2.ExcludedFlights != null && sV2.ExcludedFlights.Contains("UseReactDetailsLibrary"))
					{
						list.Add(sV2);
					}
					continue;
				}
			}
			bool flag = true;
			if (sV2.IncludedFlights != null && sV2.IncludedFlights.Count() > 0)
			{
				ULS.SendTraceTag(19505241u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: includedFlights=[{0}]", string.Join(",", sV2.IncludedFlights));
				foreach (string includedFlight in sV2.IncludedFlights)
				{
					if (!Enum.TryParse<ExpFeatureId>(includedFlight, out var result) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result))
					{
						flag = false;
						break;
					}
				}
			}
			bool flag2 = true;
			if (sV2.ExcludedFlights != null && sV2.ExcludedFlights.Count() > 0)
			{
				ULS.SendTraceTag(19505242u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: excludedFlights[{0}]", string.Join(",", sV2.ExcludedFlights));
				foreach (string excludedFlight in sV2.ExcludedFlights)
				{
					if (Enum.TryParse<ExpFeatureId>(excludedFlight, out var result2) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result2))
					{
						flag2 = false;
						break;
					}
				}
			}
			bool flag3 = flag && flag2;
			ULS.SendTraceTag(19505243u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: scenario [{0}] is enabled: {1}", sV2.Name, flag3);
			if (flag3)
			{
				ScenarioV2 scenarioV = list.Find((ScenarioV2 existingSV2) => string.Equals(existingSV2.Name, sV2.Name, StringComparison.OrdinalIgnoreCase));
				if (scenarioV == null)
				{
					list.Add(sV2);
					continue;
				}
				ULS.SendTraceTag(19505244u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientResources.GetFilteredScenariosV2: duplicate scenarios of name [{0}] found. Pick up the first and ignore the rest.", sV2.Name);
			}
		}
		_filteredScenariosV2 = list.ToArray();
		return _filteredScenariosV2;
	}

	public bool HasCulture(string culture)
	{
		if (Cultures == null)
		{
			return false;
		}
		lock (lockObject)
		{
			if (sortedCultures == null)
			{
				sortedCultures = new SortedSet<string>();
				int i = 0;
				for (int num = Cultures.Length; i < num; i++)
				{
					sortedCultures.Add(Cultures[i]);
				}
			}
			return sortedCultures.Contains(culture);
		}
	}
}
