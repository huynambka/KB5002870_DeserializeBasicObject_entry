using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal static class VariationsTool
{
	internal static void ReportOperation(SPSite site, PublishingWeb area, bool recursive, string label)
	{
		VariationsAnalysis variationsAnalysis = new VariationsAnalysis(site, area, label);
		variationsAnalysis.Prepare(recursive, shouldFix: false);
		variationsAnalysis.WriteReport();
	}

	internal static void FixOperation(SPSite site, PublishingWeb area, bool recursive, string label)
	{
		CheckPermissions(area.Web);
		VariationsAnalysis variationsAnalysis = new VariationsAnalysis(site, area, label);
		variationsAnalysis.Prepare(recursive, shouldFix: true);
	}

	internal static void SpawnOperation(SPSite site, PublishingWeb area, bool recursive, string label)
	{
		CheckPermissions(area.Web);
		VariationsHelper.StartVariationsSpawnJob(site, area, recursive, label);
		if (string.IsNullOrEmpty(label))
		{
			Console.Error.WriteLine("Added Site Spawn Job for Web '{0}' and recurse = '{1}' at {2}.", area.Url, recursive, DateTime.Now);
			return;
		}
		Console.Error.WriteLine("Added Site Spawn Job for Web '{0}' on Label '{1}' and recurse = '{2}' at {3}.", area.Url, label, recursive, DateTime.Now);
	}

	internal static void CurrentSpawnsOperation(SPSite site)
	{
		Console.Error.WriteLine("Listing Variations Spawning Timer Jobs:");
		uint num = ReportSpawnJobs(site);
		Console.Error.WriteLine();
		Console.Error.WriteLine("..........Number of Running Variations Spawn jobs = {0}.", Convert.ToString(num, CultureInfo.InvariantCulture));
	}

	private static void CheckPermissions(SPWeb web)
	{
		((SPSecurableObject)web).CheckPermissions((SPBasePermissions)0);
	}

	private static uint ReportSpawnJobs(SPSite site)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Invalid comparison between Unknown and I4
		uint num = 0u;
		string value = SpawnSitesJobDefinition.SpawnSitesWorkItemGuid.ToString();
		string value2 = PropogateVariationPageJobDefinition.PropogateVariationPageWorkItemGuid.ToString();
		string defaultTimerJobName = SpawnSitesJobDefinition.DefaultTimerJobName;
		string defaultTimerJobName2 = PropogateVariationPageJobDefinition.DefaultTimerJobName;
		SPWebApplication webApplication = site.WebApplication;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)webApplication)
		{
			string text = null;
			do
			{
				SPRunningJobCollection runningJobs = webApplication.RunningJobs;
				foreach (SPRunningJob item in (SPBaseCollection)runningJobs)
				{
					SPRunningJob val = item;
					if (((SPPersistedObject)val.JobDefinition).Name.Equals(value) || ((SPPersistedObject)val.JobDefinition).Name.Equals(defaultTimerJobName) || ((SPPersistedObject)val.JobDefinition).Name.Equals(value2) || ((SPPersistedObject)val.JobDefinition).Name.Equals(defaultTimerJobName2))
					{
						SPRunningJobStatus status = val.Status;
						string name = Enum.GetName(typeof(SPRunningJobStatus), status);
						Console.Error.WriteLine("Varition Job Title = '{0}', Status = '{1}', and Time Started = '{2}'.", val.JobDefinitionTitle, name, val.StartTime.ToString());
						if ((int)status == 1)
						{
							num = checked(num + 1);
						}
					}
				}
				Console.Error.Write("\nAgain?(yes = enter, q = quit)");
				text = Console.ReadLine();
			}
			while (string.IsNullOrEmpty(text));
		}
		return num;
	}
}
