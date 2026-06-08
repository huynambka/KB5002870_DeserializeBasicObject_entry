using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPScenarioXmlConfigurationManager
{
	private const string RelativeScenarioPath = "Template\\Scenarios";

	internal static SPScenarioContext InitializeScenarioContext(string scenarioId, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(scenarioId))
		{
			throw new ArgumentNullException("scenarioId");
		}
		SPScenarioContext result = null;
		try
		{
			SPScenarioXmlConfiguration dominantScenarioConfiguration = GetDominantScenarioConfiguration(scenarioId, culture);
			if (dominantScenarioConfiguration != null)
			{
				result = dominantScenarioConfiguration.Parse(scenarioId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1920625786u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to initialize SPScenarioContext. An exception was thrown: {0}", ex.ToString());
			throw;
		}
		return result;
	}

	private static SPScenarioXmlConfiguration GetDominantScenarioConfiguration(string scenarioId, CultureInfo culture)
	{
		string path = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\Scenarios", SPUtility.ContextCompatibilityLevel), scenarioId);
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			ULS.SendTraceTag(1920626017u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario folder '{0}' doesn't exist. Unable to run in scenario mode", directoryInfo);
			throw new SPException(SPResource.GetString("MissingScenarioFolder", directoryInfo));
		}
		FileInfo[] files = directoryInfo.GetFiles();
		if (files.Length == 0)
		{
			ULS.SendTraceTag(1920626018u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario folder '{0}' doesn't contain any scenario xml files", directoryInfo);
			throw new SPException(SPResource.GetString("MissingScenarioFile", directoryInfo));
		}
		List<SPScenarioXmlConfiguration> list = new List<SPScenarioXmlConfiguration>();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			SPScenarioXmlConfiguration sPScenarioXmlConfiguration = new SPScenarioXmlConfiguration(fileInfo.FullName, culture);
			if (sPScenarioXmlConfiguration.IsValid)
			{
				list.Add(sPScenarioXmlConfiguration);
				continue;
			}
			ULS.SendTraceTag(1920626019u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skipping file '{0}' because it is not a valid scenario xml file", fileInfo.FullName);
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		if (list.Count > 1)
		{
			int num = -1;
			SPScenarioXmlConfiguration result = null;
			{
				foreach (SPScenarioXmlConfiguration item in list)
				{
					int priority = item.Priority;
					if (priority > num)
					{
						num = priority;
						result = item;
					}
				}
				return result;
			}
		}
		throw new SPException(SPResource.GetString("NoValidScenario", directoryInfo));
	}
}
