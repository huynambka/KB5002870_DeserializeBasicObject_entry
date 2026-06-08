using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlLatencyUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "SqlLatencyData";

	private List<SPColumnDefinition> m_Columns;

	[Persisted]
	public int PingInterval = 5;

	[Persisted]
	public int FailureThreshold;

	[Persisted]
	public int[] LatencyThreshold = new int[5];

	public override string TableName => "SqlLatencyData";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DataSource", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("InitialCatalog", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("UserID", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("Count", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("Exceptions", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Percentile50", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Percentile75", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Percentile90", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Percentile95", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Percentile99", SqlDbType.Int));
				list.Add(new SPColumnDefinition("MaxLatency", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionExceptions", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionPercentile50", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionPercentile75", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionPercentile90", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionPercentile95", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionPercentile99", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConnectionMaxLatency", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPSqlLatencyUsageEntry);

	public override string Description => SPResource.GetString("SPSqlLatencyUsageDefinitionDescription");

	public static SPSqlLatencyUsageDefinition Local => SPUsageDefinition.GetLocal<SPSqlLatencyUsageDefinition>();

	public SPSqlLatencyUsageDefinition()
	{
	}

	public SPSqlLatencyUsageDefinition(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSqlLatencyUsageEntry(value);
	}
}
