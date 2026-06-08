using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("b91cbaa3-db4e-4ca3-9e46-02fb83b6f4d5")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAsyncFeatureActivationJobUsageProvider : SPUsageProvider
{
	private const string name = "AsyncFeatureActivationJobUsage";

	private const int errorMessageLength = 3800;

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier),
		new SPColumnDefinition("ContentDatabase", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("WebTemplate", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("StartTime", SqlDbType.DateTime),
		new SPColumnDefinition("EndTime", SqlDbType.DateTime),
		new SPColumnDefinition("Duration", SqlDbType.BigInt),
		new SPColumnDefinition("WaitTime", SqlDbType.BigInt),
		new SPColumnDefinition("RetryCount", SqlDbType.BigInt),
		new SPColumnDefinition("ErrorMessage", SqlDbType.NVarChar, 3800),
		new SPColumnDefinition("Success", SqlDbType.Bit),
		new SPColumnDefinition("SqlQueryCount", SqlDbType.BigInt),
		new SPColumnDefinition("SqlQueryTime", SqlDbType.BigInt),
		new SPColumnDefinition("SqlConnectionTime", SqlDbType.BigInt),
		new SPColumnDefinition("SlowestQueryDatabase", SqlDbType.NVarChar, 128),
		new SPColumnDefinition("CpuDuration", SqlDbType.BigInt),
		new SPColumnDefinition("CpuCycles", SqlDbType.BigInt),
		new SPColumnDefinition("ServiceCallDuration", SqlDbType.BigInt),
		new SPColumnDefinition("ServiceCallCount", SqlDbType.BigInt),
		new SPColumnDefinition("JobName", SqlDbType.NVarChar, 128)
	});

	public override string TableName => "AsyncFeatureActivationJobUsage";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPAsyncFeatureActivationJobUsageEntry);

	public override string Description => "Asynchronous Feature Activation Job Usage";

	public SPAsyncFeatureActivationJobUsageProvider()
	{
	}

	public SPAsyncFeatureActivationJobUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPAsyncFeatureActivationJobUsageEntry(value);
	}

	internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string contentDatabase, string webTemplate, long waitTime, int retryCount, string errorMessage, bool success, string jobName)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (scope != null)
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = scope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = scope.GetMonitor<SPServiceCallCounter>();
			SPCPUCycleCounter monitor4 = scope.GetMonitor<SPCPUCycleCounter>();
			if (local != null)
			{
				SPAsyncFeatureActivationJobUsageEntry sPAsyncFeatureActivationJobUsageEntry = new SPAsyncFeatureActivationJobUsageEntry();
				sPAsyncFeatureActivationJobUsageEntry.SiteId = siteId;
				sPAsyncFeatureActivationJobUsageEntry.ContentDatabase = contentDatabase;
				sPAsyncFeatureActivationJobUsageEntry.WebTemplate = webTemplate;
				sPAsyncFeatureActivationJobUsageEntry.StartTime = monitor?.StartTime ?? DateTime.MinValue;
				sPAsyncFeatureActivationJobUsageEntry.EndTime = monitor?.EndTime ?? DateTime.MinValue;
				sPAsyncFeatureActivationJobUsageEntry.Duration = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1));
				sPAsyncFeatureActivationJobUsageEntry.WaitTime = waitTime;
				sPAsyncFeatureActivationJobUsageEntry.RetryCount = retryCount;
				sPAsyncFeatureActivationJobUsageEntry.ErrorMessage = ((errorMessage == null) ? errorMessage : ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage));
				sPAsyncFeatureActivationJobUsageEntry.Success = success;
				sPAsyncFeatureActivationJobUsageEntry.SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1));
				sPAsyncFeatureActivationJobUsageEntry.SqlQueryTime = monitor2?.TotalDuration ?? (-1);
				sPAsyncFeatureActivationJobUsageEntry.SqlConnectionTime = monitor2?.TotalConnectionDuration ?? (-1);
				sPAsyncFeatureActivationJobUsageEntry.SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A");
				sPAsyncFeatureActivationJobUsageEntry.CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1));
				sPAsyncFeatureActivationJobUsageEntry.CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1));
				sPAsyncFeatureActivationJobUsageEntry.ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1));
				sPAsyncFeatureActivationJobUsageEntry.ServiceCallDuration = monitor3?.TotalDuration ?? (-1);
				sPAsyncFeatureActivationJobUsageEntry.JobName = jobName;
				SPAsyncFeatureActivationJobUsageEntry usageEntry = sPAsyncFeatureActivationJobUsageEntry;
				local.LogUsage(usageEntry);
			}
		}
	}
}
