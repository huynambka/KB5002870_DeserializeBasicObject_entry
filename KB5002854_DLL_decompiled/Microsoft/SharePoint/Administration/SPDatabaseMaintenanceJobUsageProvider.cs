using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("5b08e686-4e53-48e2-9ada-2ec20a31e8dc")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDatabaseMaintenanceJobUsageProvider : SPUsageProvider
{
	private const string name = "DatabaseMaintenanceJobUsage";

	private const int errorMessageLength = 3800;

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

	public override string TableName => "DatabaseMaintenanceJobUsage";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPDatabaseMaintenanceJobUsageEntry);

	public override string Description => "Database Maintenance Job Usage";

	public SPDatabaseMaintenanceJobUsageProvider()
	{
	}

	public SPDatabaseMaintenanceJobUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPDatabaseMaintenanceJobUsageEntry(value);
	}

	internal static void LogUsage(SPMonitoredScope scope, string databaseName, string errorMessage, bool success, string jobName, bool isSqlAzure)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (scope != null)
		{
			SPExecutionTimeCounter monitor = scope.GetMonitor<SPExecutionTimeCounter>();
			scope.GetMonitor<SPSqlQueryCounter>();
			scope.GetMonitor<SPServiceCallCounter>();
			scope.GetMonitor<SPCPUCycleCounter>();
			if (local != null)
			{
				SPDatabaseMaintenanceJobUsageEntry sPDatabaseMaintenanceJobUsageEntry = new SPDatabaseMaintenanceJobUsageEntry();
				sPDatabaseMaintenanceJobUsageEntry.DatabaseName = databaseName;
				sPDatabaseMaintenanceJobUsageEntry.StartTime = monitor?.StartTime ?? DateTime.MinValue;
				sPDatabaseMaintenanceJobUsageEntry.EndTime = monitor?.EndTime ?? DateTime.MinValue;
				sPDatabaseMaintenanceJobUsageEntry.Duration = ((monitor != null) ? Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) : (-1));
				sPDatabaseMaintenanceJobUsageEntry.ErrorMessage = ((errorMessage == null) ? errorMessage : ((errorMessage.Length > 3800) ? errorMessage.Substring(0, 3800) : errorMessage));
				sPDatabaseMaintenanceJobUsageEntry.Success = success;
				sPDatabaseMaintenanceJobUsageEntry.JobName = jobName;
				sPDatabaseMaintenanceJobUsageEntry.IsSqlAzure = isSqlAzure;
				SPDatabaseMaintenanceJobUsageEntry usageEntry = sPDatabaseMaintenanceJobUsageEntry;
				local.LogUsage(usageEntry);
			}
		}
	}
}
