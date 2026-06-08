using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAppStatisticsProvider : SPUsageProvider
{
	private const string UsageTableName = "AppStatistics";

	private readonly Lazy<List<SPColumnDefinition>> columns;

	public override string TableName => "AppStatistics";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override string Description => SPResource.GetString("SPAppStatisticsProviderDescription");

	public override string DisplayName => SPResource.GetString("SPAppStatisticsProviderTitle");

	public override Type UsageEntryType => typeof(SPAppStatisticsEntry);

	public static SPAppStatisticsProvider Local => SPUsageDefinition.GetLocal<SPAppStatisticsProvider>();

	public SPAppStatisticsProvider()
	{
		columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	public SPAppStatisticsProvider(SPFarm farm)
		: base(farm)
	{
		columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	private static List<SPColumnDefinition> GetColumns()
	{
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("SubscriptionId", SqlDbType.VarBinary, 16));
		list.Add(new SPColumnDefinition("DatabaseId", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("InstanceId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("ServerId", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("PackageSource", SqlDbType.TinyInt));
		list.Add(new SPColumnDefinition("AppTemplateId", SqlDbType.Int));
		list.Add(new SPColumnDefinition("Url", SqlDbType.NVarChar, 260));
		list.Add(new SPColumnDefinition("ServerName", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("WebId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("LastAccessedDate", SqlDbType.DateTime));
		list.Add(new SPColumnDefinition("StorageState", SqlDbType.NVarChar, 32));
		list.Add(new SPColumnDefinition("Status", SqlDbType.NVarChar, 32));
		list.Add(new SPColumnDefinition("CreationTime", SqlDbType.DateTime));
		list.Add(new SPColumnDefinition("InError", SqlDbType.Bit));
		list.Add(new SPColumnDefinition("SiteId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("HostHeader", SqlDbType.NVarChar, 260));
		list.Add(new SPColumnDefinition("AppTitle", SqlDbType.NVarChar, 255));
		return list;
	}

	public void WriteUsageEntry(Dictionary<string, object> properties)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			List<object> values = GetValues(properties);
			SPAppStatisticsEntry usageEntry = new SPAppStatisticsEntry(values);
			if (!local.LogUsage(usageEntry))
			{
				ULS.SendTraceTag(2404608u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Verbose, "SPAppStatisticsProvider: Writing usage log failed.");
			}
		}
	}

	private List<object> GetValues(Dictionary<string, object> properties)
	{
		List<object> list = new List<object>(Columns.Count);
		for (int i = 0; i < Columns.Count; i++)
		{
			properties.TryGetValue(Columns[i].Name, out var value);
			list.Add(value);
		}
		return list;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] values)
	{
		return new SPAppStatisticsEntry(values);
	}
}
