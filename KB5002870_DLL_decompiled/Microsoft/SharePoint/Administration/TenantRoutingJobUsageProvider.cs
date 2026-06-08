using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("43FA678B-D819-4B6B-8055-3FF98A1A2950")]
public sealed class TenantRoutingJobUsageProvider : SPUsageProvider
{
	internal const string s_TableName = "TenantRoutingJobUsage";

	private List<SPColumnDefinition> m_Columns;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("JobName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("DatabaseName", SqlDbType.NVarChar, 255));
				list.Add(new SPColumnDefinition("TenantType", SqlDbType.TinyInt));
				list.Add(new SPColumnDefinition("TotalTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("BatchSize", SqlDbType.Int));
				list.Add(new SPColumnDefinition("ProcessedTenantsCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("SuccessCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("NeedsRepairCount", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("EndTenantIdCursor", SqlDbType.Int));
				list.Add(new SPColumnDefinition("TimeTakenInMs", SqlDbType.BigInt));
				list.Add(new SPColumnDefinition("TenantTypeEx", SqlDbType.Int));
				list.Add(new SPColumnDefinition("GridDBId", SqlDbType.Int));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override string TableName => "TenantRoutingJobUsage";

	public override bool ProvisionSchema => true;

	public override Type UsageEntryType => typeof(TenantRoutingJobUsageEntry);

	public override bool Hidden => false;

	public override string Description => "Definition of usage fields for TenantRoutingJobs runs";

	public TenantRoutingJobUsageProvider()
	{
	}

	public TenantRoutingJobUsageProvider(SPFarm farm)
		: base(farm)
	{
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new TenantRoutingJobUsageEntry(value);
	}

	public static void EnsureUsageProvider()
	{
		TenantRoutingJobUsageProvider local = SPUsageDefinition.GetLocal<TenantRoutingJobUsageProvider>();
		if (null != local)
		{
			local.Enabled = true;
			local.Update();
		}
	}
}
