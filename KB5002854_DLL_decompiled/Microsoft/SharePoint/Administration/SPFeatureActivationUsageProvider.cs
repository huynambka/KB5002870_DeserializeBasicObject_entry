using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("1b1f3c8e-36ae-45af-b34d-8784a3b2227e")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFeatureActivationUsageProvider : SPUsageProvider
{
	private const string name = "FeatureActivationUsage";

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("RootWebTemplate", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("WebTemplate", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("FeatureName", SqlDbType.NVarChar, 512),
		new SPColumnDefinition("FeatureId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("ActivationTimeMs", SqlDbType.BigInt),
		new SPColumnDefinition("SqlQueryCount", SqlDbType.BigInt),
		new SPColumnDefinition("SqlQueryTime", SqlDbType.BigInt),
		new SPColumnDefinition("SqlConnectionTime", SqlDbType.BigInt),
		new SPColumnDefinition("SlowestQueryDatabase", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("CpuDuration", SqlDbType.BigInt),
		new SPColumnDefinition("CpuCycles", SqlDbType.BigInt),
		new SPColumnDefinition("ServiceCallDuration", SqlDbType.BigInt),
		new SPColumnDefinition("ServiceCallCount", SqlDbType.BigInt),
		new SPColumnDefinition("FeatureActivationPhase", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("IsAsynchronousFeatureActivationPhase", SqlDbType.Bit)
	});

	public override string TableName => "FeatureActivationUsage";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPFeatureActivationUsageEntry);

	public override string Description => SPResource.GetString("SPFeatureActivationUsageProviderDescription");

	public SPFeatureActivationUsageProvider()
	{
	}

	public SPFeatureActivationUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPFeatureActivationUsageEntry(value);
	}

	internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string rootWebTemplate, Guid webId, string webTemplate, string featureName, Guid featureId, SPFeatureActivationPhase featureActivationPhase, bool IsAsynchronousFeatureActivationPhase)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (scope != null)
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = scope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = scope.GetMonitor<SPServiceCallCounter>();
			SPCPUCycleCounter monitor4 = scope.GetMonitor<SPCPUCycleCounter>();
			SPSiteCreationMonitor monitorRecursive = scope.GetMonitorRecursive<SPSiteCreationMonitor>();
			if (local != null)
			{
				SPFeatureActivationUsageEntry sPFeatureActivationUsageEntry = new SPFeatureActivationUsageEntry();
				sPFeatureActivationUsageEntry.SiteId = siteId;
				sPFeatureActivationUsageEntry.RootWebTemplate = rootWebTemplate;
				sPFeatureActivationUsageEntry.WebId = webId;
				sPFeatureActivationUsageEntry.WebTemplate = webTemplate;
				sPFeatureActivationUsageEntry.FeatureName = featureName;
				sPFeatureActivationUsageEntry.FeatureId = featureId;
				sPFeatureActivationUsageEntry.ActivationTimeMs = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1));
				sPFeatureActivationUsageEntry.SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1));
				sPFeatureActivationUsageEntry.SqlQueryTime = monitor2?.TotalDuration ?? (-1);
				sPFeatureActivationUsageEntry.SqlConnectionTime = monitor2?.TotalConnectionDuration ?? (-1);
				sPFeatureActivationUsageEntry.SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A");
				sPFeatureActivationUsageEntry.CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1));
				sPFeatureActivationUsageEntry.CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1));
				sPFeatureActivationUsageEntry.ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1));
				sPFeatureActivationUsageEntry.ServiceCallDuration = monitor3?.TotalDuration ?? (-1);
				sPFeatureActivationUsageEntry.FeatureActivationPhase = featureActivationPhase.ToString();
				sPFeatureActivationUsageEntry.IsAsynchronousFeatureActivationPhase = IsAsynchronousFeatureActivationPhase;
				SPFeatureActivationUsageEntry usageEntry = sPFeatureActivationUsageEntry;
				local.LogUsage(usageEntry);
			}
			if (monitorRecursive != null)
			{
				monitorRecursive.FeatureActivationTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : 0);
				monitorRecursive.FeatureActivationSqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : 0);
			}
		}
	}
}
