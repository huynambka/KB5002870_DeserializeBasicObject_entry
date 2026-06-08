using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Usage;

internal abstract class SPUsageDedicatedImportJobDefinition : SPJobDefinition
{
	public abstract string UsageProviderTableName { get; }

	protected SPUsageDedicatedImportJobDefinition()
	{
	}

	protected SPUsageDedicatedImportJobDefinition(string DefaultJobName, SPUsageService service)
		: base(DefaultJobName, service, null, SPJobLockType.None)
	{
		base.Schedule = new SPMinuteSchedule
		{
			Interval = 1,
			BeginSecond = 37
		};
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(17319520u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin {0} usage service data import job.", UsageProviderTableName);
		SPUsageServiceInstance serviceInstance = SPUsageServiceInstance.GetServiceInstance(SPServer.Local);
		if (null == serviceInstance)
		{
			ULS.SendTraceTag(17319521u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping {0} usage log import on server '{1}' because the Usage Service is not provisioned on this server.", UsageProviderTableName, Environment.MachineName);
			ULSEvent.eventWSSUsageWarning_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to find the Usage Service running on {0}. Ensure that this service has been started on this server using the Monitoring->Usage Logging page in the SharePoint Central Administration site.", new object[1] { Environment.MachineName }));
		}
		else if (SPUsageImportJobDefinition.ExcludedProviders != null && SPUsageImportJobDefinition.ExcludedProviders.Contains(UsageProviderTableName))
		{
			ULS.SendTraceTag(17319522u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Found {0} provider in the ExcludedProviders List in SPUsageImportJobDefinition", UsageProviderTableName);
			SPUsageManager child = SPFarm.Local.GetChild<SPUsageManager>();
			SPUsageLogImporter sPUsageLogImporter = new SPUsageLogImporter();
			string text = child.UsageLogDir + "\\" + UsageProviderTableName;
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (directoryInfo.Exists)
			{
				sPUsageLogImporter.ImportUsageData(child, directoryInfo);
			}
			else
			{
				ULS.SendTraceTag(17319523u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not find path {0}", text);
			}
			ULS.SendTraceTag(17319553u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service log import for {0}", UsageProviderTableName);
		}
		else
		{
			ULS.SendTraceTag(17319554u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not find {0} provider in the ExcludedProviders List in SPUsageImportJobDefinition", UsageProviderTableName);
		}
	}
}
