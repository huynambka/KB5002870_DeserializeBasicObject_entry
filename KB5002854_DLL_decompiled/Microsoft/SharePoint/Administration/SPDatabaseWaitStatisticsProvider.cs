using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("e772900b-4b76-4fa6-a38d-91ef61bfde12")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseWaitStatisticsProvider : SPUsageProvider
{
	private const string name = "DatabaseWaitStatistics";

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("WaitType", SqlDbType.NVarChar, 150),
		new SPColumnDefinition("Waits", SqlDbType.BigInt),
		new SPColumnDefinition("WaitMs", SqlDbType.BigInt),
		new SPColumnDefinition("MaximumWaitMs", SqlDbType.BigInt),
		new SPColumnDefinition("SignalWaitMs", SqlDbType.BigInt),
		new SPColumnDefinition("DataPeriodMs", SqlDbType.BigInt),
		new SPColumnDefinition("DatabaseServer", SqlDbType.NVarChar, 128)
	});

	public override string TableName => "DatabaseWaitStatistics";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPDatabaseWaitStatisticsEntry);

	public override string Description => SPResource.GetString("SPDatabaseWaitStatisticsProviderDescription");

	public SPDatabaseWaitStatisticsProvider()
	{
	}

	public SPDatabaseWaitStatisticsProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPDatabaseWaitStatisticsEntry(value);
	}

	internal static void LogWaitStatistic(string waitType, long waits, long waitMs, long maximumWaitMs, long signalWaitMs, long dataPeriodMs, string databaseServer)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			SPDatabaseWaitStatisticsEntry sPDatabaseWaitStatisticsEntry = new SPDatabaseWaitStatisticsEntry();
			sPDatabaseWaitStatisticsEntry.WaitType = waitType;
			sPDatabaseWaitStatisticsEntry.Waits = waits;
			sPDatabaseWaitStatisticsEntry.WaitMilliseconds = waitMs;
			sPDatabaseWaitStatisticsEntry.MaximumWaitMilliseconds = maximumWaitMs;
			sPDatabaseWaitStatisticsEntry.SignalWaitMilliseconds = signalWaitMs;
			sPDatabaseWaitStatisticsEntry.DataPeriodMilliseconds = dataPeriodMs;
			sPDatabaseWaitStatisticsEntry.DatabaseServer = databaseServer;
			SPDatabaseWaitStatisticsEntry usageEntry = sPDatabaseWaitStatisticsEntry;
			local.LogUsage(usageEntry);
		}
	}
}
