using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConfigureTenantRoutingStateJobEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_dbName;

	private int m_gridDBId;

	private int m_tenantType;

	private int m_batchSize;

	private int m_batchSizeForRoutingState;

	private string m_ConfiguredRoutingState;

	private int m_totalTenantsCount;

	private int m_processedTenantsCount;

	private int m_successCount;

	private int m_startTenantIdCursor;

	private int m_endTenantIdCursor;

	private long m_timeTakenInMs;

	public override Type ParentType => typeof(ConfigureTenantRoutingStateJobUsageProvider);

	internal string DatabaseName
	{
		get
		{
			return m_dbName;
		}
		set
		{
			m_dbName = value;
		}
	}

	internal int TenantType
	{
		get
		{
			return m_tenantType;
		}
		set
		{
			m_tenantType = value;
		}
	}

	internal int TotalTenantsCount
	{
		get
		{
			return m_totalTenantsCount;
		}
		set
		{
			m_totalTenantsCount = value;
		}
	}

	internal int BatchSize
	{
		get
		{
			return m_batchSize;
		}
		set
		{
			m_batchSize = value;
		}
	}

	internal int ProcessedTenantsCount
	{
		get
		{
			return m_processedTenantsCount;
		}
		set
		{
			m_processedTenantsCount = value;
		}
	}

	internal int SuccessCount
	{
		get
		{
			return m_successCount;
		}
		set
		{
			m_successCount = value;
		}
	}

	internal int StartTenantIdCursor
	{
		get
		{
			return m_startTenantIdCursor;
		}
		set
		{
			m_startTenantIdCursor = value;
		}
	}

	internal int EndTenantIdCursor
	{
		get
		{
			return m_endTenantIdCursor;
		}
		set
		{
			m_endTenantIdCursor = value;
		}
	}

	internal long TimeTakenInMs
	{
		get
		{
			return m_timeTakenInMs;
		}
		set
		{
			m_timeTakenInMs = value;
		}
	}

	internal int GridDBId
	{
		get
		{
			return m_gridDBId;
		}
		set
		{
			m_gridDBId = value;
		}
	}

	internal string ConfiguredRoutingState
	{
		get
		{
			return m_ConfiguredRoutingState;
		}
		set
		{
			m_ConfiguredRoutingState = value;
		}
	}

	internal int BatchSizeForRoutingState
	{
		get
		{
			return m_batchSizeForRoutingState;
		}
		set
		{
			m_batchSizeForRoutingState = value;
		}
	}

	internal ConfigureTenantRoutingStateJobEntry()
	{
	}

	internal ConfigureTenantRoutingStateJobEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("DatabaseName", out m_dbName);
		info.TryGetValue<int>("GridDBId", out m_gridDBId);
		info.TryGetValue<int>("TenantType", out m_tenantType);
		info.TryGetValue<int>("BatchSize", out m_batchSize);
		info.TryGetValue<int>("BatchSizeForRoutingState", out m_batchSizeForRoutingState);
		info.TryGetValue<string>("ConfiguredRoutingState", out m_ConfiguredRoutingState);
		info.TryGetValue<int>("TotalTenantsCount", out m_totalTenantsCount);
		info.TryGetValue<int>("ProcessedTenantsCount", out m_processedTenantsCount);
		info.TryGetValue<int>("SuccessCount", out m_successCount);
		info.TryGetValue<int>("StartTenantIdCursor", out m_startTenantIdCursor);
		info.TryGetValue<int>("EndTenantIdCursor", out m_endTenantIdCursor);
		info.TryGetValue<long>("TimeTakenInMs", out m_timeTakenInMs);
	}

	internal ConfigureTenantRoutingStateJobEntry(object[] value)
		: base(value)
	{
		m_dbName = (string)value[SPUsageEntry.CommonColumnCount];
		m_gridDBId = (int)value[SPUsageEntry.CommonColumnCount + 1];
		m_tenantType = (int)value[SPUsageEntry.CommonColumnCount + 2];
		m_batchSize = (int)value[SPUsageEntry.CommonColumnCount + 3];
		m_batchSizeForRoutingState = (int)value[SPUsageEntry.CommonColumnCount + 4];
		m_ConfiguredRoutingState = (string)value[SPUsageEntry.CommonColumnCount + 5];
		m_totalTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 6];
		m_processedTenantsCount = (int)value[SPUsageEntry.CommonColumnCount + 7];
		m_successCount = (int)value[SPUsageEntry.CommonColumnCount + 8];
		m_startTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 9];
		m_endTenantIdCursor = (int)value[SPUsageEntry.CommonColumnCount + 10];
		m_timeTakenInMs = (long)value[SPUsageEntry.CommonColumnCount + 11];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("DatabaseName", m_dbName);
		info.AddValue("GridDBId", m_gridDBId);
		info.AddValue("TenantType", m_tenantType);
		info.AddValue("BatchSize", m_batchSize);
		info.AddValue("BatchSizeForRoutingState", m_batchSizeForRoutingState);
		info.AddValue("ConfiguredRoutingState", m_ConfiguredRoutingState);
		info.AddValue("TotalTenantsCount", m_totalTenantsCount);
		info.AddValue("ProcessedTenantsCount", m_processedTenantsCount);
		info.AddValue("SuccessCount", m_successCount);
		info.AddValue("StartTenantIdCursor", m_startTenantIdCursor);
		info.AddValue("EndTenantIdCursor", m_endTenantIdCursor);
		info.AddValue("TimeTakenInMs", m_timeTakenInMs);
	}
}
