using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8D RID: 2957
	[Guid("b91cbaa3-db4e-4ca3-9e46-02fb83b6f4d5")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPAsyncFeatureActivationJobUsageProvider : SPUsageProvider
	{
		// Token: 0x06007D74 RID: 32116 RVA: 0x00396267 File Offset: 0x00394467
		public SPAsyncFeatureActivationJobUsageProvider()
		{
		}

		// Token: 0x06007D75 RID: 32117 RVA: 0x0039640F File Offset: 0x0039460F
		public SPAsyncFeatureActivationJobUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17002480 RID: 9344
		// (get) Token: 0x06007D76 RID: 32118 RVA: 0x00396440 File Offset: 0x00394640
		public override string TableName
		{
			get
			{
				return "AsyncFeatureActivationJobUsage";
			}
		}

		// Token: 0x17002481 RID: 9345
		// (get) Token: 0x06007D77 RID: 32119 RVA: 0x00396447 File Offset: 0x00394647
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17002482 RID: 9346
		// (get) Token: 0x06007D78 RID: 32120 RVA: 0x00396454 File Offset: 0x00394654
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPAsyncFeatureActivationJobUsageEntry);
			}
		}

		// Token: 0x17002483 RID: 9347
		// (get) Token: 0x06007D79 RID: 32121 RVA: 0x00396460 File Offset: 0x00394660
		public override string Description
		{
			get
			{
				return "Asynchronous Feature Activation Job Usage";
			}
		}

		// Token: 0x06007D7A RID: 32122 RVA: 0x00396467 File Offset: 0x00394667
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPAsyncFeatureActivationJobUsageEntry(value);
		}

		// Token: 0x06007D7B RID: 32123 RVA: 0x00396470 File Offset: 0x00394670
		internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string contentDatabase, string webTemplate, long waitTime, int retryCount, string errorMessage, bool success, string jobName)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (scope == null)
			{
				return;
			}
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = scope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = scope.GetMonitor<SPServiceCallCounter>();
			SPCPUCycleCounter monitor4 = scope.GetMonitor<SPCPUCycleCounter>();
			if (local != null)
			{
				SPAsyncFeatureActivationJobUsageEntry spasyncFeatureActivationJobUsageEntry = new SPAsyncFeatureActivationJobUsageEntry
				{
					SiteId = siteId,
					ContentDatabase = contentDatabase,
					WebTemplate = webTemplate,
					StartTime = ((monitor != null) ? monitor.StartTime : DateTime.MinValue),
					EndTime = ((monitor != null) ? monitor.EndTime : DateTime.MinValue),
					Duration = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L)),
					WaitTime = waitTime,
					RetryCount = (long)retryCount,
					ErrorMessage = ((errorMessage != null) ? ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage) : errorMessage),
					Success = success,
					SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L)),
					SqlQueryTime = ((monitor2 != null) ? monitor2.TotalDuration : (-1L)),
					SqlConnectionTime = ((monitor2 != null) ? monitor2.TotalConnectionDuration : (-1L)),
					SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A"),
					CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1L)),
					CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallDuration = ((monitor3 != null) ? monitor3.TotalDuration : (-1L)),
					JobName = jobName
				};
				local.LogUsage(spasyncFeatureActivationJobUsageEntry);
			}
		}

		// Token: 0x04004673 RID: 18035
		private const string name = "AsyncFeatureActivationJobUsage";

		// Token: 0x04004674 RID: 18036
		private const int errorMessageLength = 3800;

		// Token: 0x04004675 RID: 18037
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
	}
}
