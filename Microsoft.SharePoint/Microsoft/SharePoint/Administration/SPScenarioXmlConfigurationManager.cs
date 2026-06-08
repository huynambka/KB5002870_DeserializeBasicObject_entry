using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B5 RID: 2485
	internal static class SPScenarioXmlConfigurationManager
	{
		// Token: 0x060066AF RID: 26287 RVA: 0x00305A18 File Offset: 0x00303C18
		internal static SPScenarioContext InitializeScenarioContext(string scenarioId, CultureInfo culture)
		{
			if (string.IsNullOrEmpty(scenarioId))
			{
				throw new ArgumentNullException("scenarioId");
			}
			SPScenarioContext spscenarioContext = null;
			try
			{
				SPScenarioXmlConfiguration dominantScenarioConfiguration = SPScenarioXmlConfigurationManager.GetDominantScenarioConfiguration(scenarioId, culture);
				if (dominantScenarioConfiguration != null)
				{
					spscenarioContext = dominantScenarioConfiguration.Parse(scenarioId);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1920625786U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to initialize SPScenarioContext. An exception was thrown: {0}", new object[] { ex.ToString() });
				throw;
			}
			return spscenarioContext;
		}

		// Token: 0x060066B0 RID: 26288 RVA: 0x00305A8C File Offset: 0x00303C8C
		private static SPScenarioXmlConfiguration GetDominantScenarioConfiguration(string scenarioId, CultureInfo culture)
		{
			string text = Path.Combine(SPUtility.GetVersionedGenericSetupPath("Template\\Scenarios", SPUtility.ContextCompatibilityLevel), scenarioId);
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (!directoryInfo.Exists)
			{
				ULS.SendTraceTag(1920626017U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario folder '{0}' doesn't exist. Unable to run in scenario mode", new object[] { directoryInfo });
				throw new SPException(SPResource.GetString("MissingScenarioFolder", new object[] { directoryInfo }));
			}
			FileInfo[] files = directoryInfo.GetFiles();
			if (files.Length == 0)
			{
				ULS.SendTraceTag(1920626018U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scenario folder '{0}' doesn't contain any scenario xml files", new object[] { directoryInfo });
				throw new SPException(SPResource.GetString("MissingScenarioFile", new object[] { directoryInfo }));
			}
			List<SPScenarioXmlConfiguration> list = new List<SPScenarioXmlConfiguration>();
			foreach (FileInfo fileInfo in files)
			{
				SPScenarioXmlConfiguration spscenarioXmlConfiguration = new SPScenarioXmlConfiguration(fileInfo.FullName, culture);
				if (spscenarioXmlConfiguration.IsValid)
				{
					list.Add(spscenarioXmlConfiguration);
				}
				else
				{
					ULS.SendTraceTag(1920626019U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skipping file '{0}' because it is not a valid scenario xml file", new object[] { fileInfo.FullName });
				}
			}
			if (list.Count == 1)
			{
				return list[0];
			}
			if (list.Count > 1)
			{
				int num = -1;
				SPScenarioXmlConfiguration spscenarioXmlConfiguration2 = null;
				foreach (SPScenarioXmlConfiguration spscenarioXmlConfiguration3 in list)
				{
					int priority = spscenarioXmlConfiguration3.Priority;
					if (priority > num)
					{
						num = priority;
						spscenarioXmlConfiguration2 = spscenarioXmlConfiguration3;
					}
				}
				return spscenarioXmlConfiguration2;
			}
			throw new SPException(SPResource.GetString("NoValidScenario", new object[] { directoryInfo }));
		}

		// Token: 0x04003D51 RID: 15697
		private const string RelativeScenarioPath = "Template\\Scenarios";
	}
}
