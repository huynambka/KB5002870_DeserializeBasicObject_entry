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
	// Token: 0x02000BBC RID: 3004
	[Guid("1b1f3c8e-36ae-45af-b34d-8784a3b2227e")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPFeatureActivationUsageProvider : SPUsageProvider
	{
		// Token: 0x06007F1F RID: 32543 RVA: 0x0039D86F File Offset: 0x0039BA6F
		public SPFeatureActivationUsageProvider()
		{
		}

		// Token: 0x06007F20 RID: 32544 RVA: 0x0039D9F7 File Offset: 0x0039BBF7
		public SPFeatureActivationUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700250F RID: 9487
		// (get) Token: 0x06007F21 RID: 32545 RVA: 0x0039DA28 File Offset: 0x0039BC28
		public override string TableName
		{
			get
			{
				return "FeatureActivationUsage";
			}
		}

		// Token: 0x17002510 RID: 9488
		// (get) Token: 0x06007F22 RID: 32546 RVA: 0x0039DA2F File Offset: 0x0039BC2F
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x17002511 RID: 9489
		// (get) Token: 0x06007F23 RID: 32547 RVA: 0x0039DA3C File Offset: 0x0039BC3C
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPFeatureActivationUsageEntry);
			}
		}

		// Token: 0x17002512 RID: 9490
		// (get) Token: 0x06007F24 RID: 32548 RVA: 0x0039DA48 File Offset: 0x0039BC48
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPFeatureActivationUsageProviderDescription", new object[0]);
			}
		}

		// Token: 0x06007F25 RID: 32549 RVA: 0x0039DA5A File Offset: 0x0039BC5A
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPFeatureActivationUsageEntry(value);
		}

		// Token: 0x06007F26 RID: 32550 RVA: 0x0039DA64 File Offset: 0x0039BC64
		internal static void LogUsage(SPMonitoredScope scope, Guid siteId, string rootWebTemplate, Guid webId, string webTemplate, string featureName, Guid featureId, SPFeatureActivationPhase featureActivationPhase, bool IsAsynchronousFeatureActivationPhase)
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
			SPSiteCreationMonitor monitorRecursive = scope.GetMonitorRecursive<SPSiteCreationMonitor>();
			if (local != null)
			{
				SPFeatureActivationUsageEntry spfeatureActivationUsageEntry = new SPFeatureActivationUsageEntry
				{
					SiteId = siteId,
					RootWebTemplate = rootWebTemplate,
					WebId = webId,
					WebTemplate = webTemplate,
					FeatureName = featureName,
					FeatureId = featureId,
					ActivationTimeMs = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L)),
					SqlQueryCount = ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : (-1L)),
					SqlQueryTime = ((monitor2 != null) ? monitor2.TotalDuration : (-1L)),
					SqlConnectionTime = ((monitor2 != null) ? monitor2.TotalConnectionDuration : (-1L)),
					SlowestQueryDatabase = ((monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A"),
					CpuDuration = ((monitor4 != null) ? Convert.ToInt64(monitor4.ValueInMS, CultureInfo.InvariantCulture) : (-1L)),
					CpuCycles = ((monitor4 != null) ? Convert.ToInt64(monitor4.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallCount = ((monitor3 != null) ? Convert.ToInt64(monitor3.Value, CultureInfo.InvariantCulture) : (-1L)),
					ServiceCallDuration = ((monitor3 != null) ? monitor3.TotalDuration : (-1L)),
					FeatureActivationPhase = featureActivationPhase.ToString(),
					IsAsynchronousFeatureActivationPhase = IsAsynchronousFeatureActivationPhase
				};
				local.LogUsage(spfeatureActivationUsageEntry);
			}
			if (monitorRecursive != null)
			{
				monitorRecursive.FeatureActivationTimeMs += ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : 0L);
				monitorRecursive.FeatureActivationSqlQueryCount += ((monitor2 != null) ? Convert.ToInt64(monitor2.Value, CultureInfo.InvariantCulture) : 0L);
			}
		}

		// Token: 0x040047E0 RID: 18400
		private const string name = "FeatureActivationUsage";

		// Token: 0x040047E1 RID: 18401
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
	}
}
