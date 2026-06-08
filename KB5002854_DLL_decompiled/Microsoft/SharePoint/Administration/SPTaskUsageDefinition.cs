using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7F09E274-8E04-4d56-BC11-95A8805C1D9A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTaskUsageDefinition : SPUsageProvider
{
	private const long TaskUsageMaxSizeInBytes = 10000000000000L;

	private const string ProviderName = "TaskUsage";

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "TaskUsage";

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("RequestCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("QueryCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("QueryDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ServiceCallCount", SqlDbType.SmallInt));
				list.Add(new SPColumnDefinition("ServiceCallDurationSum", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Duration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("Title", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("SqlLogicalReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUMCycles", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReads", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReadsDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheReadsSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWrites", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWritesDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheWritesSize", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheMisses", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheHits", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCacheFailures", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("DistributedCachedObjectsRequested", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytes", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ManagedMemoryBytesLOH", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("CPUDuration", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 128));
				list.Add(new SPColumnDefinition("ProcessId", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPTaskUsageEntry);

	public override string Description => SPResource.GetString("SPTaskUsageDefinitionDescription");

	public static SPTaskUsageDefinition Local => SPUsageDefinition.GetLocal<SPTaskUsageDefinition>();

	public SPTaskUsageDefinition()
	{
		MaxTotalSizeInBytes = 10000000000000L;
	}

	public SPTaskUsageDefinition(SPFarm farm)
		: base(farm)
	{
		MaxTotalSizeInBytes = 10000000000000L;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPTaskUsageEntry(value);
	}
}
