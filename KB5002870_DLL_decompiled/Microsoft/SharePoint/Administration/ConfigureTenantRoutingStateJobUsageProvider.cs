using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("41069ca1-6bc1-4b6d-b9f5-642e430f78f9")]
public sealed class ConfigureTenantRoutingStateJobUsageProvider : SPUsageProvider
{
	internal const string s_TableName = "ConfigureTenantRoutingStateJobUsage";

	private List<SPColumnDefinition> m_Columns;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("GridDBId", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TenantType", SqlDbType.Int));
				list.Add(new SPColumnDefinition("BatchSize", SqlDbType.Int));
				list.Add(new SPColumnDefinition("BatchSizeForRoutingState", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ConfiguredRoutingState", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SuccessCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override string TableName => "ConfigureTenantRoutingStateJobUsage";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(ConfigureTenantRoutingStateJobEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for ConfigureTenantRoutingStateJob runs";

	public ConfigureTenantRoutingStateJobUsageProvider()
	{
	}

	public ConfigureTenantRoutingStateJobUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new ConfigureTenantRoutingStateJobEntry(value);
	}

	public static void EnsureUsageProvider()
	{
		ConfigureTenantRoutingStateJobUsageProvider local = SPUsageDefinition.GetLocal<ConfigureTenantRoutingStateJobUsageProvider>();
		if (null != local)
		{
			local.Enabled = true;
			local.Update();
		}
	}
}
