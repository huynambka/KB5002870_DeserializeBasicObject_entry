using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("485337aa-cc0c-4a47-9f89-9caf75a3e99b")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageProcessingJobDefinition : SPJobDefinition
{
	internal const string DefaultJobSchedule = "daily between 01:00:00 and 03:00:00";

	private const string LastTruncationDateKey = "LastTruncationDate";

	private static string s_defaultJobName = "job-usage-log-file-processing";

	public static string DefaultJobName => s_defaultJobName;

	public override string DisplayName => SPResource.GetString("SPUsageProcessingJobDefinitionTitle");

	public override string Description => SPResource.GetString("SPUsageProcessingJobDefinitionDescription");

	public SPUsageProcessingJobDefinition()
	{
	}

	public SPUsageProcessingJobDefinition(SPUsageService service)
		: base(DefaultJobName, service, null, SPJobLockType.Job)
	{
		base.Schedule = SPSchedule.FromString("daily between 01:00:00 and 03:00:00");
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(943010659u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service processing job.");
		SPServiceApplicationProxyGroup sPServiceApplicationProxyGroup = SPServiceApplicationProxyGroup.Default;
		if (sPServiceApplicationProxyGroup == null)
		{
			ULS.SendTraceTag(943010660u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage data processing because there is no usage service proxy provisioned on this farm.");
			return;
		}
		foreach (SPServiceApplicationProxy proxy in sPServiceApplicationProxyGroup.Proxies)
		{
			SPUsageApplicationProxy sPUsageApplicationProxy = proxy as SPUsageApplicationProxy;
			if (sPUsageApplicationProxy == null)
			{
				continue;
			}
			sPUsageApplicationProxy.UsageDataProcessor.ProcessImportData();
			DateTime dateTime = DateTime.MinValue;
			if (sPUsageApplicationProxy.Properties.ContainsKey("LastTruncationDate"))
			{
				object obj = sPUsageApplicationProxy.Properties["LastTruncationDate"];
				if (obj is long)
				{
					dateTime = DateTime.FromBinary((long)obj);
				}
			}
			if (DateTime.Today > dateTime)
			{
				ULS.SendTraceTag(943010661u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage data expiration.");
				sPUsageApplicationProxy.UsageDataProcessor.TruncateUsageData();
				ULS.SendTraceTag(943010662u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updating last usage data expiration run date to today.");
				sPUsageApplicationProxy.Properties["LastTruncationDate"] = DateTime.Today.ToBinary();
				sPUsageApplicationProxy.Update();
				ULS.SendTraceTag(943010663u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Completed usage data expiration.");
			}
		}
		ULS.SendTraceTag(943010664u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service processing job.");
	}
}
