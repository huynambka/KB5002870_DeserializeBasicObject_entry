using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("705be74a-a0a3-4757-b54b-50b6acf9b87a")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageImportJobDefinition : SPJobDefinition
{
	private static string s_defaultJobName = "job-usage-log-file-import";

	private static bool s_Initialized = false;

	private static List<string> excludedProviders = null;

	internal static List<string> ExcludedProviders
	{
		get
		{
			if (excludedProviders == null)
			{
				excludedProviders = new List<string>();
			}
			return excludedProviders;
		}
	}

	public override string DisplayName => SPResource.GetString("SPUsageImportJobDefinitionTitle");

	public override string Description => SPResource.GetString("SPUsageImportJobDefinitionDescription");

	public static string DefaultJobName => s_defaultJobName;

	public SPUsageImportJobDefinition()
	{
	}

	public SPUsageImportJobDefinition(SPUsageService service)
		: base(DefaultJobName, service, null, SPJobLockType.None)
	{
		base.Schedule = new SPMinuteSchedule
		{
			Interval = 5,
			BeginSecond = 37
		};
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(943010165u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service data import job.");
		Ensure();
		SPUsageServiceInstance serviceInstance = SPUsageServiceInstance.GetServiceInstance(SPServer.Local);
		if (null == serviceInstance)
		{
			ULS.SendTraceTag(943010166u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage log import on server '{0}' because the Usage Service is not provisioned on this server.", Environment.MachineName);
			ULSEvent.eventWSSUsageWarning_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to find the Usage Service running on {0}. Ensure that this service has been started on this server using the Monitoring->Usage Logging page in the SharePoint Central Administration site.", new object[1] { Environment.MachineName }));
		}
		else
		{
			serviceInstance.UsageLogImporter.ImportUsageData(ExcludedProviders);
			ULS.SendTraceTag(943010167u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service data import job.");
		}
	}

	private void SetExcludedProvidersRuntime()
	{
		SPUsageService local = SPUsageService.Local;
		if (!(local != null))
		{
			return;
		}
		excludedProviders = new List<string>();
		foreach (SPJobDefinition jobDefinition in local.JobDefinitions)
		{
			if (jobDefinition.GetType().IsSubclassOf(typeof(SPUsageDedicatedImportJobDefinition)))
			{
				if (!jobDefinition.IsDisabled)
				{
					string usageProviderTableName = ((SPUsageDedicatedImportJobDefinition)jobDefinition).UsageProviderTableName;
					excludedProviders.Add(usageProviderTableName);
					ULS.SendTraceTag(17319555u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Added {0} from {1} to excluded providers list from job", usageProviderTableName, jobDefinition.Title);
				}
				else
				{
					ULS.SendTraceTag(17319556u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Found {0} but was not enabled so not adding to excluded providers list", jobDefinition.Title);
				}
			}
		}
		excludedProviders.Add("SPSecuredUnifiedAuditEntry");
	}

	private void Ensure()
	{
		if (!s_Initialized)
		{
			SetExcludedProvidersRuntime();
			s_Initialized = true;
		}
	}
}
