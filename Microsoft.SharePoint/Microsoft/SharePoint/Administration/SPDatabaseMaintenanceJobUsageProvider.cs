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
	// Token: 0x02000B98 RID: 2968
	[Guid("5b08e686-4e53-48e2-9ada-2ec20a31e8dc")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDatabaseMaintenanceJobUsageProvider : SPUsageProvider
	{
		// Token: 0x06007E02 RID: 32258 RVA: 0x00397FAF File Offset: 0x003961AF
		public SPDatabaseMaintenanceJobUsageProvider()
		{
		}

		// Token: 0x06007E03 RID: 32259 RVA: 0x0039808F File Offset: 0x0039628F
		public SPDatabaseMaintenanceJobUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x170024B5 RID: 9397
		// (get) Token: 0x06007E04 RID: 32260 RVA: 0x003980C0 File Offset: 0x003962C0
		public override string TableName
		{
			get
			{
				return "DatabaseMaintenanceJobUsage";
			}
		}

		// Token: 0x170024B6 RID: 9398
		// (get) Token: 0x06007E05 RID: 32261 RVA: 0x003980C7 File Offset: 0x003962C7
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return this.columns.Value;
			}
		}

		// Token: 0x170024B7 RID: 9399
		// (get) Token: 0x06007E06 RID: 32262 RVA: 0x003980D4 File Offset: 0x003962D4
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPDatabaseMaintenanceJobUsageEntry);
			}
		}

		// Token: 0x170024B8 RID: 9400
		// (get) Token: 0x06007E07 RID: 32263 RVA: 0x003980E0 File Offset: 0x003962E0
		public override string Description
		{
			get
			{
				return "Database Maintenance Job Usage";
			}
		}

		// Token: 0x06007E08 RID: 32264 RVA: 0x003980E7 File Offset: 0x003962E7
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPDatabaseMaintenanceJobUsageEntry(value);
		}

		// Token: 0x06007E09 RID: 32265 RVA: 0x003980F0 File Offset: 0x003962F0
		internal static void LogUsage(SPMonitoredScope scope, string databaseName, string errorMessage, bool success, string jobName, bool isSqlAzure)
		{
			SPUsageManager local = SPUsageManager.Local;
			if (scope == null)
			{
				return;
			}
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			scope.GetMonitor<SPSqlQueryCounter>();
			scope.GetMonitor<SPServiceCallCounter>();
			scope.GetMonitor<SPCPUCycleCounter>();
			if (local != null)
			{
				SPDatabaseMaintenanceJobUsageEntry spdatabaseMaintenanceJobUsageEntry = new SPDatabaseMaintenanceJobUsageEntry
				{
					DatabaseName = databaseName,
					StartTime = ((monitor != null) ? monitor.StartTime : DateTime.MinValue),
					EndTime = ((monitor != null) ? monitor.EndTime : DateTime.MinValue),
					Duration = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1L)),
					ErrorMessage = ((errorMessage != null) ? ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage) : errorMessage),
					Success = success,
					JobName = jobName,
					IsSqlAzure = isSqlAzure
				};
				local.LogUsage(spdatabaseMaintenanceJobUsageEntry);
			}
		}

		// Token: 0x040046C1 RID: 18113
		private const string name = "DatabaseMaintenanceJobUsage";

		// Token: 0x040046C2 RID: 18114
		private const int errorMessageLength = 3800;

		// Token: 0x040046C3 RID: 18115
		private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
		{
			new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("StartTime", SqlDbType.DateTime),
			new SPColumnDefinition("EndTime", SqlDbType.DateTime),
			new SPColumnDefinition("Duration", SqlDbType.BigInt),
			new SPColumnDefinition("ErrorMessage", SqlDbType.NVarChar, 3800),
			new SPColumnDefinition("Success", SqlDbType.Bit),
			new SPColumnDefinition("JobName", SqlDbType.NVarChar, 128),
			new SPColumnDefinition("IsSqlAzure", SqlDbType.Bit)
		});
	}
}
